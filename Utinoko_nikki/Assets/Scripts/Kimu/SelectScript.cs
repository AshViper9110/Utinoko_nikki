using System.Linq;
using System.Net;
using System.Xml.Linq;
using UnityEngine;
using UnityEngine.UI; // LegacyのUIコンポーネントを使うために必要
using AquaGarden.Api;
using UnityEngine.SceneManagement;
//using UnityEditor.PackageManager;

/// <summary>
/// 画面を変化させるためのスクリプト
/// </summary>

public class SelectScript : MonoBehaviour
{
    //API
    private GameApiClient apiClient;//Laravel API (found or added at Start)
    
    [System.Serializable]//データを入れる
    public class RegisterRequest
    {
        public string mail;
        public string password;
        public string name;
    }

    [System.Serializable]//データを受け取る
    public class RegisterResponse
    {
        public bool success;
        public string message;
    }

    [System.Serializable]//サーバーに送るJSONの中身を作るためのクラス
    public class UserRegisterRequest
    {
        public string name;
        public string firebase_uid;
    }

    //Unity
    public AudioClip _se01; AudioSource audioSource;//SE01_ボタン
    AudioSource _audioSource;

    [SerializeField] InputField _InputMailField;//
    [SerializeField] Text _MailText;//
    [SerializeField] InputField _InputPassField;//
    [SerializeField] Text _PassText;//

    [SerializeField] InputField _InputCodeField;//
    [SerializeField] Text _CodeText;//
    [SerializeField] InputField _InputNameField;//名前入力(高齢者側/保護者側共通)
    [SerializeField] Text _NameText;//

    [SerializeField] GameObject BackGroundObject;//背景

    [SerializeField] GameObject initialSelectObject;//L00.ログイン/新規登録の選択画面
    [SerializeField] GameObject personSelectObject;//N00.保護者側/高齢者側の選択画面
    [SerializeField] GameObject accountObject;//L01.アカウントの入力画面

    [SerializeField] GameObject enterNameObject;//L11.名前、決定/戻るの選択画面
    [SerializeField] GameObject issuanceCertificationObject;//N21.高齢者側の認証コード発行画面
    [SerializeField] GameObject enterCertificationObject;//N31.保護者側の認証コード入力選択画面

    [SerializeField] GameObject confirmationSelectObject;//N40.確認事項、決定/キャンセルの選択画面
    [SerializeField] GameObject completionObject;//L50.入力完了画面

    [SerializeField] Text _InputName_Text;//名前入力画面のタイトル(N11.)
    [SerializeField] Text _DecisionName_Button_Text;//ログイン｜新規登録ボタンのテキスト(L01.)
    [SerializeField] Text _ERROR_TextL01;//「メールアドレス」と「パスワード」を入力すべきと表示するためのエラーテキスト
    [SerializeField] Text _ERROR_TextN11;//「名前」を入力すべきと表示するためのエラーテキスト
    [SerializeField] Text _Name_Confirmation_Text;//ゲーム内の名前の入力内容を表示するためのテキスト
    [SerializeField] Text _ERROR_TextN31;//「認証コード」を入力すべきと表示するためのエラーテキスト

    [SerializeField] Text _TextN40;//N40.確認事項、決定/キャンセルの選択画面…で使用するテキスト
    [SerializeField] Text _Content_Confirmation_Text;//確認事項時の、入力内容を表示するためのテキスト
    [SerializeField] Text _TextL50;//L50.入力完了画面(ログイン｜新規登録)…で使用するテキスト

    string mail = null;//入力したメールアドレス(Gmail)
    string pass = null;//入力したパスワード(password)
    string firebase_uid = null;//作成されたuid

    string code = null;//入力した認証コード

    string elderName = null;//高齢者側の名前
    string familyName = null;//保護者側の名前

    int initialSelect = 0;//0=未設定｜1=ログイン｜2=新規登録
    int personSelect = 0;//0=未設定｜1=保護者側｜2=高齢者側、判定

    //API
    static string DeviceUid() => UserSession.GetOrCreateUid();

    public void RegisterElderUser()//高齢者側の登録(連携はタイトルで別に行う)
    {
        UserRegisterRequest request = new UserRegisterRequest();
        request.name = elderName;
        request.firebase_uid = firebase_uid;
        string json = JsonUtility.ToJson(request);

        apiClient.Post("elder-user", json,
            (success, body, statusCode) =>
            {
                if (success)
                {
                    Debug.Log("高齢者ユーザー登録成功！");
                    UserSession.Save("elder", body);
                    ElderLinkApproval.Ensure();

                    issuanceCertificationObject.SetActive(false);//N21.
                    completionObject.SetActive(true);//L50.入力完了画面
                    _TextL50.text = "新規登録が完了しました。";//L50.
                    Invoke(nameof(GoMenu), 1f);
                }
                else
                {
                    Debug.LogError("高齢者ユーザー登録失敗！");
                    Debug.Log(body);
                }
            });
    }

    public void RegisterFamilyUser()//保護者側の登録(連携はタイトルで別に行う)
    {
        UserRegisterRequest request = new UserRegisterRequest();
        request.name = familyName;
        request.firebase_uid = "family_" + DeviceUid();
        string json = JsonUtility.ToJson(request);

        apiClient.Post("family-user", json,
            (success, body, statusCode) =>
            {
                if (success)
                {
                    Debug.Log("家族ユーザー登録成功！");
                    UserSession.Save("family", body);

                    enterCertificationObject.SetActive(false);//N31.
                    completionObject.SetActive(true);//L50.入力完了画面
                    _TextL50.text = "新規登録が完了しました。";//L50.
                    Invoke(nameof(ReloadTitle), 1f);//連携はタイトルで行う
                }
                else
                {
                    Debug.LogError("家族ユーザー登録失敗！");
                    Debug.Log(body);
                }
            });
    }

    //連携(タイトル): 家族が高齢者の認証コードを入力 -> 高齢者が承認
    [System.Serializable] class JoinResp { public int link_id; public string status; }
    [System.Serializable] class LinkRow { public int id; public string status; }
    [System.Serializable] class LinkRows { public LinkRow[] items; }

    void JoinElder()
    {
        string json = "{\"family_user_id\":" + UserSession.UserId + ",\"link_code\":\"" + code + "\"}";
        apiClient.Post("family-link/join", json, (ok, body, status) =>
        {
            if (ok)
            {
                JoinResp r = JsonUtility.FromJson<JoinResp>(body);
                if (r != null && r.status == "pending") StartCoroutine(WaitApproval(r.link_id, body));
                else FinishJoin(body);
            }
            else
            {
                _ERROR_TextN31.text = "認証コードが一致しないか、期限切れです。";
                _ERROR_TextN31.enabled = true;
                enterCertificationObject.SetActive(true);
                completionObject.SetActive(false);
            }
        });
    }

    void FinishJoin(string body)
    {
        UserSession.SaveElderLink(body);
        enterCertificationObject.SetActive(false);
        completionObject.SetActive(true);
        _TextL50.text = "連携が完了しました。";
        Invoke(nameof(GoMenu), 1f);
    }

    //家族: 高齢者の承認を待つ(3秒ごと、最大10分)
    System.Collections.IEnumerator WaitApproval(int linkId, string joinBody)
    {
        _ERROR_TextN31.text = "高齢者の承認を待っています...";
        _ERROR_TextN31.enabled = true;
        for (int i = 0; i < 200; i++)
        {
            yield return new WaitForSeconds(3f);
            bool done = false; string state = "";
            apiClient.Get("family-link?id=" + linkId, (ok, b, s) =>
            {
                if (ok) { LinkRows rows = JsonUtility.FromJson<LinkRows>("{\"items\":" + b + "}"); state = (rows != null && rows.items != null && rows.items.Length > 0) ? rows.items[0].status : "rejected"; }
                done = true;
            });
            while (!done) yield return null;
            if (state == "approved") { FinishJoin(joinBody); yield break; }
            if (state == "rejected") { _ERROR_TextN31.text = "申請が拒否されました。"; yield break; }
        }
        _ERROR_TextN31.text = "承認の待ち時間が過ぎました。もう一度お試しください。";
    }

    public void ReloadTitle() => SceneManager.LoadScene(UserSession.LoginScene);

    public void GoMenu() => SceneManager.LoadScene(UserSession.NextScene);

    //Unity

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _audioSource = GetComponent<AudioSource>(); //Componentを取得

        apiClient = FindFirstObjectByType<GameApiClient>();
        if (apiClient == null) apiClient = gameObject.AddComponent<GameApiClient>();
        if (UserSession.IsReady) { GoMenu(); return; }

        mail = null;//入力したメールアドレス
        pass = null;//入力したパスワード

        code = null;//入力した認証コード
        elderName = null;//高齢者側の名前
        familyName = null;//保護者側の名前

        personSelect = 0;//0=未設定/1=保護者側/2=高齢者側、判定

        BackGroundObject.SetActive(true);//背景

        initialSelectObject.SetActive(true);//L00.ログイン/新規登録の選択画面
        personSelectObject.SetActive(false);//N00.保護者側/高齢者側の選択画面

        accountObject.SetActive(false);//L01.アカウントの入力画面
        _ERROR_TextL01.enabled = false;//エラーテキスト非表示

        enterNameObject.SetActive(false);//N11.名前、決定/戻るの選択画面
        _ERROR_TextN11.enabled = false;//エラーテキスト非表示

        issuanceCertificationObject.SetActive(false);//N21.高齢者側の認証コード発行画面

        enterCertificationObject.SetActive(false);//N31.保護者側の認証コード入力選択画面
        _ERROR_TextN31.enabled = false;//エラーテキスト非表示

        confirmationSelectObject.SetActive(false);//N40.確認事項、決定/キャンセルの選択画面

        completionObject.SetActive(false);//L50.入力完了画面

        //タイトル: 登録済みでまだ連携していない保護者は、認証コード入力へ
        if (UserSession.HasUser && !UserSession.IsElder)
        {
            initialSelectObject.SetActive(false);
            enterCertificationObject.SetActive(true);
        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnValueMailChanged()//メールアドレス入力判定
    {
        string inputMailString = _InputMailField.text; // 文字列を取得

        mail = inputMailString;
        Debug.Log("Mail;  " + mail);
    }
    public void OnValuePassChanged()//パスワード入力判定
    {
        string inputPassString = _InputPassField.text; // 文字列を取得
        pass = inputPassString;
        Debug.Log("Pass;  " + pass);
    }

    public void OnValueCodeChanged()//認証コード入力判定
    {
        string inputCodeString = _InputCodeField.text; // 文字列を取得

        code = inputCodeString;
        Debug.Log("Code;  " + code);
    }
    public void OnValueNameChanged()//名前入力判定(高齢者側 / 保護者側共通)
    {
        string inputNameString = _InputNameField.text;

        if (personSelect == 1)//高齢者側の場合
        {
            elderName = inputNameString;
            Debug.Log("ElderName; " + elderName);
        }
        else if (personSelect == 2)//保護者側の場合
        {
            familyName = inputNameString;
            Debug.Log("FamilyName; " + familyName);
        }
    }

    public void LogInButton()//ログインボタン
    {
        initialSelectObject.SetActive(false);//L00.ログイン/新規登録の選択画面
        initialSelect = 1;
        accountObject.SetActive(true);//L01.アカウントの入力画面
        _DecisionName_Button_Text.text = "ログイン";
        _ERROR_TextL01.enabled = false;//エラーテキスト表示

        _audioSource.PlayOneShot(_se01);//SE01を鳴らす
        Debug.Log(personSelect);
    }
    public void NewRegistrationButton()//新規登録ボタン
    {
        initialSelectObject.SetActive(false);//L00.ログイン/新規登録の選択画面
        initialSelect = 2;
        personSelectObject.SetActive(true);//N00.保護者側/高齢者側の選択画面
        _DecisionName_Button_Text.text = "新規登録";

        _audioSource.PlayOneShot(_se01);//SEを鳴らす
        Debug.Log(personSelect);
    }

    public void ElderButton()//高齢者側ボタン
    {
        personSelectObject.SetActive(false);//N00.保護者側/高齢者側の選択画面
        personSelect = 1;
        accountObject.SetActive(true);//L01.アカウントの入力画面
        _ERROR_TextL01.enabled = false;//エラーテキスト表示

        _audioSource.PlayOneShot(_se01);//SEを鳴らす
        Debug.Log(personSelect);
    }
    public void FamilyButton()//保護者側ボタン
    {
        personSelectObject.SetActive(false);//N00.保護者側/高齢者側の選択画面
        personSelect = 2;
        accountObject.SetActive(true);//L01.アカウントの入力画面
        _ERROR_TextL01.enabled = false;//エラーテキスト表示

        _audioSource.PlayOneShot(_se01);//SEを鳴らす
        Debug.Log(personSelect);
    }

    public void ReturnPersonButton()//高齢者｜保護者選択から戻るボタン
    {
        personSelectObject.SetActive(false);//N00.保護者側/高齢者側の選択画面
        initialSelectObject.SetActive(true);//L00.ログイン/新規登録の選択画面

        _audioSource.PlayOneShot(_se01);//SEを鳴らす
    }

    public async void DecisionAccountButton()//アカウント決定ボタン
    {
        _audioSource.PlayOneShot(_se01);//SEを鳴らす

        if (mail == null || mail == "")//メールアドレス未入力
        {
            _ERROR_TextL01.text = "メールアドレスを入力してください。";
            _ERROR_TextL01.enabled = true;
            return;
        }

        if (pass == null || pass == "")//パスワード未入力
        {
            _ERROR_TextL01.text = "パスワードを入力してください。";
            _ERROR_TextL01.enabled = true;
            return;
        }

        // Firebase登録・ログイン
        bool success = false;

        if (initialSelect == 1)//ログインの場合
        {
            success = await FirebaseManager.Instance.LoginUser(mail, pass);

            if (success)
            {
                accountObject.SetActive(false);
                completionObject.SetActive(true);
                _TextL50.text = "ログインが完了しました。";
            }
            else
            {
                _ERROR_TextL01.text = "ログインに失敗しました。";
                _ERROR_TextL01.enabled = true;
            }
        }
        else if (initialSelect == 2)//新規登録の場合
        {
            success = await FirebaseManager.Instance.RegisterUser(mail, pass);

            if (success)
            {
                Debug.Log("登録テスト完了！");
                // FirebaseのUIDを取得
                firebase_uid = FirebaseManager.Instance.Auth.CurrentUser.UserId;

                Debug.Log("Firebase UID：" + firebase_uid);

                if (personSelect == 1)//高齢者側の場合
                {
                    _InputName_Text.text = "ゲーム内で使用する\nお名前を入力してください。";
                }
                else if (personSelect == 2)//保護者側の場合
                {
                    _InputName_Text.text = "あなたのお名前を\nフルネームで入力してください。";
                }
                else
                {
                    return;
                }

                accountObject.SetActive(false);
                enterNameObject.SetActive(true);
                _ERROR_TextN11.enabled = false;
            }
            else
            {
                _ERROR_TextL01.text = "新規登録に失敗しました。";
                _ERROR_TextL01.enabled = true;
            }
        }
    }

    public void ReturnAccountButton()//アカウントから戻るボタン
    {
        _audioSource.PlayOneShot(_se01);//SEを鳴らす

        if (initialSelect == 1)//ログインの場合
        {
            accountObject.SetActive(false);//L01.アカウントの入力画面
            initialSelectObject.SetActive(true);//L00.ログイン/新規登録の選択画面
        }
        if (initialSelect == 2)//新規登録の場合
        {
            accountObject.SetActive(false);//L01.アカウントの入力画面
            personSelectObject.SetActive(true);//N00.保護者側/高齢者側の選択画面
        }

        _audioSource.PlayOneShot(_se01);//SEを鳴らす

    }

    public void DecisionNameButton()//名前決定ボタン
    {
        _audioSource.PlayOneShot(_se01);//SEを鳴らす

        // 名前の入力チェック
        if (personSelect == 1 && string.IsNullOrWhiteSpace(elderName))
        {
            _ERROR_TextN11.text = "名前を入力してください。";
            _ERROR_TextN11.enabled = true;//エラーテキスト表示
            return;
        }
        else if (personSelect == 2 && string.IsNullOrWhiteSpace(familyName))
        {
            _ERROR_TextN11.text = "名前を入力してください。";
            _ERROR_TextN11.enabled = true;//エラーテキスト表示
            return;
        }

        enterNameObject.SetActive(false);

        if (personSelect == 1) RegisterElderUser();//高齢者: 登録のみ(連携はタイトルで)
        else if (personSelect == 2) RegisterFamilyUser();//保護者: 登録のみ(連携はタイトルで)

        _ERROR_TextN11.enabled = false;//エラーテキスト非表示
    }

    public void ReturnNameButton()//名前から戻るボタン
    {
        enterNameObject.SetActive(false);//N11.名前、決定/戻るの選択画面
        accountObject.SetActive(true);//L01.アカウントの入力画面
        _ERROR_TextL01.enabled = false;//エラーテキスト非表示

        _audioSource.PlayOneShot(_se01);//SEを鳴らす
    }

    /*public void ReturnCertificationButton()//認証コードから戻るボタン
    {
        enterCertificationObject.SetActive(false);//N31.保護者側の認証コード入力選択画面
        accountObject.SetActive(true);//L01.アカウントの入力画面
        _ERROR_TextL01.enabled = false;//エラーテキスト非表示

        Debug.Log(personSelect);
    }*/

    public void IssuanceCertificationButton()//認証コードを仮定して次へ進むボタン
    {
        RegisterElderUser();

        _audioSource.PlayOneShot(_se01);//SEを鳴らす

    }

    public void DecisionCertificationButton()//認証コード決定ボタン
    {
        _audioSource.PlayOneShot(_se01);//SEを鳴らす

        if (code == null | code == "")//記入なしの場合
        {
            _ERROR_TextN31.text = "認証コードを入力してください。";
            _ERROR_TextN31.enabled = true;//エラーテキスト表示

            return;
        }
        else if (!int.TryParse(code, out int inputCode))//文字列などを intに変換するためのメソッド
        {
            _ERROR_TextN31.text = "数字を入力してください。";
            _ERROR_TextN31.enabled = true;

            return;
        }

        if (UserSession.HasUser) JoinElder();//コードの照合はサーバーで行う

        _Content_Confirmation_Text.text = code;//次の場面で表示される確認画面のテキストを、入力した認証コードに変更

        _TextN40.text = "こちらのゲーム内の名前で\n間違いないですか？";
    }

    public void DecisionButton()//決定ボタン
    {
        confirmationSelectObject.SetActive(false);//N40.確認事項、決定/キャンセルの選択画面
        completionObject.SetActive(true);//L50.入力完了画面
        _TextL50.text = "新規登録が完了しました。";//L50.

        _audioSource.PlayOneShot(_se01);//SEを鳴らす

    }

    public void CancelButton()//やり直すボタン
    {
        _audioSource.PlayOneShot(_se01);//SEを鳴らす

        if (personSelect == 1)//高齢者側の場合
        {
            confirmationSelectObject.SetActive(false);//N40.確認事項、決定/キャンセルの選択画面
            enterNameObject.SetActive(true);//N11.名前、決定/戻るの選択画面
            _ERROR_TextN11.enabled = false;//エラーテキスト非表示
        }
        else if (personSelect == 2)//保護者側の場合
        {
            confirmationSelectObject.SetActive(false);//N40.確認事項、決定/キャンセルの選択画面
            enterCertificationObject.SetActive(true);//N31.保護者側の認証コード入力選択画面
            _ERROR_TextN31.enabled = false;//エラーテキスト非表示
        }

    }

    //サーバー側
    public void TestApiButton()
    {
        apiClient.Get("games", (success, body, statusCode) =>
        {
            if (success)
            {
                Debug.Log("API通信成功！");
                Debug.Log("ステータスコード：" + statusCode);
                Debug.Log("取得データ：" + body);
            }
            else
            {
                Debug.LogError("API通信失敗！");
                Debug.Log(body);
            }
        });
    }

}

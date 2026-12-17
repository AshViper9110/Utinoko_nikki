using System.Linq;
using System.Net;
using System.Xml.Linq;
using AquaGarden.Api;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI; // LegacyのUIコンポーネントを使うために必要

/// <summary>
/// 画面を変化させるためのスクリプト
/// </summary>

public class SelectScript : MonoBehaviour
{
    //API
    [FormerlySerializedAs("apiManager")] [SerializeField] private GameApiClient apiClient;//
    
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
    [SerializeField] AudioClip SE;//SE
    AudioSource audioSource;

    [SerializeField] InputField _InputMailField;//
    [SerializeField] Text _MailText;//
    [SerializeField] InputField _InputPassField;//
    [SerializeField] Text _PassText;//

    [SerializeField] InputField _InputCodeField;//
    [SerializeField] Text _CodeText;//
    [SerializeField] InputField _InputNameField;//名前入力(高齢者側/保護者側共通)
    [SerializeField] Text _NameText;//

    //public GameObject initialSelectObject;//
    [SerializeField] GameObject initialSelectObject;//00.保護者側/高齢者側の選択画面
    [SerializeField] GameObject addressObject;//01.アドレスの入力画面

    [SerializeField] GameObject enterNameObject;//11.名前、決定/戻るの選択画面
    [SerializeField] GameObject issuanceCertificationObject;//21.高齢者側の認証コード発行画面
    [SerializeField] GameObject enterCertificationObject;//31.保護者側の認証コード入力選択画面

    [SerializeField] GameObject confirmationSelectObject;//40.確認事項、決定/キャンセルの選択画面
    [SerializeField] GameObject completionObject;//50.入力完了画面

    [SerializeField] Text _InputName_Text;//名前入力画面のタイトル(11.)
    [SerializeField] Text _ERROR_Text01;//「メールアドレス」と「パスワード」を入力すべきと表示するためのエラーテキスト
    [SerializeField] Text _ERROR_Text11;//「名前」を入力すべきと表示するためのエラーテキスト
    [SerializeField] Text _Name_Confirmation_Text;//ゲーム内の名前の入力内容を表示するためのテキスト
    [SerializeField] Text _ERROR_Text31;//「認証コード」を入力すべきと表示するためのエラーテキスト

    [SerializeField] Text _Text40;//40.確認事項、決定/キャンセルの選択画面…で使用するテキスト
    [SerializeField] Text _Content_Confirmation_Text;//確認事項時の、入力内容を表示するためのテキスト

    string mail = null;//入力したメールアドレス(Gmail)
    string pass = null;//入力したパスワード(password)

    string code = null;//入力した認証コード

    string elderName = null;//高齢者側の名前
    string familyName = null;//保護者側の名前

    int initialSelect = 0;//0=未設定/1=保護者側/2=高齢者側、判定

    //int randomNumber = Random.Range(100000, 1000000);//6桁のランダムな数字を生成
    /*int CreateRandomNumber()//6桁のランダムな数字を生成するテンプレート
    {
        return Random.Range(100000, 1000000);
    }*/
    int randomNumber;//6桁のランダムな数字の保存関数
    int CreateRandomNumber()//6桁のランダムな数字を生成
    {
        int number;
        string str;

        do
        {
            number = Random.Range(100000, 1000000);
            str = number.ToString();

        } while (
            // 同じ数字が4回以上ある場合
            str.GroupBy(c => c).Any(g => g.Count() >= 4)||
            // 昇順の連番を除外
            str == "123456" ||
            str == "234567" ||
            str == "345678" ||
            str == "456789" ||
            //降順の連番を除外
            str == "543210" ||
            str == "654321" ||
            str == "765432" ||
            str == "876543" ||
            str == "987654"
        );

        return number;
    }

    public enum EditorTestRole { None, Elder, Family }
    [Header("Editor test (UNITY_EDITOR only): skip login and jump to the game / family dashboard")]
    [SerializeField] EditorTestRole editorTestRole = EditorTestRole.None;
    [SerializeField] int editorTestElderId = 1;//elder_users.id used for the test session

    [SerializeField] Text _LinkCodeText;//elder: link code shown after registration

    [System.Serializable] class JoinResp { public int link_id; public string status; }
    [System.Serializable] class LinkRow { public int id; public string status; }
    [System.Serializable] class LinkRows { public LinkRow[] items; }

    void FinishJoin(string body)
    {
        UserSession.SaveElderLink(body);
        enterCertificationObject.SetActive(false);
        completionObject.SetActive(true);
        Invoke(nameof(GoMenu), 1f);
    }

    //family: wait until the elder approves the request (poll every 3s, up to 10 min)
    System.Collections.IEnumerator WaitApproval(int linkId, string joinBody)
    {
        _ERROR_Text31.text = "Waiting for the elder's approval...";
        _ERROR_Text31.enabled = true;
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
            if (state == "rejected") { _ERROR_Text31.text = "The request was rejected."; yield break; }
        }
        _ERROR_Text31.text = "Approval timed out. Please try again.";
    }

    //elder: stay on the code screen until a family member is approved, then go to the menu
    System.Collections.IEnumerator WaitElderApproved()
    {
        while (true)
        {
            yield return new WaitForSeconds(3f);
            bool done = false, approved = false;
            apiClient.Get("family-link?status=approved&elder_user_id=" + UserSession.UserId, (ok, b, s) =>
            {
                approved = ok && b != null && b.Trim().Length > 2;
                done = true;
            });
            while (!done) yield return null;
            if (approved) { GoMenu(); yield break; }
        }
    }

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
                _ERROR_Text31.text = "Code mismatch";
                _ERROR_Text31.enabled = true;
                enterCertificationObject.SetActive(true);
                completionObject.SetActive(false);
            }
        });
    }

    static string DeviceUid() => UserSession.GetOrCreateUid();

    public void ReloadTitle() => UnityEngine.SceneManagement.SceneManager.LoadScene(UserSession.LoginScene);

    public void GoMenu() => UnityEngine.SceneManagement.SceneManager.LoadScene(UserSession.NextScene);

    //API
    public void RegisterElderUser()//高齢者側の登録(仮)
    {
        UserRegisterRequest request = new UserRegisterRequest();

        // 入力された名前
        request.name = elderName;

        // Firebase未導入のため、現在は仮のUID
        request.firebase_uid = "elder_" + DeviceUid();

        // JSONに変換
        string json = JsonUtility.ToJson(request);

        // 高齢者ユーザー登録API
        apiClient.Post("elder-user", json,
            (success, body, statusCode) =>
            {
                if (success)
                {
                    Debug.Log("高齢者ユーザー登録成功！");

                    issuanceCertificationObject.SetActive(false);//21.高齢者側の認証コード発行画面
                    UserSession.Save("elder", body); ElderLinkApproval.Ensure(); Text codeLabel = _LinkCodeText != null ? _LinkCodeText : completionObject.GetComponentInChildren<Text>(true); if (codeLabel != null) codeLabel.text = "\u8a8d\u8a3c\u30b3\u30fc\u30c9: " + UserSession.LinkCode; Debug.Log("[Auth] server link code: " + UserSession.LinkCode); Invoke(nameof(GoMenu), 1f);
                    completionObject.SetActive(true);//50.入力完了画面
                }
                else
                {
                    Debug.LogError("高齢者ユーザー登録失敗！");
                }
            });
    }

    public void RegisterFamilyUser()//保護者側の登録(仮)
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

                    enterCertificationObject.SetActive(false);//31.保護者側の認証コード入力選択画面
                    UserSession.Save("family", body); completionObject.SetActive(true); Invoke(nameof(ReloadTitle), 1f);
                    //50.入力完了画面

                }
                else
                {
                    Debug.LogError("家族ユーザー登録失敗！");
                }
            });
    }

    //Unity

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
#if UNITY_EDITOR
        if (editorTestRole == EditorTestRole.Elder || editorTestRole == EditorTestRole.Family)//editor test: skip login and server
        {
            UserSession.StartTestSession(editorTestRole == EditorTestRole.Elder, editorTestElderId);
            GoMenu();
            return;
        }
#endif
#if UNITY_EDITOR
        if (editorTestRole == EditorTestRole.None) UserSession.Logout();//editor None: always start from first-time registration
#endif
        if (UserSession.IsReady) { GoMenu(); return; }
        mail = null;//入力したメールアドレス
        pass = null;//入力したパスワード

        code = null;//入力した認証コード
        elderName = null;//高齢者側の名前
        familyName = null;//保護者側の名前

        initialSelect = 0;//0=未設定/1=保護者側/2=高齢者側、判定

        initialSelectObject.SetActive(true);//00.保護者側/高齢者側の選択画面

        addressObject.SetActive(false);//01.アドレスの入力画面
        _ERROR_Text01.enabled = false;//エラーテキスト非表示

        enterNameObject.SetActive(false);//11.名前、決定/戻るの選択画面
        _ERROR_Text11.enabled = false;//エラーテキスト非表示

        issuanceCertificationObject.SetActive(false);//21.高齢者側の認証コード発行画面

        enterCertificationObject.SetActive(false);//31.保護者側の認証コード入力選択画面
        _ERROR_Text31.enabled = false;//エラーテキスト非表示

        confirmationSelectObject.SetActive(false);//40.確認事項、決定/キャンセルの選択画面

        completionObject.SetActive(false);//50.入力完了画面

        //title: a registered family member who is not linked yet goes to the link-code entry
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
    }
    public void OnValuePassChanged()//パスワード入力判定
    {
        string inputPassString = _InputPassField.text; // 文字列を取得
        pass = inputPassString;
    }

    public void OnValueCodeChanged()//認証コード入力判定
    {
        string inputCodeString = _InputCodeField.text; // 文字列を取得

        code = inputCodeString;
    }
    public void OnValueNameChanged()//名前入力判定(高齢者側 / 保護者側共通)
    {
        string inputNameString = _InputNameField.text;

        if (initialSelect == 1)//高齢者側の場合
        {
            elderName = inputNameString;
        }
        else if (initialSelect == 2)//保護者側の場合
        {
            familyName = inputNameString;
        }
    }

    public void ElderButton()//高齢者側ボタン
    {
        initialSelectObject.SetActive(false);//00.保護者側/高齢者側の選択画面
        initialSelect = 1;
        addressObject.SetActive(true);//01.アドレスの入力画面

    }

    public void FamilyButton()//保護者側ボタン
    {
        initialSelectObject.SetActive(false);//00.保護者側/高齢者側の選択画面
        initialSelect = 2;
        addressObject.SetActive(true);//01.アドレスの入力画面

    }

    public void DecisionAddressButton()//アドレス決定ボタン
    {
        if (mail == null | mail == "")//記入なしの場合
        {
            _ERROR_Text01.text = "メールアドレスを入力してください。";
            _ERROR_Text01.enabled = true;//エラーテキスト表示
            //Debug.Log("mail を入力してください。");

            return;
        }
        if (pass == null | pass == "")//記入なしの場合
        {
            _ERROR_Text01.text = "パスワードを入力してください。";
            _ERROR_Text01.enabled = true;//エラーテキスト表示
            //Debug.Log("pass を入力してください。");

            return;
        }

        if (initialSelect == 1)//高齢者側の場合
        {
            _InputName_Text.text = "ゲーム内で使用する\nお名前を入力してください。";//11.

            addressObject.SetActive(false);//01.アドレスの入力画面
            enterNameObject.SetActive(true);//11.名前、決定/戻るの選択画面
            _ERROR_Text11.enabled = false;//エラーテキスト非表示

        }
        else if (initialSelect == 2)//保護者側の場合
        {
            _InputName_Text.text = "あなたのお名前を\nフルネームで入力してください。";//11.

            addressObject.SetActive(false);//01.アドレスの入力画面
            enterNameObject.SetActive(true);//11.名前、決定/戻るの選択画面
            _ERROR_Text11.enabled = false;//エラーテキスト非表示

        }

    }

    public void DecisionNameButton()//名前決定ボタン
    {
        // 名前の入力チェック
        if (initialSelect == 1 && string.IsNullOrWhiteSpace(elderName))
        {
            _ERROR_Text11.text = "名前を入力してください。";
            _ERROR_Text11.enabled = true;//エラーテキスト表示
            return;
        }
        else if (initialSelect == 2 && string.IsNullOrWhiteSpace(familyName))
        {
            _ERROR_Text11.text = "名前を入力してください。";
            _ERROR_Text11.enabled = true;//エラーテキスト表示
            return;
        }

        enterNameObject.SetActive(false);

        if (initialSelect == 1) RegisterElderUser();//elder: register, no linking here
        else if (initialSelect == 2) RegisterFamilyUser();//family: register, linking is done from the title

        _ERROR_Text11.enabled = false;//エラーテキスト非表示
    }

    public void ReturnElderNameButton()//名前から戻るボタン
    {
        enterNameObject.SetActive(false);//11.名前、決定/戻るの選択画面
        addressObject.SetActive(true);//01.アドレスの入力画面
        _ERROR_Text01.enabled = false;//エラーテキスト非表示
    }

    public void ReturnCertificationButton()//認証コードから戻るボタン
    {
        enterCertificationObject.SetActive(false);//31.保護者側の認証コード入力選択画面
        addressObject.SetActive(true);//01.アドレスの入力画面
        _ERROR_Text01.enabled = false;//エラーテキスト非表示

    }

    public void IssuanceCertificationButton()//認証コードを仮定して次へ進むボタン
    {
        RegisterElderUser();
    }

    public void DecisionCertificationButton()//認証コード決定ボタン
    {
        if (code == null | code == "")//記入なしの場合
        {
            _ERROR_Text31.text = "認証コードを入力してください。";
            _ERROR_Text31.enabled = true;//エラーテキスト表示

            return;
        }
        else if (!int.TryParse(code, out int inputCode))//文字列などを intに変換するためのメソッド
        {
            _ERROR_Text31.text = "数字を入力してください。";
            _ERROR_Text31.enabled = true;

            return;
        }

        if (UserSession.HasUser) JoinElder(); else RegisterFamilyUser();

        _Content_Confirmation_Text.text = code;//次の場面で表示される確認画面のテキストを、入力した認証コードに変更

        _Text40.text = "こちらのゲーム内の名前で\n間違いないですか？";
    }

    public void DecisionButton()//決定ボタン
    {
        confirmationSelectObject.SetActive(false);//40.確認事項、決定/キャンセルの選択画面
        completionObject.SetActive(true);//50.入力完了画面
    }

    public void CancelButton()//やり直すボタン
    {
        if (initialSelect == 1)//高齢者側の場合
        {
            confirmationSelectObject.SetActive(false);//40.確認事項、決定/キャンセルの選択画面
            enterNameObject.SetActive(true);//11.名前、決定/戻るの選択画面
            _ERROR_Text11.enabled = false;//エラーテキスト非表示
        }
        else if (initialSelect == 2)//保護者側の場合
        {
            confirmationSelectObject.SetActive(false);//40.確認事項、決定/キャンセルの選択画面
            enterCertificationObject.SetActive(true);//31.保護者側の認証コード入力選択画面
            _ERROR_Text31.enabled = false;//エラーテキスト非表示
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
            }
            else
            {
                Debug.LogError("API通信失敗！");
            }
        });
    }

}

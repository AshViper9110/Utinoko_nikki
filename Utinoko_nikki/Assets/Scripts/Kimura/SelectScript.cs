using System.Linq;
using System.Net;
using System.Xml.Linq;
using UnityEngine;
using UnityEngine.UI; // LegacyのUIコンポーネントを使うために必要

/// <summary>
/// 画面を変化させるためのスクリプト
/// </summary>

public class SelectScript : MonoBehaviour
{
    //API
    [SerializeField] private ApiManager apiManager;//
    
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

    [SerializeField] GameObject initialSelectObject;//L00.ログイン/新規登録の選択画面
    [SerializeField] GameObject personSelectObject;//N00.保護者側/高齢者側の選択画面
    [SerializeField] GameObject addressObject;//L01.アドレスの入力画面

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

    string code = null;//入力した認証コード

    string elderName = null;//高齢者側の名前
    string familyName = null;//保護者側の名前

    int initialSelect = 0;//0=未設定｜1=ログイン｜2=新規登録
    int personSelect = 0;//0=未設定｜1=保護者側｜2=高齢者側、判定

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

    //API
    public void RegisterElderUser()//高齢者側の登録(仮)
    {
        UserRegisterRequest request = new UserRegisterRequest();

        // 入力された名前
        request.name = elderName;

        // Firebase未導入のため、現在は仮のUID
        request.firebase_uid = "test_elder_uid_002";

        // JSONに変換
        string json = JsonUtility.ToJson(request);

        // 高齢者ユーザー登録API
        apiManager.Post("elder-user", json,
            (success, body, statusCode) =>
            {
                if (success)
                {
                    Debug.Log("高齢者ユーザー登録成功！");
                    Debug.Log("ステータスコード：" + statusCode);
                    Debug.Log(body);

                    issuanceCertificationObject.SetActive(false);//N21.高齢者側の認証コード発行画面
                    completionObject.SetActive(true);//L50.入力完了画面
                    _TextL50.text = "新規登録が完了しました。";//L50.
                }
                else
                {
                    Debug.LogError("高齢者ユーザー登録失敗！");
                    Debug.Log(body);
                }
            });
    }

    public void RegisterFamilyUser()//保護者側の登録(仮)
    {
        UserRegisterRequest request = new UserRegisterRequest();

        request.name = name;
        request.firebase_uid = "test_family_uid_002";

        string json = JsonUtility.ToJson(request);

        apiManager.Post("family-user", json,
            (success, body, statusCode) =>
            {
                if (success)
                {
                    Debug.Log("家族ユーザー登録成功！");
                    Debug.Log(body);

                    enterCertificationObject.SetActive(false);//N31.保護者側の認証コード入力選択画面
                    completionObject.SetActive(true);//L50.入力完了画面

                }
                else
                {
                    Debug.LogError("家族ユーザー登録失敗！");
                    Debug.Log(body);
                }
            });
    }

    //Unity

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mail = null;//入力したメールアドレス
        pass = null;//入力したパスワード

        code = null;//入力した認証コード
        elderName = null;//高齢者側の名前
        familyName = null;//保護者側の名前

        personSelect = 0;//0=未設定/1=保護者側/2=高齢者側、判定

        initialSelectObject.SetActive(true);//L00.ログイン/新規登録の選択画面
        personSelectObject.SetActive(false);//N00.保護者側/高齢者側の選択画面

        addressObject.SetActive(false);//L01.アドレスの入力画面
        _ERROR_TextL01.enabled = false;//エラーテキスト非表示

        enterNameObject.SetActive(false);//N11.名前、決定/戻るの選択画面
        _ERROR_TextN11.enabled = false;//エラーテキスト非表示

        issuanceCertificationObject.SetActive(false);//N21.高齢者側の認証コード発行画面

        enterCertificationObject.SetActive(false);//N31.保護者側の認証コード入力選択画面
        _ERROR_TextN31.enabled = false;//エラーテキスト非表示

        confirmationSelectObject.SetActive(false);//N40.確認事項、決定/キャンセルの選択画面

        completionObject.SetActive(false);//L50.入力完了画面

        randomNumber = CreateRandomNumber();//6桁のランダムな数字を生成
        Debug.Log(randomNumber);//6桁のランダムな数字を表示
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
        addressObject.SetActive(true);//L01.アドレスの入力画面
        _DecisionName_Button_Text.text = "ログイン";

        Debug.Log(personSelect);
    }
    public void NewRegistrationButton()//新規登録ボタン
    {
        initialSelectObject.SetActive(false);//L00.ログイン/新規登録の選択画面
        initialSelect = 2;
        personSelectObject.SetActive(true);//N00.保護者側/高齢者側の選択画面
        _DecisionName_Button_Text.text = "新規登録";

        Debug.Log(personSelect);
    }

    public void ElderButton()//高齢者側ボタン
    {
        personSelectObject.SetActive(false);//N00.保護者側/高齢者側の選択画面
        personSelect = 1;
        addressObject.SetActive(true);//L01.アドレスの入力画面

        Debug.Log(personSelect);
    }
    public void FamilyButton()//保護者側ボタン
    {
        personSelectObject.SetActive(false);//N00.保護者側/高齢者側の選択画面
        personSelect = 2;
        addressObject.SetActive(true);//L01.アドレスの入力画面

        Debug.Log(personSelect);
    }

    public void DecisionAddressButton()//アドレス決定ボタン
    {
        if (mail == null | mail == "")//記入なしの場合
        {
            _ERROR_TextL01.text = "メールアドレスを入力してください。";
            _ERROR_TextL01.enabled = true;//エラーテキスト表示
            //Debug.Log("mail を入力してください。");

            return;
        }
        if (pass == null | pass == "")//記入なしの場合
        {
            _ERROR_TextL01.text = "パスワードを入力してください。";
            _ERROR_TextL01.enabled = true;//エラーテキスト表示
            //Debug.Log("pass を入力してください。");

            return;
        }

        if (initialSelect == 1)//ログインの場合
        {
            addressObject.SetActive(false);//L01.アドレスの入力画面
            completionObject.SetActive(true);//L50.入力完了画面
            _TextL50.text = "ログインが完了しました。";//L50.

            Debug.Log(randomNumber);//6桁のランダムな数字を表示
        }
        if (initialSelect == 2)//新規登録の場合
        {
            if (personSelect == 1)//高齢者側の場合
            {
                _InputName_Text.text = "ゲーム内で使用する\nお名前を入力してください。";//N11.

                addressObject.SetActive(false);//L01.アドレスの入力画面
                enterNameObject.SetActive(true);//N11.名前、決定/戻るの選択画面
                _ERROR_TextN11.enabled = false;//エラーテキスト非表示

                Debug.Log(randomNumber);//6桁のランダムな数字を表示
            }
            else if (personSelect == 2)//保護者側の場合
            {
                _InputName_Text.text = "あなたのお名前を\nフルネームで入力してください。";//N11.

                addressObject.SetActive(false);//L01.アドレスの入力画面
                enterNameObject.SetActive(true);//N11.名前、決定/戻るの選択画面
                _ERROR_TextN11.enabled = false;//エラーテキスト非表示

                Debug.Log(randomNumber);//6桁のランダムな数字を表示
            }
        }

    }

    public void DecisionNameButton()//名前決定ボタン
    {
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

        if (personSelect == 1)//高齢者側の場合
        {
            issuanceCertificationObject.SetActive(true);//N21.高齢者側の認証コード発行画面
            _Name_Confirmation_Text.text = elderName;
        }
        else if (personSelect == 2)//保護者側の場合
        {
            enterCertificationObject.SetActive(true);//N31.保護者側の認証コード入力選択画面
            Debug.Log("FamilyName; " + familyName);
        }

        _ERROR_TextN11.enabled = false;//エラーテキスト非表示
    }

    public void ReturnNameButton()//名前から戻るボタン
    {
        enterNameObject.SetActive(false);//N11.名前、決定/戻るの選択画面
        addressObject.SetActive(true);//L01.アドレスの入力画面
        _ERROR_TextL01.enabled = false;//エラーテキスト非表示
    }

    public void ReturnCertificationButton()//認証コードから戻るボタン
    {
        enterCertificationObject.SetActive(false);//N31.保護者側の認証コード入力選択画面
        addressObject.SetActive(true);//L01.アドレスの入力画面
        _ERROR_TextL01.enabled = false;//エラーテキスト非表示

        Debug.Log(personSelect);
    }

    public void IssuanceCertificationButton()//認証コードを仮定して次へ進むボタン
    {
        RegisterElderUser();
    }

    public void DecisionCertificationButton()//認証コード決定ボタン
    {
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
        else if (inputCode != randomNumber)//認証コードが一致しない場合
        {
            _ERROR_TextN31.text = "認証コードが一致していません。";
            _ERROR_TextN31.enabled = true;

            return;
        }

        RegisterFamilyUser();

        _Content_Confirmation_Text.text = code;//次の場面で表示される確認画面のテキストを、入力した認証コードに変更

        _TextN40.text = "こちらのゲーム内の名前で\n間違いないですか？";
    }

    public void DecisionButton()//決定ボタン
    {
        confirmationSelectObject.SetActive(false);//N40.確認事項、決定/キャンセルの選択画面
        completionObject.SetActive(true);//L50.入力完了画面
        _TextL50.text = "新規登録が完了しました。";//L50.
    }

    public void CancelButton()//やり直すボタン
    {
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
        apiManager.Get("games", (success, body, statusCode) =>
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

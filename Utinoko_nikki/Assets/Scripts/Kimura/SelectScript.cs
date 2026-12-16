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

    //Unity
    [SerializeField] AudioClip SE;//SE
    AudioSource audioSource;

    [SerializeField] InputField _InputMailField;//
    [SerializeField] Text _MailText;//
    [SerializeField] InputField _InputPassField;//
    [SerializeField] Text _PassText;//

    [SerializeField] InputField _InputCodeField;//
    [SerializeField] Text _CodeText;//
    [SerializeField] InputField _InputNameField;//
    [SerializeField] Text _NameText;//

    //public GameObject initialSelectObject;//
    [SerializeField] GameObject initialSelectObject;//00.保護者側/高齢者側の選択画面
    [SerializeField] GameObject addressObject;//01.アドレスの入力画面

    [SerializeField] GameObject enterNameObject;//11.名前、決定/戻るの選択画面
    [SerializeField] GameObject issuanceCertificationObject;//12.高齢者側の認証コード発行画面
    [SerializeField] GameObject enterCertificationObject;//21.保護者側の認証コード入力選択画面

    [SerializeField] GameObject confirmationSelectObject;//40.確認事項、決定/キャンセルの選択画面
    [SerializeField] GameObject completionObject;//50.入力完了画面

    [SerializeField] Text _ERROR_Text01;//「メールアドレス」と「パスワード」を入力すべきと表示するためのエラーテキスト
    [SerializeField] Text _ERROR_Text11;//「名前」を入力すべきと表示するためのエラーテキスト
    [SerializeField] Text _Name_Confirmation_Text;//ゲーム内の名前の入力内容を表示するためのテキスト
    [SerializeField] Text _ERROR_Text21;//「認証コード」を入力すべきと表示するためのエラーテキスト

    [SerializeField] Text _Text40;//40.確認事項、決定/キャンセルの選択画面…で使用するテキスト
    [SerializeField] Text _Content_Confirmation_Text;//確認事項時の、入力内容を表示するためのテキスト

    string mail = null;//入力したメールアドレス(Gmail)
    string pass = null;//入力したパスワード(password)

    string code = null;//入力した認証コード
    string name = null;//入力した名前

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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mail = null;//入力したメールアドレス
        pass = null;//入力したパスワード

        code = null;//入力した認証コード
        name = null;//入力した名前

        initialSelect = 0;//0=未設定/1=保護者側/2=高齢者側、判定

        initialSelectObject.SetActive(true);//00.保護者側/高齢者側の選択画面

        addressObject.SetActive(false);//01.アドレスの入力画面
        _ERROR_Text01.enabled = false;//エラーテキスト非表示

        enterNameObject.SetActive(false);//11.名前、決定/戻るの選択画面
        _ERROR_Text11.enabled = false;//エラーテキスト非表示

        issuanceCertificationObject.SetActive(false);//12.高齢者側の認証コード発行画面

        enterCertificationObject.SetActive(false);//21.保護者側の認証コード入力選択画面
        _ERROR_Text21.enabled = false;//エラーテキスト非表示

        confirmationSelectObject.SetActive(false);//40.確認事項、決定/キャンセルの選択画面

        completionObject.SetActive(false);//50.入力完了画面

        randomNumber = CreateRandomNumber();//6桁のランダムな数字を生成
        Debug.Log(randomNumber);//6桁のランダムな数字を表示
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //Unity側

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
    public void OnValueNameChanged()//名前入力判定
    {
        string inputNameString = _InputNameField.text; // 文字列を取得
        name = inputNameString;
        Debug.Log("Name;  " + name);
    }

    public void ElderButton()//高齢者側ボタン
    {
        initialSelectObject.SetActive(false);//00.保護者側/高齢者側の選択画面
        initialSelect = 1;
        addressObject.SetActive(true);//01.アドレスの入力画面

        Debug.Log(initialSelect);
    }

    public void FamilyButton()//保護者側ボタン
    {
        initialSelectObject.SetActive(false);//00.保護者側/高齢者側の選択画面
        initialSelect = 2;
        addressObject.SetActive(true);//01.アドレスの入力画面

        Debug.Log(initialSelect);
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
            addressObject.SetActive(false);//01.アドレスの入力画面
            enterNameObject.SetActive(true);//11.名前、決定/戻るの選択画面
            _ERROR_Text11.enabled = false;//エラーテキスト非表示
        }
        else if (initialSelect == 2)//保護者側の場合
        {
            addressObject.SetActive(false);//01.アドレスの入力画面
            enterCertificationObject.SetActive(true);//21.保護者側の認証コード入力選択画面
            _ERROR_Text21.enabled = false;//エラーテキスト非表示

            Debug.Log(randomNumber);//6桁のランダムな数字を表示
        }

    }

    public void DecisionNameButton()//名前決定ボタン
    {
        if (name == null | name == "")//記入なしの場合
        {
            _ERROR_Text11.text = "名前を入力してください。";
            _ERROR_Text11.enabled = true;//エラーテキスト表示
            //Debug.Log("name を入力してください。");

            return;
        }

        enterNameObject.SetActive(false);//11.名前、決定/戻るの選択画面
        issuanceCertificationObject.SetActive(true);//12.高齢者側の認証コード発行画面

        _Name_Confirmation_Text.text = name;//次の場面で表示される確認画面のテキストを、入力した名前に変更
        //int number = CreateRandomNumber();//6桁のランダムな数字を生成
        Debug.Log(randomNumber);//6桁のランダムな数字を表示
    }
    public void ReturnNameButton()//名前から戻るボタン
    {
        enterNameObject.SetActive(false);//11.名前、決定/戻るの選択画面
        addressObject.SetActive(true);//01.アドレスの入力画面
        _ERROR_Text01.enabled = false;//エラーテキスト非表示
    }

    public void ReturnCertificationButton()//認証コードから戻るボタン
    {
        enterCertificationObject.SetActive(false);//21.保護者側の認証コード入力選択画面
        addressObject.SetActive(true);//01.アドレスの入力画面
        _ERROR_Text01.enabled = false;//エラーテキスト非表示

        Debug.Log(initialSelect);
    }

    public void IssuanceCertificationButton()//認証コードを仮定して次へ進むボタン
    {
        issuanceCertificationObject.SetActive(false);//12.高齢者側の認証コード発行画面
        //confirmationSelectObject.SetActive(true);//40.確認事項、決定/キャンセルの選択画面
        completionObject.SetActive(true);//50.入力完了画面

    }

    public void DecisionCertificationButton()//認証コード決定ボタン
    {
        if (code == null | code == "")//記入なしの場合
        {
            _ERROR_Text21.text = "認証コードを入力してください。";
            _ERROR_Text21.enabled = true;//エラーテキスト表示

            return;
        }
        else if (!int.TryParse(code, out int inputCode))//文字列などを intに変換するためのメソッド
        {
            _ERROR_Text21.text = "数字を入力してください。";
            _ERROR_Text21.enabled = true;

            return;
        }
        else if (inputCode != randomNumber)//認証コードが一致しない場合
        {
            _ERROR_Text21.text = "認証コードが一致していません。";
            _ERROR_Text21.enabled = true;

            return;
        }

        enterCertificationObject.SetActive(false);//21.保護者側の認証コード入力選択画面
        confirmationSelectObject.SetActive(true);//40.確認事項、決定/キャンセルの選択画面

        _Content_Confirmation_Text.text = code;//次の場面で表示される確認画面のテキストを、入力した認証コードに変更

        _Text40.text = "こちらのゲーム内の名前で\n間違いないですか？(仮)";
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
            enterCertificationObject.SetActive(true);//21.保護者側の認証コード入力選択画面
            _ERROR_Text21.enabled = false;//エラーテキスト非表示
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

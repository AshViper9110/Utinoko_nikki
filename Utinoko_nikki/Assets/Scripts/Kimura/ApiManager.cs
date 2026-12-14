using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class ApiManager : MonoBehaviour
{
    // サーバーのURL｜※仮
    [SerializeField] private string baseUrl = "https://example.com/api";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    // JSON形式でPOST送信する
    public IEnumerator PostJson<T>(
        string endpoint,
        object requestData,
        Action<T> onSuccess,
        Action<string> onError
    )
    {
        // JSONに変換
        string json = JsonUtility.ToJson(requestData);

        // 送信先URL
        string url = baseUrl + endpoint;

        // HTTP通信
        using (UnityWebRequest request =
            new UnityWebRequest(url, "POST"))
        {
            // 送信するデータを設定
            byte[] bodyRaw = Encoding.UTF8.GetBytes(json);

            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();

            // JSON形式で送信することを指定
            request.SetRequestHeader(
                "Content-Type",
                "application/json"
            );

            // サーバーに送信
            yield return request.SendWebRequest();

            // 通信結果を確認
            if (request.result == UnityWebRequest.Result.Success)
            {
                Debug.Log("API通信成功！");
                Debug.Log(request.downloadHandler.text);

                // サーバーから返されたJSONを変換
                T response = JsonUtility.FromJson<T>(
                    request.downloadHandler.text
                );

                onSuccess?.Invoke(response);
            }
            else
            {
                Debug.LogError(
                    "API通信失敗：" + request.error
                );

                Debug.LogError(
                    "サーバー応答：" +
                    request.downloadHandler.text
                );

                onError?.Invoke(request.error);
            }
        }
    }
}

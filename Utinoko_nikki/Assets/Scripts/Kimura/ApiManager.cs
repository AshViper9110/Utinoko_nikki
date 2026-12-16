using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// API通信を担当するスクリプト
/// GET・POST・PUT・DELETEに対応
/// </summary>

public class ApiManager : MonoBehaviour
{
    [Header("API設定")]
    [SerializeField] private string baseUrl = "http://localhost/api";
    //private string baseUrl = "https://example.com/api";

    [SerializeField] private int timeoutSeconds = 15;

    [Header("デバッグ設定")]
    [SerializeField] private bool logTraffic = true;


    // URLの末尾にある / を除去
    public string BaseUrl => baseUrl.TrimEnd('/');


    // GET：データ取得
    public void Get(
        string endpoint,
        Action<bool, string, long> onComplete)
    {
        Send("GET", endpoint, null, onComplete);
    }


    // POST：データ登録
    public void Post(
        string endpoint,
        string jsonBody,
        Action<bool, string, long> onComplete)
    {
        Send("POST", endpoint, jsonBody, onComplete);
    }


    // PUT：データ更新
    public void Put(
        string endpoint,
        string jsonBody,
        Action<bool, string, long> onComplete)
    {
        Send("PUT", endpoint, jsonBody, onComplete);
    }


    // DELETE：データ削除
    public void Delete(
        string endpoint,
        Action<bool, string, long> onComplete)
    {
        Send("DELETE", endpoint, null, onComplete);
    }


    // 通信前の確認
    private void Send(
        string method,
        string endpoint,
        string jsonBody,
        Action<bool, string, long> onComplete)
    {
        if (!isActiveAndEnabled)
        {
            onComplete?.Invoke(false, "ApiManagerが無効です。", 0);
            return;
        }

        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            onComplete?.Invoke(false, "Base URLが未設定です。", 0);
            return;
        }

        if (string.IsNullOrWhiteSpace(endpoint))
        {
            onComplete?.Invoke(false, "APIの接続先が未設定です。", 0);
            return;
        }

        string url = BaseUrl + "/" + endpoint.TrimStart('/');

        StartCoroutine(
            SendCoroutine(method, url, jsonBody, onComplete)
        );
    }


    // 実際のHTTP通信
    private IEnumerator SendCoroutine(
        string method,
        string url,
        string jsonBody,
        Action<bool, string, long> onComplete)
    {
        using (UnityWebRequest request =
            new UnityWebRequest(url, method))
        {
            request.downloadHandler = new DownloadHandlerBuffer();

            request.timeout = timeoutSeconds;

            // POST・PUTの場合はJSONを送信
            if (method == "POST" || method == "PUT")
            {
                byte[] body = Encoding.UTF8.GetBytes(
                    string.IsNullOrEmpty(jsonBody) ? "{}" : jsonBody
                );

                request.uploadHandler = new UploadHandlerRaw(body);

                request.SetRequestHeader(
                    "Content-Type",
                    "application/json"
                );
            }

            // JSON形式で応答を受け取る
            request.SetRequestHeader(
                "Accept",
                "application/json"
            );

            if (logTraffic && Debug.isDebugBuild)
            {
                Debug.Log("[API] 送信：" + method + " " + url);

                if (!string.IsNullOrEmpty(jsonBody))
                {
                    Debug.Log("[API] JSON：" + jsonBody);
                }
            }

            // 通信開始
            yield return request.SendWebRequest();

            long statusCode = request.responseCode;

            string responseBody =
                request.downloadHandler != null
                ? request.downloadHandler.text
                : "";

            bool success =
                request.result == UnityWebRequest.Result.Success;

            if (logTraffic && Debug.isDebugBuild)
            {
                Debug.Log("[API] 応答：" + statusCode);
                Debug.Log("[API] 内容：" + responseBody);
            }

            if (success)
            {
                onComplete?.Invoke(
                    true,
                    responseBody,
                    statusCode
                );
            }
            else
            {
                string error =
                    "HTTP " + statusCode + ": " + request.error
                    + "\n" + responseBody;

                Debug.LogError("[API] 通信失敗：" + error);

                onComplete?.Invoke(
                    false,
                    error,
                    statusCode
                );
            }
        }
    }
}

using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace AquaGarden.Api
{
    /// <summary>
    /// Laravel API との HTTP 通信を行う共通クライアント。
    /// 使い方:
    /// 1. シーンの GameObject にアタッチし、Inspector の Base URL を設定する（例: http://localhost/api）。
    /// 2. パスは Base URL からの相対で指定する。送信する JSON は JsonUtility.ToJson などで作る。
    /// <code>
    /// client.Get("items", (ok, body, status) => { /* body はレスポンス JSON。失敗時はエラー文 */ });
    /// client.Post("user-pets", json, (ok, body, status) => { });
    /// client.Put("user-pets/1", json, (ok, body, status) => { });
    /// client.Delete("user-pets/1", (ok, body, status) => { });
    /// </code>
    /// 通信はコルーチンで行い、結果はコールバックで返る。
    /// </summary>
    public sealed class GameApiClient : MonoBehaviour
    {
        /// <summary>API のベースURL。Inspector で設定する。</summary>
        [Header("Laravel API")]
        [SerializeField]
        private string baseUrl = "http://localhost/api";

        /// <summary>通信のタイムアウト（秒）。</summary>
        [SerializeField, Min(1)]
        private int timeoutSeconds = 15;

        /// <summary>通信内容をログに出すか（デバッグビルドとエディタのみ）。</summary>
        [Header("Debug")]
        [Tooltip("Log every request / response (debug builds and editor only).")]
        [SerializeField] private bool logTraffic = true;

        /// <summary>末尾の「/」を除いたベースURL。</summary>
        public string BaseUrl => baseUrl.TrimEnd('/');

        /// <summary>GET。取得に使う。結果は (成功, 本文またはエラー文, HTTPステータス)。</summary>
        public void Get(
            string path,
            Action<bool, string, long> onComplete)
        {
            Send("GET", path, null, onComplete);
        }

        /// <summary>POST。新規登録に使う。</summary>
        public void Post(
            string path,
            string jsonBody,
            Action<bool, string, long> onComplete)
        {
            Send("POST", path, jsonBody, onComplete);
        }

        /// <summary>PUT。更新に使う。</summary>
        public void Put(
            string path,
            string jsonBody,
            Action<bool, string, long> onComplete)
        {
            Send("PUT", path, jsonBody, onComplete);
        }

        /// <summary>DELETE。削除に使う。</summary>
        public void Delete(
            string path,
            Action<bool, string, long> onComplete)
        {
            Send("DELETE", path, null, onComplete);
        }

        /// <summary>設定を確認して通信を開始する。不備があればステータス 0 で失敗を返す。</summary>
        private void Send(
            string method,
            string path,
            string jsonBody,
            Action<bool, string, long> onComplete)
        {
            if (!isActiveAndEnabled)
            {
                onComplete?.Invoke(false, "GameApiClient が無効です。", 0);
                return;
            }

            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                onComplete?.Invoke(false, "API の Base URL が未設定です。", 0);
                return;
            }

            if (string.IsNullOrWhiteSpace(path))
            {
                onComplete?.Invoke(false, "API のパスが未設定です。", 0);
                return;
            }

            string url = BaseUrl + "/" + path.TrimStart('/');
            StartCoroutine(SendCoroutine(
                method, url, jsonBody, onComplete));
        }

        /// <summary>実際の通信を行い、結果をコールバックに渡すコルーチン。</summary>
        private IEnumerator SendCoroutine(
            string method,
            string url,
            string jsonBody,
            Action<bool, string, long> onComplete)
        {
            using (var request = new UnityWebRequest(url, method))
            {
                request.downloadHandler = new DownloadHandlerBuffer();
                request.timeout = timeoutSeconds;

                // 本文を送るメソッドだけ JSON を付ける（空なら {}）
                if (method == "POST" || method == "PUT" ||
                    method == "PATCH")
                {
                    byte[] body = Encoding.UTF8.GetBytes(
                        string.IsNullOrEmpty(jsonBody) ? "{}" : jsonBody);

                    request.uploadHandler = new UploadHandlerRaw(body);
                    request.SetRequestHeader(
                        "Content-Type", "application/json");
                }

                request.SetRequestHeader(
                    "Accept", "application/json");

                if (logTraffic && Debug.isDebugBuild)
                {
                    Debug.Log("[API] -> " + method + " " + url +
                        (string.IsNullOrEmpty(jsonBody) ? "" : "\n" + jsonBody), this);
                }

                // 応答時間のログ用
                float startedAt = Time.realtimeSinceStartup;

                yield return request.SendWebRequest();

                long statusCode = request.responseCode;
                string responseBody = request.downloadHandler != null
                    ? request.downloadHandler.text
                    : "";

                bool success =
                    request.result == UnityWebRequest.Result.Success;

                if (logTraffic && Debug.isDebugBuild)
                {
                    Debug.Log("[API] <- " + (success ? "OK " : "NG ") + statusCode + " " +
                        method + " " + url + " (" +
                        ((Time.realtimeSinceStartup - startedAt) * 1000f).ToString("F0") + "ms)\n" +
                        (responseBody.Length > 300 ? responseBody.Substring(0, 300) + "...(truncated)" : responseBody), this);
                }

                // 失敗時は本文の代わりにエラー内容を渡す
                if (success)
                {
                    onComplete?.Invoke(
                        true, responseBody, statusCode);
                }
                else
                {
                    string error =
                        $"HTTP {statusCode}: {request.error}\n" +
                        responseBody;

                    Debug.LogWarning(
                        $"API request failed: {method} {url}\n{error}",
                        this);

                    onComplete?.Invoke(
                        false, error, statusCode);
                }
            }
        }
    }
}

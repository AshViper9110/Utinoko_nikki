using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class VideoApiLoader : MonoBehaviour
{
    [SerializeField] private string apiUrl = "http://localhost:80/api/videos";
    [SerializeField] private int timeoutSeconds = 10;
   

    // 取得できたら通知
    public event Action<List<VideoItem>> Loaded;
    // 失敗したら通知
    public event Action<string> Failed;

    void Start() => StartCoroutine(Load());

    // 再取得したいときはボタンなどから呼ぶ
    public void Reload()
    {
        StopAllCoroutines();
        StartCoroutine(Load());
    }

    IEnumerator Load()
    {
        using (UnityWebRequest req = UnityWebRequest.Get(apiUrl))
        {
            req.timeout = timeoutSeconds;
            req.SetRequestHeader("Accept", "application/json");
            yield return req.SendWebRequest();

            if (req.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("取得失敗: " + req.error + " (" + apiUrl + ")");
                Failed?.Invoke(req.error);
                yield break;
            }

            string json = req.downloadHandler.text;
            Debug.Log("APIの返答: " + json);

            // [ ... ] を { "items": [ ... ] } に包む(すでに包まれている場合はそのまま)
            string trimmed = json.TrimStart();
            string wrapped = trimmed.StartsWith("[")
                ? "{\"items\":" + json + "}"
                : json;

            VideoListResponse res = null;
            try
            {
                res = JsonUtility.FromJson<VideoListResponse>(wrapped);
            }
            catch (Exception e)
            {
                Debug.LogError("JSON解析失敗: " + e.Message);
                Failed?.Invoke("JSON解析失敗");
                yield break;
            }

            if (res == null || res.items == null || res.items.Count == 0)
            {
                Failed?.Invoke("データが空です");
                yield break;
            }

            Loaded?.Invoke(res.items);
        }
    }
}

[Serializable]
public class VideoListResponse
{
    public List<VideoItem> items;
}
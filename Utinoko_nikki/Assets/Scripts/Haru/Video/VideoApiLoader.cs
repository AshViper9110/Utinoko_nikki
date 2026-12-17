using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using AquaGarden.Api;

public class VideoApiLoader : MonoBehaviour
{
    [SerializeField] private GameApiClient apiClient;
   

    // 取得できたら通知
    public event Action<List<VideoItem>> Loaded;
    // 失敗したら通知
    public event Action<string> Failed;

    void Start() => Load();

    // 再取得したいときはボタンなどから呼ぶ
    public void Reload()
    {
        Load();
    }

    int loadId;

    void Load()
    {
        if (apiClient == null) apiClient = FindFirstObjectByType<GameApiClient>();
        if (apiClient == null)
        {
            Failed?.Invoke("GameApiClient not found");
            return;
        }

        int myId = ++loadId;
        apiClient.Get("videos", (ok, json, status) =>
        {
            if (myId != loadId) return; // superseded by a newer Reload
            if (!ok)
            {
                Failed?.Invoke(json);
                return;
            }

            // [ ... ] to { "items": [ ... ] }
            string wrapped = json.TrimStart().StartsWith("[")
                ? "{\"items\":" + json + "}"
                : json;

            VideoListResponse res = null;
            try
            {
                res = JsonUtility.FromJson<VideoListResponse>(wrapped);
            }
            catch (Exception e)
            {
                Debug.LogError("JSON parse failed: " + e.Message);
                Failed?.Invoke("JSON parse failed");
                return;
            }

            if (res == null || res.items == null || res.items.Count == 0)
            {
                Failed?.Invoke("empty");
                return;
            }

            Loaded?.Invoke(res.items);
        });
    }
}

[Serializable]
public class VideoListResponse
{
    public List<VideoItem> items;
}
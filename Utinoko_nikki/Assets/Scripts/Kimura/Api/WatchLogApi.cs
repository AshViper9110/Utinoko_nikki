using System;
using AquaGarden.Systems;
using UnityEngine;

/// <summary>
/// API: 動画視聴を watch_logs (POST /api/watch-logs) に記録する。
/// videos_id は GET /api/videos から url 一致で取得する。
/// </summary>
public class WatchLogApi : MonoBehaviour
{
    [SerializeField] private ApiManager apiManager;

    [Serializable] private class VideoRow { public int id; public string url; }
    [Serializable] private class VideoList { public VideoRow[] items; }
    [Serializable] private class WatchLogRequest { public int elder_user_id; public int videos_id; }

    public void Send(string videoUrl, Action<bool> onComplete = null)
    {
        if (apiManager == null)
            apiManager = FindFirstObjectByType<ApiManager>();

        int elderUserId = TestIdentity.ResolveElderUserId();
        if (apiManager == null || elderUserId <= 0)
        {
            Debug.LogWarning("[WatchLog] ApiManagerまたはユーザーIDが未設定です。");
            onComplete?.Invoke(false);
            return;
        }

        apiManager.Get("videos", (ok, body, status) =>
        {
            int videoId = ok ? FindVideoId(body, videoUrl) : 0;
            if (videoId <= 0)
            {
                Debug.LogWarning("[WatchLog] videos に該当URLがありません: " + videoUrl);
                onComplete?.Invoke(false);
                return;
            }

            string json = JsonUtility.ToJson(new WatchLogRequest
            {
                elder_user_id = elderUserId,
                videos_id = videoId
            });

            apiManager.Post("watch-logs", json, (ok2, body2, status2) =>
            {
                if (!ok2) Debug.LogWarning("[WatchLog] 記録失敗: " + body2);
                onComplete?.Invoke(ok2);
            });
        });
    }

    private static int FindVideoId(string json, string url)
    {
        var list = JsonUtility.FromJson<VideoList>("{\"items\":" + json + "}");
        if (list?.items == null) return 0;
        foreach (var v in list.items)
            if (v.url == url) return v.id;
        return 0;
    }
}

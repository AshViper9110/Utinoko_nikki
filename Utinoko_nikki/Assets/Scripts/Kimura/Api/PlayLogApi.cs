using System;
using AquaGarden.Systems;
using AquaGarden.Api;
using UnityEngine;
using UnityEngine.Serialization;

/// <summary>
/// API: ゲーム結果を play_logs (POST /api/play-log) に記録する
/// 使い方: ゲーム終了処理で playLogApi.Send(gameId, score); を呼ぶ
/// </summary>
public class PlayLogApi : MonoBehaviour
{
    [FormerlySerializedAs("apiManager")] [SerializeField] private GameApiClient apiClient;

    [Serializable]
    private class PlayLogRequest
    {
        public int elder_user_id;
        public int game_id;
        public int score;
    }

    // ゲーム終了時に呼び出す
    public void Send(int gameId, int score, Action<bool> onComplete = null)
    {
        int elderUserId = TestIdentity.ResolveElderUserId();

        if (apiClient == null)
            apiClient = FindFirstObjectByType<GameApiClient>();

        if (apiClient == null || elderUserId <= 0)
        {
            Debug.LogWarning("[PlayLog] GameApiClientまたはユーザーIDが未設定です。");
            onComplete?.Invoke(false);
            return;
        }

        string json = JsonUtility.ToJson(new PlayLogRequest
        {
            elder_user_id = elderUserId,
            game_id = gameId,
            score = score
        });

        apiClient.Post("play-log", json, (ok, body, status) =>
        {
            if (!ok) Debug.LogWarning("[PlayLog] 記録失敗: " + body);
            onComplete?.Invoke(ok);
        });
    }
}

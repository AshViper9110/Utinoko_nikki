using AquaGarden.Systems;
using AquaGarden.Api;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

/// <summary>
/// 動画を半分まで再生したらタスククリア。報酬付与し、watch_logsに記録する。
/// </summary>
public class VideoTaskClear : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField, Range(0.1f, 1f)] private float clearRatio = 0.5f;

    private WatchLogApi watchLogApi;
    private bool cleared;

    private void Awake()
    {
        if (videoPlayer == null)
            videoPlayer = FindFirstObjectByType<VideoPlayer>();

        if (FindFirstObjectByType<GameApiClient>() == null)
            Debug.LogWarning("[VideoTaskClear] GameApiClient not found in scene; watch log will not be sent.");
        watchLogApi = gameObject.AddComponent<WatchLogApi>();
    }

    private void Update()
    {
        if (cleared || videoPlayer == null || !videoPlayer.isPlaying || videoPlayer.length <= 0)
            return;

        if (videoPlayer.time / videoPlayer.length < clearRatio)
            return;

        cleared = true;

        // 今日すでに完了済みなら報酬もログも重ねない
        var care = DailyCareManager.Instance;
        if (care != null)
        {
            if (care.IsCompleted) return;
            care.CompleteTest();
        }

        watchLogApi.Send(videoPlayer.url);
    }

    // 戻るボタン（左上）
    private void OnGUI()
    {
        float h = Screen.height * 0.08f;
        GUI.skin.button.fontSize = (int)(h * 0.45f);
        if (GUI.Button(new Rect(20, 20, h * 2.2f, h), "もどる"))
            SceneManager.LoadScene("MenuScene");
    }
}

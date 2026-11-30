using System.IO;
using UnityEngine;
using UnityEngine.Video;

public class VideoUrlChanger : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField]
    private string[] urls = {
        "https://emedia39.github.io/portfolio/Media/131_Game-Video.mp4",
        "https://emedia39.github.io/portfolio/Media/132_Game-Video.mp4",
        "https://emedia39.github.io/portfolio/Media/151_Minecraft-Video.mp4",
        "https://emedia39.github.io/portfolio/Media/171_TreeKai-Video.mp4"
    };

    private int current;

    void Start()
    {
        videoPlayer.errorReceived += (vp, msg) => Debug.LogError("“®‰æƒGƒ‰[: " + msg);
        videoPlayer.prepareCompleted += vp => vp.Play();
        Play(0);   // ‹N“®‚ÉÅ‰‚Ì“®‰æ‚ğÄ¶
    }

    public void Play(int index)
    {
        if (index < 0 || index >= urls.Length) return;
        current = index;

        videoPlayer.Stop();
        videoPlayer.source = VideoSource.Url;
        videoPlayer.url = urls[index];
        videoPlayer.Prepare();
    }

    public void Next() => Play((current + 1) % urls.Length);
    public void Previous() => Play((current - 1 + urls.Length) % urls.Length);
}
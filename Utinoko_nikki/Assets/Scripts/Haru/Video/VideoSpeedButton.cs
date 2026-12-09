using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using TMPro;

public class VideoSpeedButton : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private Button button;
    [SerializeField] private TMP_Text label;
    [SerializeField] private float[] speeds = { 0.5f, 1f, 1.5f, 2f };

    private int index = 1;   // èâä˙ÇÕ1î{ë¨

    void Start()
    {
        button.onClick.AddListener(Next);
        Apply();
    }

    void Next()
    {
        index = (index + 1) % speeds.Length;
        Apply();
    }

    void Apply()
    {
        if (videoPlayer.canSetPlaybackSpeed)
            videoPlayer.playbackSpeed = speeds[index];

        label.text = speeds[index] + "x";
    }
}
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using TMPro;

public class VideoToggleButton : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private Button button;
    [SerializeField] private TMP_Text label;

    void Start()
    {
        button.onClick.AddListener(Toggle);
        UpdateLabel();
    }

    void Toggle()
    {
        if (videoPlayer.isPlaying)
            videoPlayer.Pause();   // 一時停止(位置を保持)
        else
            videoPlayer.Play();    // 再生(一時停止位置から再開)

        UpdateLabel();
    }

    void UpdateLabel()
    {
        label.text = videoPlayer.isPlaying ? "II" : "I>";
    }
}
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Video;
using TMPro;

public class VideoSeekBar : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private Slider slider;
    [SerializeField] private TMP_Text timeText;

    private bool dragging;
    private bool wasPlaying;

    void Reset()
    {
        slider = GetComponent<Slider>();
    }

    void Start()
    {
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.onValueChanged.AddListener(OnSliderChanged);
    }

    void Update()
    {
        if (videoPlayer.length <= 0) return;   // 準備前はlengthが0

        // ドラッグ中以外は再生位置にバーを追従させる
        if (!dragging)
            slider.SetValueWithoutNotify((float)(videoPlayer.time / videoPlayer.length));

        if (timeText != null)
            timeText.text = $"{Format(videoPlayer.time)} / {Format(videoPlayer.length)}";
    }

    // ユーザー操作でバーが動いた時だけ呼ばれる
    void OnSliderChanged(float value)
    {
        if (videoPlayer.canSetTime && videoPlayer.length > 0)
            videoPlayer.time = value * videoPlayer.length;
    }

    public void OnPointerDown(PointerEventData e)
    {
        dragging = true;
        wasPlaying = videoPlayer.isPlaying;
        videoPlayer.Pause();                 // ドラッグ中は再生停止
    }

    public void OnPointerUp(PointerEventData e)
    {
        dragging = false;
        if (wasPlaying) videoPlayer.Play();  // 元が再生中なら再開
    }

    static string Format(double seconds)
    {
        var t = System.TimeSpan.FromSeconds(seconds);
        return t.TotalHours >= 1
            ? $"{(int)t.TotalHours}:{t.Minutes:00}:{t.Seconds:00}"
            : $"{t.Minutes}:{t.Seconds:00}";
    }
}

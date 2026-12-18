using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Video;

/// <summary>
/// 再生/停止アイコン + シークバー + 時間表示 + 10秒スキップ + 速度変更 + 自動非表示
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class VideoControls : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;

    [Header("再生/停止")]
    [SerializeField] private Button playPauseButton;
    [SerializeField] private Image icon;
    [SerializeField] private Sprite playSprite;
    [SerializeField] private Sprite pauseSprite;

    [Header("シークバー")]
    [SerializeField] private Slider seekBar;
    [SerializeField] private TMP_Text timeText;

    [Header("スキップ(任意)")]
    [SerializeField] private Button rewindButton;
    [SerializeField] private Button forwardButton;
    [SerializeField] private float skipSeconds = 10f;

    [Header("速度(任意)")]
    [SerializeField] private Button speedButton;
    [SerializeField] private TMP_Text speedLabel;
    [SerializeField] private float[] speeds = { 0.5f, 1f, 1.5f, 2f };

    [Header("自動非表示")]
    [SerializeField] private bool autoHide = true;
    [SerializeField] private float hideDelay = 2f;
    [SerializeField] private float fadeSpeed = 6f;

    private CanvasGroup group;
    private bool wantPlaying;
    private bool dragging;
    private bool wasPlaying;
    private int speedIndex = 1;
    private float lastActiveTime;
    private Vector3 lastMousePos;

    void Awake()
    {
        group = GetComponent<CanvasGroup>();
        lastActiveTime = Time.unscaledTime;
    }

    void Start()
    {
        // 動画側のイベントで状態を同期(プレイリストの自動再生にも追従する)
        videoPlayer.started += _ => { wantPlaying = true; UpdateIcon(); };
        videoPlayer.loopPointReached += _ => { wantPlaying = false; UpdateIcon(); };
        videoPlayer.prepareCompleted += _ => ApplySpeed();

        if (playPauseButton) playPauseButton.onClick.AddListener(Toggle);
        if (rewindButton) rewindButton.onClick.AddListener(() => SeekBy(-skipSeconds));
        if (forwardButton) forwardButton.onClick.AddListener(() => SeekBy(skipSeconds));
        if (speedButton) speedButton.onClick.AddListener(NextSpeed);

        if (seekBar)
        {
            seekBar.minValue = 0f;
            seekBar.maxValue = 1f;
            seekBar.onValueChanged.AddListener(OnSeekChanged);
            AddTrigger(seekBar.gameObject, EventTriggerType.PointerDown, BeginDrag);
            AddTrigger(seekBar.gameObject, EventTriggerType.PointerUp, EndDrag);
        }

        UpdateIcon();
        UpdateSpeedLabel();
    }

    void Update()
    {
        UpdateSeekBar();
        if (autoHide) UpdateVisibility();
    }

    // ---------- 再生/停止 ----------
    public void Toggle()
    {
        if (wantPlaying) videoPlayer.Pause();
        else videoPlayer.Play();
        wantPlaying = !wantPlaying;
        UpdateIcon();
        lastActiveTime = Time.unscaledTime;
    }

    void UpdateIcon()
    {
        if (icon) icon.sprite = wantPlaying ? pauseSprite : playSprite;
    }

    // ---------- シーク ----------
    public void SeekBy(float seconds)
    {
        if (!videoPlayer.canSetTime) return;
        videoPlayer.time = Math.Clamp(videoPlayer.time + seconds, 0, videoPlayer.length);
    }

    void UpdateSeekBar()
    {
        if (videoPlayer.length <= 0) return;   // 準備前はlengthが0

        if (seekBar && !dragging)
            seekBar.SetValueWithoutNotify((float)(videoPlayer.time / videoPlayer.length));

        if (timeText)
            timeText.text = Format(videoPlayer.time) + " / " + Format(videoPlayer.length);
    }

    void OnSeekChanged(float value)
    {
        if (videoPlayer.canSetTime && videoPlayer.length > 0)
            videoPlayer.time = value * videoPlayer.length;
    }

    void BeginDrag()
    {
        dragging = true;
        wasPlaying = wantPlaying;
        videoPlayer.Pause();
    }

    void EndDrag()
    {
        dragging = false;
        if (wasPlaying) videoPlayer.Play();
    }

    static string Format(double seconds)
    {
        var t = TimeSpan.FromSeconds(seconds);
        return t.TotalHours >= 1
            ? $"{(int)t.TotalHours}:{t.Minutes:00}:{t.Seconds:00}"
            : $"{t.Minutes}:{t.Seconds:00}";
    }

    // ---------- 速度 ----------
    void NextSpeed()
    {
        speedIndex = (speedIndex + 1) % speeds.Length;
        ApplySpeed();
        UpdateSpeedLabel();
    }

    void ApplySpeed()
    {
        if (videoPlayer.canSetPlaybackSpeed) videoPlayer.playbackSpeed = speeds[speedIndex];
    }

    void UpdateSpeedLabel()
    {
        if (speedLabel) speedLabel.text = speeds[speedIndex] + "x";
    }

    // ---------- 自動非表示 ----------
    void UpdateVisibility()
    {
        if (Input.mousePosition != lastMousePos || Input.GetMouseButton(0) || Input.touchCount > 0)
        {
            lastActiveTime = Time.unscaledTime;
            lastMousePos = Input.mousePosition;
        }

        bool recently = Time.unscaledTime - lastActiveTime < hideDelay;
        bool show = !wantPlaying || recently || dragging;

        group.alpha = Mathf.MoveTowards(group.alpha, show ? 1f : 0f, fadeSpeed * Time.unscaledDeltaTime);
        group.blocksRaycasts = show;
        group.interactable = show;
    }

    // ---------- 補助 ----------
    static void AddTrigger(GameObject go, EventTriggerType type, Action action)
    {
        var trigger = go.GetComponent<EventTrigger>();
        if (trigger == null) trigger = go.AddComponent<EventTrigger>();

        var entry = new EventTrigger.Entry { eventID = type };
        entry.callback.AddListener(_ => action());
        trigger.triggers.Add(entry);
    }
}
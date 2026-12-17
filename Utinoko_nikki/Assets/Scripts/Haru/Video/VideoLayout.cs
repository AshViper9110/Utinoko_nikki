using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

/// <summary>
/// 画面の縦横で枠サイズ切替 + 拡大/縮小 + 0° ⇄ 90° 回転 を1つで管理する。
/// </summary>
[RequireComponent(typeof(RectTransform))]
public class VideoLayout : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private RectTransform videoRect;   // 動画のRaw Image(VideoFrameの子)

    [Header("枠のサイズ(Canvasに対する割合 0〜1)")]
    [SerializeField] private Vector2 landscapeSize = new Vector2(0.95f, 0.9f);
    [SerializeField] private Vector2 portraitSize = new Vector2(0.95f, 0.4f);

    [Header("回転ボタン(任意)")]
    [SerializeField] private Button rotateButton;

    [Header("拡大ボタン(任意)")]
    [SerializeField] private Button zoomButton;
    [SerializeField] private Image zoomIcon;
    [SerializeField] private Sprite zoomInSprite;
    [SerializeField] private Sprite zoomOutSprite;
    [SerializeField] private float zoomScale = 1.5f;

    private RectTransform frame;
    private RectTransform canvasRect;
    private bool rotated;   // false = 0°、true = 90°
    private bool zoomed;
    private int lastW, lastH;

    [SerializeField] private float topMargin = 40f;

    void Awake()
    {
        frame = GetComponent<RectTransform>();
        canvasRect = GetComponentInParent<Canvas>().rootCanvas.GetComponent<RectTransform>();
    }

    void Start()
    {
        if (rotateButton) rotateButton.onClick.AddListener(ToggleRotate);
        if (zoomButton) zoomButton.onClick.AddListener(ToggleZoom);
        videoPlayer.prepareCompleted += _ => Apply();   // 動画の縦横比が確定したら整える
        Apply();
    }

    void Update()
    {
        // 画面サイズが変わったときだけ再計算
        if (Screen.width != lastW || Screen.height != lastH) Apply();
    }

    public void ToggleRotate() { rotated = !rotated; Apply(); }

    public void ToggleZoom()
    {
        zoomed = !zoomed;
        if (zoomIcon) zoomIcon.sprite = zoomed ? zoomOutSprite : zoomInSprite;
        Apply();
    }

    void Apply()
    {
        lastW = Screen.width;
        lastH = Screen.height;

        // 1) 枠のサイズ(縦横・拡大)
        Vector2 canvas = canvasRect.rect.size;
        bool landscape = Screen.width > Screen.height;
        Vector2 ratio = landscape ? landscapeSize : portraitSize;
        Vector2 size = Vector2.Scale(canvas, ratio) * (zoomed ? zoomScale : 1f);
        size = Vector2.Min(size, canvas);   // 画面からはみ出さない

        if (landscape)
        {
            frame.anchorMin = frame.anchorMax = new Vector2(0.5f, 0.5f);
            frame.pivot = new Vector2(0.5f, 0.5f);
            frame.anchoredPosition = Vector2.zero;
        }
        else
        {
            // 縦画面は上端に固定(下は一覧のために空ける)
            frame.anchorMin = frame.anchorMax = new Vector2(0.5f, 1f);
            frame.pivot = new Vector2(0.5f, 1f);
            frame.anchoredPosition = new Vector2(0, -topMargin);
        }
        frame.sizeDelta = size;

        // 2) 動画を枠に収める(回転時は縦横を入れ替えた領域に収める)
        float aspect = (videoPlayer.width > 0 && videoPlayer.height > 0)
            ? (float)videoPlayer.width / videoPlayer.height
            : 16f / 9f;

        Vector2 area = rotated ? new Vector2(size.y, size.x) : size;
        float w = area.x;
        float h = w / aspect;
        if (h > area.y)
        {
            h = area.y;
            w = h * aspect;
        }

        videoRect.anchorMin = videoRect.anchorMax = new Vector2(0.5f, 0.5f);
        videoRect.pivot = new Vector2(0.5f, 0.5f);
        videoRect.anchoredPosition = Vector2.zero;
        videoRect.sizeDelta = new Vector2(w, h);
        videoRect.localEulerAngles = new Vector3(0, 0, rotated ? -90f : 0f);
    }
}
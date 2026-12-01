using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class VideoFrameResizer : MonoBehaviour
{
    [Header("横画面のとき(Canvasに対する割合 0〜1)")]
    [SerializeField] private Vector2 landscapeSize = new Vector2(0.95f, 0.9f);

    [Header("縦画面のとき(Canvasに対する割合 0〜1)")]
    [SerializeField] private Vector2 portraitSize = new Vector2(0.95f, 0.4f);

    private RectTransform frame;
    private RectTransform canvasRect;
    private int lastWidth, lastHeight;

    void Awake()
    {
        frame = GetComponent<RectTransform>();
        canvasRect = GetComponentInParent<Canvas>().rootCanvas.GetComponent<RectTransform>();
    }

    void Start() => Apply();

    void Update()
    {
        // 画面サイズが変わったときだけ再計算
        if (Screen.width != lastWidth || Screen.height != lastHeight)
            Apply();
    }

    void Apply()
    {
        lastWidth = Screen.width;
        lastHeight = Screen.height;

        bool isLandscape = Screen.width > Screen.height;
        Vector2 ratio = isLandscape ? landscapeSize : portraitSize;
        Vector2 canvas = canvasRect.rect.size;

        // 一点アンカー(固定サイズ型)の前提で、sizeDeltaに直接指定する
        frame.anchorMin = frame.anchorMax = new Vector2(0.5f, 0.5f);
        frame.pivot = new Vector2(0.5f, 0.5f);
        frame.sizeDelta = new Vector2(canvas.x * ratio.x, canvas.y * ratio.y);
    }
}
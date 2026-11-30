using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class VideoRotateButton : MonoBehaviour
{
    [SerializeField] private RectTransform container;   // 枠(VideoFrame)
    [SerializeField] private RectTransform videoRect;   // 動画のRaw Image(containerの子)
    [SerializeField] private VideoPlayer videoPlayer;

    private bool rotated;   // false = 0°、true = 90°

    void Start()
    {
        videoPlayer.prepareCompleted += _ => Apply();
        Apply();
    }

    // ボタン用:押すたびに 0° ⇄ 90° を切り替え
    public void Toggle()
    {
        rotated = !rotated;
        Apply();
    }

    public void SetLandscape() { rotated = false; Apply(); }
    public void SetPortrait() { rotated = true; Apply(); }

    void Apply()
    {
        float aspect = (videoPlayer.width > 0 && videoPlayer.height > 0)
            ? (float)videoPlayer.width / videoPlayer.height
            : 16f / 9f;

        Vector2 box = container.rect.size;
        Vector2 area = rotated ? new Vector2(box.y, box.x) : box;   // 90°のときは縦横を入れ替えた領域に収める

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
    void OnRectTransformDimensionsChange()
    {
        if (isActiveAndEnabled && container != null) Apply();
    }
}

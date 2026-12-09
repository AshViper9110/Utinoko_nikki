using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Video;

[RequireComponent(typeof(CanvasGroup))]
public class AutoHideControls : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private float hideDelay = 2f;     // 操作がなくなってから隠すまでの秒数
    [SerializeField] private float fadeSpeed = 6f;

    private CanvasGroup group;
    private float lastActiveTime;
    private Vector3 lastMousePos;

    void Awake()
    {
        group = GetComponent<CanvasGroup>();
        lastActiveTime = Time.unscaledTime;
    }

    void Update()
    {
        // マウスの移動・クリック・タッチがあれば「操作あり」とみなす
        if (Input.mousePosition != lastMousePos || Input.GetMouseButton(0) || Input.touchCount > 0)
        {
            lastActiveTime = Time.unscaledTime;
            lastMousePos = Input.mousePosition;
        }

        bool playing = videoPlayer.isPlaying;
        bool recentlyTouched = Time.unscaledTime - lastActiveTime < hideDelay;
        bool show = !playing || recentlyTouched;   // 停止中は常に表示

        group.alpha = Mathf.MoveTowards(group.alpha, show ? 1f : 0f, fadeSpeed * Time.unscaledDeltaTime);
        group.blocksRaycasts = show;               // 隠れている間は誤タップを防ぐ
        group.interactable = show;
    }

    // 動画の上をタップしたときに呼んで、すぐ表示したい場合用(任意)
    public void ShowNow() => lastActiveTime = Time.unscaledTime;
}
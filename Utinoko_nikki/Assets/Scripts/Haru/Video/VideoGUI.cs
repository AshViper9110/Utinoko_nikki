using UnityEngine;
using UnityEngine.Video;

/// <summary>
/// IMGUI(OnGUI)で描く操作UI。Canvas不要。
/// 画面下部に「操作バー + 動画一覧」を表示する。
/// </summary>
public class VideoGUI : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private VideoPlaylist playlist;
    [SerializeField] private VideoLayout layout;      // 任意(回転・拡大ボタン用)
    [SerializeField] private Font font;               // 日本語が四角になる場合に指定

    [Header("見た目")]
    [SerializeField] private float baseHeight = 800f;        // この高さを基準に拡縮
    [SerializeField] private float listHeightRatio = 0.4f;   // 一覧の高さ(画面比)
    [SerializeField] private float skipSeconds = 10f;
    [SerializeField] private float[] speeds = { 0.5f, 1f, 1.5f, 2f };

    private bool wantPlaying;
    private int speedIndex = 1;
    private Vector2 scroll;

    void Start()
    {
        videoPlayer.started += _ => wantPlaying = true;
        videoPlayer.loopPointReached += _ => wantPlaying = false;
        videoPlayer.prepareCompleted += _ => ApplySpeed();
    }

    void OnGUI()
    {
        // 画面サイズに合わせて拡縮
        float s = Screen.height / baseHeight;
        GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1f));
        float W = Screen.width / s;
        float H = Screen.height / s;

        if (font) GUI.skin.font = font;
        GUI.skin.button.fontSize = 18;
        GUI.skin.label.fontSize = 18;

        const float margin = 20f;
        float listH = H * listHeightRatio;
        float listTop = H - listH;
        float barTop = listTop - 96f;

        DrawControls(new Rect(margin, barTop, W - margin * 2, 90f));
        DrawList(new Rect(margin, listTop, W - margin * 2, listH - margin));
    }

    // ---------- 操作バー ----------
    void DrawControls(Rect r)
    {
        // シークバー
        double length = videoPlayer.length;
        float cur = length > 0 ? (float)(videoPlayer.time / length) : 0f;
        float v = GUI.HorizontalSlider(new Rect(r.x, r.y + 6, r.width, 20), cur, 0f, 1f);
        if (length > 0 && videoPlayer.canSetTime && Mathf.Abs(v - cur) > 0.0005f)
            videoPlayer.time = v * length;

        // ボタン行
        float y = r.y + 34f;
        float x = r.x;
        const float bw = 90f, bh = 44f, gap = 8f;

        if (Btn(ref x, y, bw, bh, "-" + skipSeconds + "s")) SeekBy(-skipSeconds);
        if (Btn(ref x, y, bw, bh, wantPlaying ? "停止" : "再生")) Toggle();
        if (Btn(ref x, y, bw, bh, "+" + skipSeconds + "s")) SeekBy(skipSeconds);
        if (Btn(ref x, y, bw, bh, speeds[speedIndex] + "x")) NextSpeed();

        if (layout)
        {
            if (Btn(ref x, y, bw, bh, "回転")) layout.ToggleRotate();
            if (Btn(ref x, y, bw, bh, "拡大")) layout.ToggleZoom();
        }

        // 時間表示(右端)
        GUI.Label(new Rect(r.xMax - 150, y + 8, 150, 30),
                  Format(videoPlayer.time) + " / " + Format(length));

        bool Btn(ref float px, float py, float w, float h, string label)
        {
            bool clicked = GUI.Button(new Rect(px, py, w, h), label);
            px += w + gap;
            return clicked;
        }
    }

    // ---------- 一覧 ----------
    void DrawList(Rect r)
    {
        GUI.Box(r, GUIContent.none);
        var items = playlist.Items;

        GUILayout.BeginArea(new Rect(r.x + 6, r.y + 6, r.width - 12, r.height - 12));
        scroll = GUILayout.BeginScrollView(scroll);

        Color old = GUI.backgroundColor;
        for (int i = 0; i < items.Count; i++)
        {
            GUI.backgroundColor = (i == playlist.Current) ? new Color(1f, 0.4f, 0.4f) : old;
            if (GUILayout.Button(items[i].name, GUILayout.Height(44)))
                playlist.Play(i);
        }
        GUI.backgroundColor = old;

        GUILayout.EndScrollView();
        GUILayout.EndArea();
    }

    // ---------- 動作 ----------
    void Toggle()
    {
        if (wantPlaying) videoPlayer.Pause();
        else videoPlayer.Play();
        wantPlaying = !wantPlaying;
    }

    void SeekBy(float seconds)
    {
        if (!videoPlayer.canSetTime) return;
        videoPlayer.time = System.Math.Clamp(videoPlayer.time + seconds, 0, videoPlayer.length);
    }

    void NextSpeed()
    {
        speedIndex = (speedIndex + 1) % speeds.Length;
        ApplySpeed();
    }

    void ApplySpeed()
    {
        if (videoPlayer.canSetPlaybackSpeed) videoPlayer.playbackSpeed = speeds[speedIndex];
    }

    static string Format(double seconds)
    {
        var t = System.TimeSpan.FromSeconds(seconds);
        return t.TotalHours >= 1
            ? $"{(int)t.TotalHours}:{t.Minutes:00}:{t.Seconds:00}"
            : $"{t.Minutes}:{t.Seconds:00}";
    }
}
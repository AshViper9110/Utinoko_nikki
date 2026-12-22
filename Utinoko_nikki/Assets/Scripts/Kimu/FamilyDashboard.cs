using System;
using System.Collections.Generic;
using System.Text;
using AquaGarden.Api;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// 保護者用ダッシュボード。リンク済み高齢者のミニゲーム履歴・動画視聴履歴・ペットをAPIから取得して表示する。
/// UIは実行時に生成する（シーンには本コンポーネントと GameApiClient があればよい）。
/// </summary>
public class FamilyDashboard : MonoBehaviour
{
    [FormerlySerializedAs("apiManager")] [SerializeField] private GameApiClient apiClient;

    [Serializable] private class Named { public int id; public string name; }
    [Serializable] private class NamedList { public Named[] items; }
    [Serializable] private class PlayRow { public int game_id; public int score; public string created_at; }
    [Serializable] private class PlayList { public PlayRow[] items; }
    [Serializable] private class WatchRow { public int videos_id; public string created_at; }
    [Serializable] private class WatchList { public WatchRow[] items; }
    [Serializable] private class PetRow { public int animals_id; public string nickname; }
    [Serializable] private class PetList { public PetRow[] items; }

    private Text gamesText, videosText, petsText;
    private Dictionary<int, string> gameNames = new(), videoNames = new(), animalNames = new();
    private int elderId;

    private void Start()
    {
        if (!UserSession.HasUser || UserSession.LinkedElderId <= 0)
        {
            SceneManager.LoadScene(UserSession.LoginScene);
            return;
        }
        elderId = UserSession.LinkedElderId;
        if (apiClient == null) apiClient = FindFirstObjectByType<GameApiClient>();
        if (apiClient == null) apiClient = gameObject.AddComponent<GameApiClient>();

        BuildUi();
        Refresh();
    }

    public void Refresh()
    {
        gamesText.text = videosText.text = petsText.text = "読み込み中...";
        Fetch<NamedList>("games", l => Fill(gameNames, l.items), () =>
        Fetch<NamedList>("videos", l => Fill(videoNames, l.items), () =>
        Fetch<NamedList>("animals", l => Fill(animalNames, l.items), LoadLogs)));
    }

    private static void Fill(Dictionary<int, string> map, Named[] rows)
    {
        map.Clear();
        if (rows != null) foreach (var r in rows) map[r.id] = r.name;
    }

    private void LoadLogs()
    {
        string q = "?elder_user_id=" + elderId;
        Fetch<PlayList>("play-log" + q, l => gamesText.text = Format(l.items, r =>
            $"{Date(r.created_at)}  {Name(gameNames, r.game_id)}  {r.score}点", "まだ遊んでいません"),
            null, () => gamesText.text = "取得できませんでした");
        Fetch<WatchList>("watch-logs" + q, l => videosText.text = Format(l.items, r =>
            $"{Date(r.created_at)}  {Name(videoNames, r.videos_id)}", "まだ見ていません"),
            null, () => videosText.text = "取得できませんでした");
        Fetch<PetList>("user-pets" + q, l => petsText.text = Format(l.items, r =>
            string.IsNullOrEmpty(r.nickname) ? Name(animalNames, r.animals_id) : $"{r.nickname}（{Name(animalNames, r.animals_id)}）",
            "まだペットがいません"), null, () => petsText.text = "取得できませんでした");
    }

    private void Fetch<T>(string endpoint, Action<T> onOk, Action next, Action onFail = null)
    {
        apiClient.Get(endpoint, (ok, body, status) =>
        {
            if (!ok) { Debug.LogWarning("[Family] " + endpoint + " 失敗: " + body); onFail?.Invoke(); return; }
            try { onOk(JsonUtility.FromJson<T>("{\"items\":" + body + "}")); }
            catch (Exception e) { Debug.LogWarning("[Family] parse " + endpoint + ": " + e.Message); onFail?.Invoke(); return; }
            next?.Invoke();
        });
    }

    private static string Name(Dictionary<int, string> map, int id) => map.TryGetValue(id, out var n) ? n : "#" + id;

    private static string Date(string iso)
    {
        if (string.IsNullOrEmpty(iso)) return "";
        DateTime t;
        return DateTime.TryParse(iso, null, System.Globalization.DateTimeStyles.AdjustToUniversal | System.Globalization.DateTimeStyles.AssumeUniversal, out t)
            ? t.ToLocalTime().ToString("MM/dd HH:mm") : iso;
    }

    // 新しい順に最大20件
    private static string Format<T>(T[] rows, Func<T, string> line, string empty)
    {
        if (rows == null || rows.Length == 0) return empty;
        var sb = new StringBuilder();
        for (int i = rows.Length - 1, n = 0; i >= 0 && n < 20; i--, n++)
            sb.AppendLine(line(rows[i]));
        return sb.ToString().TrimEnd();
    }

    // ---------- UI (runtime) ----------
    private void BuildUi()
    {
        if (FindFirstObjectByType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        if (Camera.main == null)
        {
            var cam = new GameObject("Main Camera", typeof(Camera)).GetComponent<Camera>();
            cam.tag = "MainCamera"; cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.96f, 0.95f, 0.9f);
        }

        var canvasGo = new GameObject("FamilyCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.matchWidthOrHeight = 0.5f;

        var bg = Child(canvasGo.transform, "Bg", typeof(Image));
        Stretch(bg); bg.GetComponent<Image>().color = new Color(0.96f, 0.95f, 0.9f);

        var title = MakeText(canvasGo.transform, $"{UserSession.LinkedElderName}さんの様子", 56, FontStyle.Bold);
        Anchor(title.rectTransform, 0, 1, 1, 1, new Vector2(0, -40), new Vector2(0, 0));

        var scroll = Child(canvasGo.transform, "Scroll", typeof(ScrollRect), typeof(Image), typeof(Mask));
        scroll.GetComponent<Image>().color = new Color(1, 1, 1, 0.01f);
        Anchor((RectTransform)scroll, 0, 0, 1, 1, new Vector2(40, 190), new Vector2(-40, -190));
        var content = Child(scroll, "Content", typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
        var crt = (RectTransform)content;
        crt.anchorMin = new Vector2(0, 1); crt.anchorMax = new Vector2(1, 1); crt.pivot = new Vector2(0.5f, 1);
        crt.offsetMin = crt.offsetMax = Vector2.zero;
        var v = content.GetComponent<VerticalLayoutGroup>();
        v.spacing = 24; v.childControlWidth = v.childControlHeight = true; v.childForceExpandHeight = false;
        content.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        var sr = scroll.GetComponent<ScrollRect>();
        sr.content = crt; sr.horizontal = false; sr.viewport = (RectTransform)scroll;

        gamesText = Section(content, "ミニゲーム履歴");
        videosText = Section(content, "動画視聴履歴");
        petsText = Section(content, "ペット・飼育状況");

        Button(canvasGo.transform, "更新", new Vector2(0.27f, 0), Refresh);
        Button(canvasGo.transform, "ログアウト", new Vector2(0.73f, 0), () => { UserSession.Logout(); SceneManager.LoadScene(UserSession.LoginScene); });
    }

    private Text Section(Transform parent, string heading)
    {
        var card = Child(parent, "Card", typeof(Image), typeof(VerticalLayoutGroup));
        card.GetComponent<Image>().color = Color.white;
        var lg = card.GetComponent<VerticalLayoutGroup>();
        lg.padding = new RectOffset(36, 36, 30, 30); lg.spacing = 16;
        lg.childControlWidth = lg.childControlHeight = true; lg.childForceExpandHeight = false;
        var h = MakeText(card, heading, 46, FontStyle.Bold);
        h.color = new Color(0.15f, 0.3f, 0.5f); h.alignment = TextAnchor.MiddleLeft;
        var body = MakeText(card, "", 38, FontStyle.Normal);
        body.alignment = TextAnchor.UpperLeft; body.lineSpacing = 1.3f;
        return body;
    }

    private static Font font;
    private static Text MakeText(Transform parent, string s, int size, FontStyle style)
    {
        if (font == null) font = Font.CreateDynamicFontFromOSFont(new[] { "Yu Gothic UI", "Meiryo", "Noto Sans CJK JP", "Hiragino Sans", "Arial" }, size);
        var t = Child(parent, "Text", typeof(Text)).GetComponent<Text>();
        t.font = font; t.fontSize = size; t.fontStyle = style; t.text = s;
        t.color = new Color(0.15f, 0.15f, 0.15f); t.alignment = TextAnchor.MiddleCenter;
        t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow;
        return t;
    }

    private static void Button(Transform parent, string label, Vector2 anchor, UnityEngine.Events.UnityAction onClick)
    {
        var go = Child(parent, label, typeof(Image), typeof(UnityEngine.UI.Button));
        go.GetComponent<Image>().color = new Color(0.25f, 0.5f, 0.75f);
        var rt = (RectTransform)go;
        rt.anchorMin = rt.anchorMax = new Vector2(anchor.x, 0); rt.pivot = new Vector2(0.5f, 0);
        rt.anchoredPosition = new Vector2(0, 50); rt.sizeDelta = new Vector2(440, 100);
        go.GetComponent<UnityEngine.UI.Button>().onClick.AddListener(onClick);
        var t = MakeText(go, label, 40, FontStyle.Bold); t.color = Color.white; Stretch(t.transform);
    }

    private static Transform Child(Transform parent, string name, params Type[] comps)
    {
        var go = new GameObject(name, comps);
        var rt = go.GetComponent<RectTransform>() ?? go.AddComponent<RectTransform>();
        go.transform.SetParent(parent, false);
        return go.transform;
    }

    private static void Stretch(Transform t) => Anchor((RectTransform)t, 0, 0, 1, 1, Vector2.zero, Vector2.zero);

    private static void Anchor(RectTransform rt, float x0, float y0, float x1, float y1, Vector2 offMin, Vector2 offMax)
    {
        rt.anchorMin = new Vector2(x0, y0); rt.anchorMax = new Vector2(x1, y1);
        rt.offsetMin = offMin; rt.offsetMax = offMax;
        if (y0 == 1 && y1 == 1) { rt.pivot = new Vector2(0.5f, 1); rt.sizeDelta = new Vector2(0, 120); rt.anchoredPosition = new Vector2(0, offMin.y); }
    }
}

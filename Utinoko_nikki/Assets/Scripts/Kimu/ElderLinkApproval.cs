using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using AquaGarden.Api;

/// <summary>
/// Elder side family link UI (built at runtime, shown in every scene while an elder is logged in):
///  - bottom-right "家族と連携" button -> issues a 6-digit code (server side, 30 min) and shows it
///  - a family member enters the code -> a confirmation dialog asks whether to allow it
///  - allow -> the link is complete (the code is consumed on the server)
/// </summary>
public class ElderLinkApproval : MonoBehaviour
{
    [Serializable] class Row { public int id; public int family_user_id; public string family_name; public string relationship; }
    [Serializable] class Rows { public Row[] items; }
    [Serializable] class CodeDto { public string link_code; public int expires_in; }

    static ElderLinkApproval instance;
    static Font font;

    static readonly Color Ink = new Color(0.15f, 0.17f, 0.2f);
    static readonly Color Blue = new Color(0.2f, 0.45f, 0.75f);
    static readonly Color Green = new Color(0.22f, 0.6f, 0.42f);
    static readonly Color Gray = new Color(0.55f, 0.58f, 0.62f);

    GameApiClient api;
    Row pending;
    string code = "";
    float codeExpiresAt;
    int codeOwner;
    bool showCode, busy;
    string error = "";
    float nextPoll, toastUntil;

    GameObject root, linkButton, codePanel, requestPanel, toast;
    Text codeText, timerText, statusText, requestText, toastText;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot() => Ensure();

    /// <summary>Creates the UI once (also called right after an elder registers).</summary>
    public static void Ensure()
    {
        if (instance != null || !UserSession.HasUser || !UserSession.IsElder) return;
        GameObject go = new GameObject("ElderLinkApproval");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<ElderLinkApproval>();
        instance.BuildUi();
    }

    // ------------------------------------------------------------ logic

    void Update()
    {
        bool elder = UserSession.IsElder;
        if (root.activeSelf != elder) root.SetActive(elder);
        if (!elder) return;

        if (FindFirstObjectByType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule)).transform.SetParent(transform);

        // which panel is visible
        requestPanel.SetActive(pending != null);
        codePanel.SetActive(showCode && pending == null);
        linkButton.SetActive(!showCode && pending == null);
        toast.SetActive(Time.unscaledTime < toastUntil);

        if (pending != null)
        {
            string who = string.IsNullOrEmpty(pending.family_name) ? "家族" : pending.family_name + " さん";
            requestText.text = who + "が\nあなたとの連携を希望しています。\n\n許可しますか？";
        }

        if (showCode)
        {
            codeText.text = string.IsNullOrEmpty(code) ? "······" : code.Insert(3, " ");
            float left = codeExpiresAt - Time.unscaledTime;
            if (string.IsNullOrEmpty(code)) timerText.text = busy ? "コードを作成中..." : "";
            else if (left <= 0f) timerText.text = "期限切れです。新しいコードを発行してください";
            else timerText.text = "有効期限 " + ((int)left / 60) + ":" + ((int)left % 60).ToString("00");
            statusText.text = error.Length > 0 ? error : (!string.IsNullOrEmpty(code) && left > 0f) ? "家族からの申請を待っています..." : "";
        }

        if (Time.unscaledTime < nextPoll) return;
        nextPoll = Time.unscaledTime + (showCode || pending != null ? 3f : 10f);
        Poll();
    }

    GameApiClient Api()
    {
        if (api == null) api = FindFirstObjectByType<GameApiClient>();
        if (api == null) api = gameObject.AddComponent<GameApiClient>();//scene without a client (e.g. menu): use the default URL
        return api;
    }

    void Poll()
    {
        if (Api() == null) return;
        Api().Get("family-link?status=pending&elder_user_id=" + UserSession.UserId, (ok, body, s) =>
        {
            if (!ok) return;
            Rows rows = JsonUtility.FromJson<Rows>("{\"items\":" + body + "}");
            pending = (rows != null && rows.items != null && rows.items.Length > 0) ? rows.items[0] : null;
        });
    }

    void OpenCodePanel()
    {
        showCode = true;
        // reuse the still valid code: issuing a new one would invalidate what the family was told
        if (string.IsNullOrEmpty(code) || codeOwner != UserSession.UserId || Time.unscaledTime >= codeExpiresAt) IssueCode();
    }

    void IssueCode()
    {
        if (Api() == null || busy) return;
        busy = true; code = ""; error = "";
        Api().Post("elder-user/" + UserSession.UserId + "/link-code", "{}", (ok, body, s) =>
        {
            busy = false;
            CodeDto dto = ok ? JsonUtility.FromJson<CodeDto>(body) : null;
            if (dto == null || string.IsNullOrEmpty(dto.link_code)) { error = "コードを作成できませんでした。通信を確認してください"; return; }
            code = dto.link_code;
            codeOwner = UserSession.UserId;
            codeExpiresAt = Time.unscaledTime + (dto.expires_in > 0 ? dto.expires_in : 1800);
            UserSession.SetLinkCode(code);
            nextPoll = 0f;
        });
    }

    // closing only hides the panel; the code stays valid until it expires or a link is approved
    void CloseCodePanel()
    {
        showCode = false;
    }

    void Decide(bool approve)
    {
        if (pending == null || Api() == null) return;
        Row row = pending;
        string json = "{\"elder_user_id\":" + UserSession.UserId + "}";
        Api().Post("family-link/" + row.id + "/" + (approve ? "approve" : "reject"), json, (ok, b, s) =>
        {
            if (!ok) return;
            pending = null;
            if (approve)
            {
                // the server consumed the code when approving
                showCode = false; code = "";
                UserSession.SetLinkCode("");
                ShowToast("連携が完了しました");
            }
            else ShowToast("申請をお断りしました");
        });
    }

    void ShowToast(string s)
    {
        toastText.text = s;
        toastUntil = Time.unscaledTime + 3.5f;
    }

    // ------------------------------------------------------------ UI

    void BuildUi()
    {
        root = new GameObject("LinkCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        root.transform.SetParent(transform, false);
        Canvas canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 5000;
        CanvasScaler scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.matchWidthOrHeight = 0.5f;

        // bottom-right button
        linkButton = Btn(root.transform, "LinkButton", "家族と連携", Blue, 36, new Vector2(340, 110), OpenCodePanel);
        RectTransform lb = (RectTransform)linkButton.transform;
        lb.anchorMin = lb.anchorMax = lb.pivot = new Vector2(1, 0);
        lb.anchoredPosition = new Vector2(-36, 36);

        // code panel
        codePanel = Modal("CodePanel", new Vector2(880, 980), out RectTransform card);
        Label(card, "家族と連携", 60, FontStyle.Bold, Ink, -60, 90);
        Label(card, "家族のスマホで、\n下のコードを入力してもらってください", 36, FontStyle.Normal, Gray, -170, 120);
        codeText = Label(card, "······", 150, FontStyle.Bold, Blue, -330, 200);
        timerText = Label(card, "", 36, FontStyle.Normal, Gray, -550, 70);
        statusText = Label(card, "", 36, FontStyle.Normal, Ink, -640, 70);
        GameObject reissue = Btn(card, "Reissue", "新しいコード", Gray, 36, new Vector2(380, 110), IssueCode);
        BottomAnchor(reissue, -210, 60);
        GameObject close = Btn(card, "Close", "閉じる", Blue, 40, new Vector2(380, 110), CloseCodePanel);
        BottomAnchor(close, 210, 60);

        // request dialog
        requestPanel = Modal("RequestPanel", new Vector2(880, 720), out RectTransform rc);
        Label(rc, "連携の申請", 60, FontStyle.Bold, Ink, -60, 90);
        requestText = Label(rc, "", 42, FontStyle.Normal, Ink, -180, 330);
        GameObject no = Btn(rc, "No", "許可しない", Gray, 40, new Vector2(380, 120), () => Decide(false));
        BottomAnchor(no, -210, 60);
        GameObject yes = Btn(rc, "Yes", "許可する", Green, 44, new Vector2(380, 120), () => Decide(true));
        BottomAnchor(yes, 210, 60);

        // toast
        toast = Obj(root.transform, "Toast", typeof(Image));
        toast.GetComponent<Image>().color = new Color(0.12f, 0.12f, 0.14f, 0.92f);
        RectTransform tr = (RectTransform)toast.transform;
        tr.anchorMin = tr.anchorMax = tr.pivot = new Vector2(0.5f, 0);
        tr.anchoredPosition = new Vector2(0, 220); tr.sizeDelta = new Vector2(760, 130);
        toastText = Label(tr, "", 44, FontStyle.Bold, Color.white, 0, 130);
        ((RectTransform)toastText.transform).anchorMin = Vector2.zero;
        ((RectTransform)toastText.transform).anchorMax = Vector2.one;
        ((RectTransform)toastText.transform).offsetMin = ((RectTransform)toastText.transform).offsetMax = Vector2.zero;

        codePanel.SetActive(false); requestPanel.SetActive(false); toast.SetActive(false);
    }

    // dim background + centred white card
    GameObject Modal(string name, Vector2 size, out RectTransform card)
    {
        GameObject dim = Obj(root.transform, name, typeof(Image));
        dim.GetComponent<Image>().color = new Color(0, 0, 0, 0.55f);
        RectTransform d = (RectTransform)dim.transform;
        d.anchorMin = Vector2.zero; d.anchorMax = Vector2.one; d.offsetMin = d.offsetMax = Vector2.zero;
        GameObject c = Obj(d, "Card", typeof(Image));
        c.GetComponent<Image>().color = Color.white;
        card = (RectTransform)c.transform;
        card.anchorMin = card.anchorMax = card.pivot = new Vector2(0.5f, 0.5f);
        card.sizeDelta = size; card.anchoredPosition = Vector2.zero;
        return dim;
    }

    static GameObject Obj(Transform parent, string name, params Type[] comps)
    {
        GameObject go = new GameObject(name, comps);
        if (go.GetComponent<RectTransform>() == null) go.AddComponent<RectTransform>();
        go.transform.SetParent(parent, false);
        return go;
    }

    static Text Label(Transform parent, string s, int size, FontStyle style, Color color, float y, float h)
    {
        if (font == null)
            font = Font.CreateDynamicFontFromOSFont(new[] { "Yu Gothic UI", "Meiryo", "Noto Sans CJK JP", "Hiragino Sans", "Arial" }, size);
        GameObject go = Obj(parent, "Text", typeof(Text));
        Text t = go.GetComponent<Text>();
        t.font = font; t.fontSize = size; t.fontStyle = style; t.color = color; t.text = s;
        t.alignment = TextAnchor.MiddleCenter;
        t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        RectTransform rt = (RectTransform)go.transform;
        rt.anchorMin = new Vector2(0, 1); rt.anchorMax = new Vector2(1, 1); rt.pivot = new Vector2(0.5f, 1);
        rt.offsetMin = new Vector2(40, 0); rt.offsetMax = new Vector2(-40, 0);
        rt.anchoredPosition = new Vector2(0, y); rt.sizeDelta = new Vector2(-80, h);
        return t;
    }

    static GameObject Btn(Transform parent, string name, string label, Color color, int fontSize, Vector2 size, UnityEngine.Events.UnityAction onClick)
    {
        GameObject go = Obj(parent, name, typeof(Image), typeof(Button));
        go.GetComponent<Image>().color = color;
        ((RectTransform)go.transform).sizeDelta = size;
        go.GetComponent<Button>().onClick.AddListener(onClick);
        Text t = Label(go.transform, label, fontSize, FontStyle.Bold, Color.white, 0, size.y);
        RectTransform rt = (RectTransform)t.transform;
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
        return go;
    }

    // bottom edge of a card, x offset from centre
    static void BottomAnchor(GameObject go, float x, float bottom)
    {
        RectTransform rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0);
        rt.anchoredPosition = new Vector2(x, bottom);
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using UnityEngine.Video;

[Serializable]
public class VideoItem
{
    public string name;   // LaravelのJSONの "name" に合わせる
    public string url;
}

[Serializable]
public class VideoListResponse
{
    public List<VideoItem> items;
}

/// <summary>
/// API取得 + 一覧UI生成 + 再生 + 前後移動 + 終了時に次へ
/// (VideoApiLoader / PlaylistBootstrap / VideoPlaylist / PlaylistItemButton を統合)
/// </summary>
public class VideoPlaylist : MonoBehaviour
{
    [Header("Video")]
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private TMP_Text nowPlayingText;
    [SerializeField] private GameObject loadingIcon;

    [Header("API")]
    [SerializeField] private string apiUrl = "http://127.0.0.1/api/videos";
    [SerializeField] private int timeoutSeconds = 30;

    [Header("List UI")]
    [SerializeField] private Transform listContent;   // ScrollViewのContent
    [SerializeField] private GameObject itemPrefab;   // Button + Image + 子にTMP_Text
    [SerializeField] private Color normalColor = new Color(1, 1, 1, 0.05f);
    [SerializeField] private Color selectedColor = new Color(1, 0, 0, 0.35f);

    [Header("Buttons(任意)")]
    [SerializeField] private Button prevButton;
    [SerializeField] private Button nextButton;
    [SerializeField] private bool autoPlayNext = true;

    private readonly List<VideoItem> items = new List<VideoItem>();
    private readonly List<Image> backgrounds = new List<Image>();
    private int current = -1;

    [SerializeField] private float rowHeight = 48f;

    public IReadOnlyList<VideoItem> Items => items;
    public int Current => current;

    void Start()
    {
        SetupLayout();

        videoPlayer.playOnAwake = false;
        videoPlayer.source = VideoSource.Url;
        videoPlayer.prepareCompleted += OnPrepared;
        videoPlayer.loopPointReached += OnEnded;
        videoPlayer.errorReceived += (vp, msg) =>
        {
            Debug.LogError("再生エラー: " + msg);
            if (loadingIcon) loadingIcon.SetActive(false);
        };

        if (prevButton) prevButton.onClick.AddListener(Previous);
        if (nextButton) nextButton.onClick.AddListener(Next);

        Reload();
    }

    // ---------- API取得 ----------
    public void Reload()
    {
        StopAllCoroutines();
        StartCoroutine(Load());
    }

    IEnumerator Load()
    {
        if (loadingIcon) loadingIcon.SetActive(true);

        using (UnityWebRequest req = UnityWebRequest.Get(apiUrl))
        {
            req.timeout = timeoutSeconds;
            req.SetRequestHeader("Accept", "application/json");
            yield return req.SendWebRequest();

            if (loadingIcon) loadingIcon.SetActive(false);

            if (req.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("取得失敗: " + req.error + " (" + apiUrl + ")");
                yield break;
            }

            string json = req.downloadHandler.text;
            Debug.Log("APIの返答: " + json);

            // [ ... ] なら { "items": [ ... ] } に包む(包まれていればそのまま)
            string wrapped = json.TrimStart().StartsWith("[")
                ? "{\"items\":" + json + "}"
                : json;

            VideoListResponse res = null;
            try { res = JsonUtility.FromJson<VideoListResponse>(wrapped); }
            catch (Exception e) { Debug.LogError("JSON解析失敗: " + e.Message); yield break; }

            if (res == null || res.items == null || res.items.Count == 0)
            {
                Debug.LogWarning("データが空です");
                yield break;
            }

            SetItems(res.items);
        }
    }

    // ---------- 一覧 ----------
    public void SetItems(List<VideoItem> newItems)
    {
        items.Clear();
        items.AddRange(newItems);
        current = -1;
        RebuildList();
        if (items.Count > 0) Play(0);
    }

    void RebuildList()
    {
        if (listContent == null || itemPrefab == null) return;

        foreach (Transform child in listContent) Destroy(child.gameObject);
        backgrounds.Clear();

        for (int i = 0; i < items.Count; i++)
        {
            int index = i;
            GameObject row = Instantiate(itemPrefab, listContent);

            var le = row.GetComponent<LayoutElement>();
            if (le == null) le = row.AddComponent<LayoutElement>();
            le.preferredHeight = rowHeight;
            le.flexibleWidth = 1;

            var label = row.GetComponentInChildren<TMP_Text>();
            if (label) label.text = items[i].name;

            var button = row.GetComponent<Button>();
            if (button) button.onClick.AddListener(() => Play(index));

            backgrounds.Add(row.GetComponent<Image>());
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)listContent);

        Highlight();
    }

    void Highlight()
    {
        for (int i = 0; i < backgrounds.Count; i++)
            if (backgrounds[i]) backgrounds[i].color = (i == current) ? selectedColor : normalColor;
    }

    // ---------- 再生 ----------
    public void Play(int index)
    {
        if (index < 0 || index >= items.Count) return;
        current = index;

        videoPlayer.Stop();
        videoPlayer.url = items[index].url;
        if (loadingIcon) loadingIcon.SetActive(true);
        videoPlayer.Prepare();

        if (nowPlayingText) nowPlayingText.text = items[index].name;
        Highlight();
    }

    public void Next() { if (items.Count > 0) Play((current + 1) % items.Count); }
    public void Previous() { if (items.Count > 0) Play((current - 1 + items.Count) % items.Count); }

    void OnPrepared(VideoPlayer vp)
    {
        if (loadingIcon) loadingIcon.SetActive(false);
        vp.Play();
    }

    void OnEnded(VideoPlayer vp)
    {
        if (autoPlayNext && current < items.Count - 1) Next();
    }

    void SetupLayout()
    {
        // Contentを「上・横ストレッチ」にする(幅0扱いで行が潰れるのを防ぐ)
        var rt = (RectTransform)listContent;
        rt.anchorMin = new Vector2(0, 1);
        rt.anchorMax = new Vector2(1, 1);
        rt.pivot = new Vector2(0.5f, 1);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = new Vector2(0, rt.sizeDelta.y);

        var vlg = listContent.GetComponent<VerticalLayoutGroup>();
        if (vlg == null) vlg = listContent.gameObject.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 4;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        var fitter = listContent.GetComponent<ContentSizeFitter>();
        if (fitter == null) fitter = listContent.gameObject.AddComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
    }
}
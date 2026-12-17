using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using TMPro;

public class VideoPlaylist : MonoBehaviour
{
    [Header("Video")]
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private TMP_Text nowPlayingText;
    [SerializeField] private GameObject loadingIcon;

    [Header("List UI")]
    [SerializeField] private Transform listContent;       // ScrollViewのContent
    [SerializeField] private PlaylistItemButton itemPrefab;

    [Header("Data")]
    [SerializeField]
    private List<VideoItem> items = new List<VideoItem>
    {
        new VideoItem { name = "1", url = "https://emedia39.github.io/portfolio/Media/131_Game-Video.mp4" },
        new VideoItem { name = "2", url = "https://emedia39.github.io/portfolio/Media/132_Game-Video.mp4" },
        new VideoItem { name = "3", url = "https://emedia39.github.io/portfolio/Media/151_Minecraft-Video.mp4"},
        new VideoItem { name = "4", url = "https://emedia39.github.io/portfolio/Media/171_TreeKai-Video.mp4"},

    };
    [SerializeField] private bool autoPlayNext = true;

    private readonly List<PlaylistItemButton> buttons = new List<PlaylistItemButton>();
    private int current = -1;

    void Start()
    {
        videoPlayer.source = VideoSource.Url;
        videoPlayer.prepareCompleted += OnPrepared;
        videoPlayer.loopPointReached += OnEnded;
        videoPlayer.errorReceived += (vp, msg) =>
        {
            Debug.LogError("再生エラー: " + msg);
            if (loadingIcon) loadingIcon.SetActive(false);
        };

        RebuildList();
        //if (items.Count > 0) Play(0);
    }

    // ---------- 一覧の生成 ----------
    void RebuildList()
    {
        foreach (var b in buttons) Destroy(b.gameObject);
        buttons.Clear();

        for (int i = 0; i < items.Count; i++)
        {
            int index = i;   // クロージャ用にコピー
            var b = Instantiate(itemPrefab, listContent);
            b.Setup(items[i].name, () => Play(index));
            buttons.Add(b);
        }
        Highlight();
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
        if (autoPlayNext && current < items.Count - 1) Next();   // 最後の動画では止まる
    }

    void Highlight()
    {
        for (int i = 0; i < buttons.Count; i++)
            buttons[i].SetSelected(i == current);
    }

    // ---------- 追加・削除(実行中にURLを足す用) ----------
    public void Add(string title, string url)
    {
        if (string.IsNullOrWhiteSpace(url)) return;
        items.Add(new VideoItem
        {
            name = string.IsNullOrWhiteSpace(title) ? url : title.Trim(),
            url = url.Trim()
        });
        RebuildList();
    }

    public void RemoveAt(int index)
    {
        if (index < 0 || index >= items.Count) return;
        items.RemoveAt(index);
        if (current == index) current = -1;
        else if (current > index) current--;
        RebuildList();
    }

    // VideoPlaylist内に追加
    public void SetItems(List<VideoItem> newItems)
    {
        items = newItems;
        current = -1;
        RebuildList();
        //if (items.Count > 0) Play(0);
    }
}
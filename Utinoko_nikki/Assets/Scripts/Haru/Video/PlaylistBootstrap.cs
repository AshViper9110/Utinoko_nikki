using UnityEngine;

public class PlaylistBootstrap : MonoBehaviour
{
    [SerializeField] private VideoApiLoader loader;
    [SerializeField] private VideoPlaylist playlist;
    [SerializeField] private GameObject loadingIcon;   // ”CˆÓ(“Ç‚İ‚İ’†‚Ì•\¦)

    void Awake()
    {
        // VideoApiLoader.Start() ‚æ‚è‘O‚Éw“Ç‚ğÏ‚Ü‚¹‚é‚½‚ß Awake ‚Å“o˜^‚·‚é
        loader.Loaded += OnLoaded;
        loader.Failed += OnFailed;
    }

    void Start()
    {
        if (loadingIcon) loadingIcon.SetActive(true);
    }

    void OnDestroy()
    {
        if (loader == null) return;
        loader.Loaded -= OnLoaded;
        loader.Failed -= OnFailed;
    }

    void OnLoaded(System.Collections.Generic.List<VideoItem> items)
    {
        if (loadingIcon) loadingIcon.SetActive(false);
        playlist.SetItems(items);   // ˆê——‚ğì‚èAæ“ª‚Ì“®‰æ‚ğÄ¶
    }

    void OnFailed(string message)
    {
        if (loadingIcon) loadingIcon.SetActive(false);
        Debug.LogWarning("ƒŠƒXƒgæ“¾‚É¸”s: " + message);
    }
}
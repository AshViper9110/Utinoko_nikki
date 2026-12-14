using System;
using UnityEngine;

namespace AquaGarden.Api
{
    /// <summary>
    /// アイテム一覧をサーバーから取得して保持する。シーンをまたいで残る。
    /// 使い方:
    /// 1. GameObject にアタッチし、Inspector の Api Client を設定する。
    /// 2. Load On Startup が ON なら起動時に取得する。再取得は Refresh()。
    /// <code>
    /// InventoryCache.Instance.OnItemsUpdated += () => { var items = InventoryCache.Instance.Items; };
    /// InventoryCache.Instance.OnLoadFailed += message => Debug.LogWarning(message);
    /// </code>
    /// 購読前に取得が終わっている場合があるので、IsLoaded も確認する。
    /// </summary>
    public class InventoryCache : MonoBehaviour
    {
        /// <summary>どこからでも参照できる唯一のインスタンス。</summary>
        public static InventoryCache Instance { get; private set; }

        /// <summary>通信に使うクライアント。</summary>
        /// <summary>起動時に自動で取得するか。</summary>
        [SerializeField] private GameApiClient apiClient;
        [SerializeField] private bool loadOnStartup = true;

        /// <summary>取得したアイテム一覧。取得前は空。</summary>
        public ItemData[] Items { get; private set; }
            = Array.Empty<ItemData>();

        /// <summary>一度でも取得に成功したか。</summary>
        public bool IsLoaded { get; private set; }
        /// <summary>取得中か。</summary>
        public bool IsLoading { get; private set; }

        /// <summary>一覧が更新されたときに呼ばれる。</summary>
        public event Action OnItemsUpdated;
        /// <summary>取得や解析に失敗したときに呼ばれる。</summary>
        public event Action<string> OnLoadFailed;

        /// <summary>インスタンスを1つに保ち、シーン切り替えで残す。</summary>
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        /// <summary>設定が ON なら起動時に取得する。</summary>
        private void Start()
        {
            if (loadOnStartup)
            {
                Refresh();
            }
        }

        /// <summary>一覧をサーバーから取り直す。取得中は何もしない。</summary>
        public void Refresh()
        {
            if (IsLoading)
                return;

            if (apiClient == null)
            {
                OnLoadFailed?.Invoke("GameApiClientが設定されていません。");
                return;
            }

            IsLoading = true;

            apiClient.Get("items", (success, body, statusCode) =>
            {
                IsLoading = false;

                if (!success)
                {
                    OnLoadFailed?.Invoke(
                        $"アイテム取得失敗: HTTP {statusCode}");
                    return;
                }

                try
                {
                    Items = ItemJsonParser.Parse(body);
                    IsLoaded = true;

                    OnItemsUpdated?.Invoke();

                    Debug.Log($"アイテムキャッシュ更新: {Items.Length}件");
                }
                catch (Exception e)
                {
                    OnLoadFailed?.Invoke(
                        $"アイテムJSON解析失敗: {e.Message}");
                }
            });
        }

        /// <summary>IDでアイテムを探す。なければ null。</summary>
        public ItemData FindById(int id)
        {
            foreach (ItemData item in Items)
            {
                if (item.id == id)
                    return item;
            }

            return null;
        }
    }
}
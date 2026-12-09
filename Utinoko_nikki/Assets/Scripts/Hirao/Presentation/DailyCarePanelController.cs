
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using AquaGarden.Systems;

namespace AquaGarden.Presentation
{
    public class DailyCarePanelController : MonoBehaviour
    {
        [Header("Panel")]
        [SerializeField] private GameObject taskPanel;

        [Header("Buttons")]
        [SerializeField] private Button videoButton;
        [SerializeField] private Button gameButton;

        [Header("Text")]
        [SerializeField] private TMP_Text statusText;
        [SerializeField] private TMP_Text rewardText;

        private PetRegistry petRegistry;
        private GameObject homeButton;

        /// <summary>ホームボタンでタスクを飛ばした。今回の起動中はタスクを再表示しない。</summary>
        public static bool SkippedThisSession { get; set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            SkippedThisSession = false;
        }

        // タスク画面に「ホーム」ボタンを足す。報酬なしで飼育画面に進む
        private void EnsureHomeButton()
        {
            if (homeButton != null || taskPanel == null)
                return;

            // パネル自体は小さい(100x100)ので、画面全体を持つ Canvas の直下に置く
            Canvas canvas = taskPanel.GetComponentInParent<Canvas>();
            Transform parent = canvas != null ? canvas.rootCanvas.transform : taskPanel.transform;

            Button home = RuntimeUi.Button(
                parent,
                "ホーム",
                new Color(0.55f, 0.5f, 0.45f, 1f),
                70f,
                OnClickHome);

            homeButton = home.gameObject;
            home.transform.SetAsLastSibling();

            RectTransform rt = (RectTransform)home.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.sizeDelta = new Vector2(260f, 90f);
            rt.anchoredPosition = new Vector2(0f, 40f);
        }

        public void OnClickHome()
        {
            SkippedThisSession = true;

            if (taskPanel != null)
                taskPanel.SetActive(false);

            if (homeButton != null)
                homeButton.SetActive(false);
        }

        // ペットがいるときだけタスクを出す（未登録なら先にペット登録）
        private bool HasPet()
        {
            if (petRegistry == null)
                petRegistry = FindFirstObjectByType<PetRegistry>();

            return petRegistry == null || petRegistry.HasPet;
        }

        private void OnDestroy()
        {
            if (petRegistry != null)
                petRegistry.Changed -= RefreshUI;
        }

        private void OnEnable()
        {
            if (DailyCareManager.Instance == null)
                return;

            DailyCareManager.Instance.OnStatusChanged += RefreshUI;

            RefreshUI();
        }

        private void OnDisable()
        {
            if (DailyCareManager.Instance != null)
            {
                DailyCareManager.Instance.OnStatusChanged -= RefreshUI;
            }
        }

        private void Start()
        {
            if (petRegistry == null)
                petRegistry = FindFirstObjectByType<PetRegistry>();

            if (petRegistry != null)
            {
                petRegistry.Changed -= RefreshUI;
                petRegistry.Changed += RefreshUI;
            }

            RefreshUI();
        }

        public void RefreshUI()
        {
            var manager = DailyCareManager.Instance;

            if (manager == null)
                return;

            EnsureHomeButton();

            bool completed = manager.IsCompleted;

            bool showTasks =
                !completed && HasPet() && !PetLifecycleController.PetRegisteredThisSession
                && !SkippedThisSession;

            if (taskPanel != null)
                taskPanel.SetActive(showTasks);

            if (homeButton != null)
                homeButton.SetActive(showTasks);

            if (videoButton != null)
                videoButton.interactable = !completed;

            if (gameButton != null)
                gameButton.interactable = !completed;

            if (statusText != null)
            {
                statusText.text = completed
                    ? "今日のタスク達成済み！"
                    : "Video または Game をクリアしてください";
            }

            if (rewardText != null)
            {
                rewardText.text = completed
                    ? $"獲得アイテム ID: {manager.TodayRewardItemId}"
                    : "";
            }
        }

        public void OnClickVideo()
        {
            DailyCareManager.Instance?.OpenVideoScene();
        }

        public void OnClickGame()
        {
            DailyCareManager.Instance?.OpenGameScene();
        }
    }
}

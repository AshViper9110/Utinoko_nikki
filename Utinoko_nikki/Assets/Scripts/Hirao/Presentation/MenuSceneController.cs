using System.Collections;
using AquaGarden.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AquaGarden.Presentation
{
    /// <summary>
    /// 起動時のメニュー画面。UIはシーンに配置し、ボタンの OnClick から呼ぶ。タスクは任意。
    /// </summary>
    public sealed class MenuSceneController : MonoBehaviour
    {
        public const string SceneName = "MenuScene";

        [SerializeField] private string aquariumSceneName = "AquaGardenScene";
        [SerializeField] private TMP_Text statusText;

        [Header("Loading")]
        [SerializeField] private GameObject loadingPanel;
        [SerializeField] private RectTransform progressBar;
        [SerializeField] private TMP_Text progressText;

        private bool isLoading;

        private void Start()
        {
            DailyCareManager care = DailyCareManager.Instance;
            bool completed = care != null && care.IsCompleted;

            if (statusText != null)
                statusText.text = completed ? "今日のタスクは達成ずみ！" : "今日のタスク";
        }

        public void OpenHome()
        {
            if (!isLoading)
                StartCoroutine(LoadHome());
        }

        // 飼育画面を非同期で読み込み、実際の進み具合をゲージに出す
        private IEnumerator LoadHome()
        {
            isLoading = true;
            loadingPanel.SetActive(true);
            float width = progressBar.sizeDelta.x;
            ShowProgress(0f, width);
            yield return null;

            AsyncOperation load = SceneManager.LoadSceneAsync(aquariumSceneName);
            load.allowSceneActivation = false;

            // allowSceneActivation が false の間、progress は 0.9 が読み込み完了
            while (load.progress < 0.9f)
            {
                ShowProgress(load.progress / 0.9f, width);
                yield return null;
            }

            ShowProgress(1f, width);
            yield return null;
            load.allowSceneActivation = true;
        }

        private void ShowProgress(float value, float width)
        {
            progressBar.sizeDelta = new Vector2(width * value, progressBar.sizeDelta.y);
            progressText.text = Mathf.FloorToInt(value * 100f) + "%";
        }

        public void OpenVideo() => DailyCareManager.Instance?.OpenVideoScene();

        public void OpenMinigameMenu
            () => OpenTask("MinigameMenuScene");

        public void OpenCalcGame() => OpenTask("CalcGameScene");

        public void OpenLargestGame() => OpenTask("LargestGameScene");

        public void OpenGame(string sceneName) => OpenTask(sceneName);

        private static void OpenTask(string sceneName) => SceneManager.LoadScene(sceneName);
    }
}

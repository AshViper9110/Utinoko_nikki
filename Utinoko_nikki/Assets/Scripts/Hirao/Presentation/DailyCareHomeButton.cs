using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace AquaGarden.Presentation
{
    /// <summary>
    /// タスク用シーン（DailyCareCompleteButton があるシーン）に「ホーム」ボタンを足す。
    /// 報酬は受け取らず、メニューへ戻る。
    /// </summary>
    internal static class DailyCareHomeButton
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Register()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
            Install();
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            Install();
        }

        private static void Install()
        {
            if (Object.FindFirstObjectByType<DailyCareCompleteButton>() == null)
                return;

            var go = new GameObject("DailyCareHomeCanvas");
            Canvas canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 500;

            CanvasScaler scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.matchWidthOrHeight = 0.5f;
            go.AddComponent<GraphicRaycaster>();

            Button button = RuntimeUi.Button(
                go.transform, "ホーム", new Color(0.55f, 0.5f, 0.45f, 1f), 80f, GoHome);

            RectTransform rt = (RectTransform)button.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.sizeDelta = new Vector2(200f, 70f);
            rt.anchoredPosition = new Vector2(24f, -24f);
        }

        private static void GoHome()
        {
            // 報酬なしでメニューへ戻る
            SceneManager.LoadScene(MenuSceneController.SceneName);
        }
    }
}

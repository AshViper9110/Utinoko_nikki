using System;
using System.Collections.Generic;
using AquaGarden.Api;
using AquaGarden.Data;
using AquaGarden.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AquaGarden.Presentation
{
    /// <summary>
    /// ペットのライフサイクルを管理する。
    ///   ペット選択 → 名前入力 → 飼育 → 任意のタイミングでメニューから里親に出す → 次のペット選択
    /// 画面はコードで生成するので、シーン側の配置は不要。
    /// </summary>
    public sealed class PetLifecycleController : MonoBehaviour
    {
        private const int MaxNameLength = 8;

        private static readonly Color Dim = new Color(0f, 0f, 0f, 0.78f);
        private static readonly Color Card = new Color(0.97f, 0.94f, 0.88f, 1f);
        private static readonly Color Ink = new Color(0.25f, 0.18f, 0.12f, 1f);
        private static readonly Color Accent = new Color(0.93f, 0.55f, 0.25f, 1f);
        private static readonly Color Quiet = new Color(0.55f, 0.5f, 0.45f, 1f);
        private static readonly Color ErrorColor = new Color(0.8f, 0.15f, 0.15f, 1f);

        private PetRegistry registry;
        private SaveManager saveManager;
        private PetCareSystem careSystem;
        private readonly List<PetDefinition> catalog = new List<PetDefinition>();

        private Canvas canvas;
        private GameObject currentScreen;

        public bool IsModalOpen => currentScreen != null;

        /// <summary>今回の起動中にペットを新規登録したか。true の間は、その起動ではタスクを出さない。</summary>
        public static bool PetRegisteredThisSession { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            PetRegisteredThisSession = false;
        }

        public void Initialize(
            PetRegistry petRegistry,
            SaveManager save,
            PetCareSystem care,
            IEnumerable<PetDefinition> definitions)
        {
            if (registry != null)
                registry.Changed -= OnRegistryChanged;

            registry = petRegistry;
            saveManager = save;
            careSystem = care;

            catalog.Clear();
            if (definitions != null)
            {
                foreach (PetDefinition d in definitions)
                {
                    if (d != null && !string.IsNullOrWhiteSpace(d.TypeId))
                        catalog.Add(d);
                }
            }

            if (registry != null)
                registry.Changed += OnRegistryChanged;

            EnsureCanvas();
            Evaluate();
        }

        private void OnDestroy()
        {
            if (registry != null)
                registry.Changed -= OnRegistryChanged;
        }

        private void OnRegistryChanged()
        {
            if (!IsModalOpen)
                Evaluate();
        }

        /// <summary>現在の状態に応じて、必要な画面を出す。</summary>
        private void Evaluate()
        {
            if (registry == null || IsModalOpen)
                return;

            PetInstanceData pet = registry.CurrentPet;

            if (pet == null)
            {
                // ペット未登録のときは、タスクを出さずに登録へ進む
                ShowSelection();
            }
        }

        // ------------------------------------------------------------ 選択

        private void ShowSelection()
        {
            if (catalog.Count == 0)
            {
                Debug.LogWarning("PetLifecycle: no PetDefinition to choose from.", this);
                return;
            }

            Transform card = OpenScreen("PetSelectScreen");
            RuntimeUi.Text(card, "いっしょに暮らす子をえらんでね", 44f, Ink);

            // スクロール可能な一覧
            RectTransform list = RuntimeUi.Rect(card, "List");
            RuntimeUi.Layout(list.gameObject, flexibleHeight: 1f);
            ScrollRect scroll = list.gameObject.AddComponent<ScrollRect>();
            scroll.horizontal = false;

            RectTransform viewport = RuntimeUi.Rect(list, "Viewport");
            RuntimeUi.Stretch(viewport);
            viewport.gameObject.AddComponent<RectMask2D>();

            RectTransform content = RuntimeUi.Rect(viewport, "Content");
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = new Vector2(1f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            content.offsetMin = Vector2.zero;
            content.offsetMax = Vector2.zero;
            VerticalLayoutGroup v = content.gameObject.AddComponent<VerticalLayoutGroup>();
            v.spacing = 16f;
            v.childControlWidth = true;
            v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;
            content.gameObject.AddComponent<ContentSizeFitter>().verticalFit =
                ContentSizeFitter.FitMode.PreferredSize;

            scroll.viewport = viewport;
            scroll.content = content;

            foreach (PetDefinition def in catalog)
            {
                PetDefinition captured = def;
                CreatePetCard(content, captured, () => ShowNaming(captured));
            }
        }

        private void CreatePetCard(Transform parent, PetDefinition def, Action onClick)
        {
            Image bg = RuntimeUi.Panel(parent, "Card_" + def.TypeId, Color.white);
            RuntimeUi.Layout(bg.gameObject, 150f);
            Button btn = bg.gameObject.AddComponent<Button>();
            btn.targetGraphic = bg;
            btn.onClick.AddListener(() => onClick());

            Image icon = RuntimeUi.Icon(bg.transform, GetIcon(def));
            icon.rectTransform.anchorMin = new Vector2(0f, 0f);
            icon.rectTransform.anchorMax = new Vector2(0f, 1f);
            icon.rectTransform.pivot = new Vector2(0f, 0.5f);
            icon.rectTransform.offsetMin = new Vector2(16f, 12f);
            icon.rectTransform.offsetMax = new Vector2(140f, -12f);

            TextMeshProUGUI label = RuntimeUi.Text(
                bg.transform, def.DisplayName, 40f, Ink, TextAlignmentOptions.MidlineLeft);
            RuntimeUi.Stretch(label.rectTransform);
            label.rectTransform.offsetMin = new Vector2(170f, 8f);
            label.rectTransform.offsetMax = new Vector2(-16f, -8f);
        }

        // ------------------------------------------------------------ 名前

        private void ShowNaming(PetDefinition def)
        {
            Debug.Log("[Pet] Selected type: " + def.TypeId, this);
            CloseScreen();
            Transform card = OpenScreen("PetNamingScreen");

            RuntimeUi.Text(card, "名前をつけてあげよう", 44f, Ink);

            Image icon = RuntimeUi.Icon(card, GetIcon(def));
            RuntimeUi.Layout(icon.gameObject, 220f);

            RuntimeUi.Text(card, def.DisplayName, 34f, Quiet);

            TMP_InputField input = RuntimeUi.InputField(
                card, def.DisplayName, MaxNameLength, 90f);

            TextMeshProUGUI hint = RuntimeUi.Text(
                card, MaxNameLength + "文字までだよ。空のままだと「" + def.DisplayName + "」になるよ", 26f, Quiet);

            TextMeshProUGUI error = RuntimeUi.Text(card, string.Empty, 28f, ErrorColor);

            RuntimeUi.Layout(RuntimeUi.Rect(card, "Spacer").gameObject, flexibleHeight: 1f);

            RuntimeUi.Button(card, "決定", Accent, 100f, () =>
            {
                string name = (input.text ?? string.Empty).Trim();
                if (!TryStartPet(def, name))
                    error.text = "うまく迎えられませんでした。もういちど試してね";
            });

            RuntimeUi.Button(card, "もどる", Quiet, 80f, () =>
            {
                CloseScreen();
                ShowSelection();
            });
        }

        private bool TryStartPet(PetDefinition def, string name)
        {
            if (registry == null)
                return false;

            // CreatePet が Changed を発火するので、先にフラグを立てておく（タスクを出さないため）
            PetRegisteredThisSession = true;
            PetInstanceData pet = registry.CreatePet(def.TypeId, name);
            if (pet == null)
            {
                PetRegisteredThisSession = false;
                return false;
            }

            HabitatManager habitat = FindFirstObjectByType<HabitatManager>();
            if (habitat != null)
                habitat.TrySwitch(def.DefaultHabitat.ToString());

            Debug.Log("[Pet] Started: name=" + pet.petName + " type=" + def.TypeId +
                " id=" + pet.instanceId + " serverAnimalId=" + def.ServerAnimalId, this);

            Save();
            GameBackend.Current.RegisterPet(pet, def.ServerAnimalId, ok =>
            {
                if (ok) Save(); // serverPetId を端末セーブにも残す
            });

            CloseScreen();
            return true;
        }

        // ------------------------------------------------------------ 里親

        /// <summary>メニューから呼ぶ。確認してから、いまのペットを里親に出す。</summary>
        public void RequestAdoption()
        {
            PetInstanceData pet = registry != null ? registry.CurrentPet : null;
            if (pet == null || IsModalOpen ||
                !registry.TryGetDefinition(pet.petTypeId, out PetDefinition def))
                return;

            Transform card = OpenScreen("PetAdoptionConfirmScreen");
            string name = string.IsNullOrWhiteSpace(pet.petName) ? def.DisplayName : pet.petName;

            RuntimeUi.Text(card, name + "を里親に出しますか？", 44f, Ink);

            Image icon = RuntimeUi.Icon(card, GetIcon(def));
            RuntimeUi.Layout(icon.gameObject, 240f);

            RuntimeUi.Text(card, "里親に出すと、もう戻ってきません。", 30f, Quiet);

            RuntimeUi.Layout(RuntimeUi.Rect(card, "Spacer").gameObject, flexibleHeight: 1f);

            RuntimeUi.Button(card, "里親に出す", Accent, 100f, () => ShowAdoption(pet, def));
            RuntimeUi.Button(card, "やめる", Quiet, 80f, CloseScreen);
        }

        private void ShowAdoption(PetInstanceData pet, PetDefinition def)
        {
            Transform card = OpenScreen("PetAdoptionScreen");
            string name = string.IsNullOrWhiteSpace(pet.petName) ? def.DisplayName : pet.petName;

            RuntimeUi.Text(card, "里親が見つかりました！", 46f, Accent);

            Image icon = RuntimeUi.Icon(card, GetIcon(def));
            RuntimeUi.Layout(icon.gameObject, 240f);

            RuntimeUi.Text(card,
                name + "は、やさしい家族のもとで\nしあわせに暮らすことになりました。", 34f, Ink);
            RuntimeUi.Text(card, "いままで大切に育ててくれてありがとう！", 30f, Quiet);

            RuntimeUi.Layout(RuntimeUi.Rect(card, "Spacer").gameObject, flexibleHeight: 1f);

            RuntimeUi.Button(card, "見送る", Accent, 100f, () => ReleasePet(pet));
        }

        private void ReleasePet(PetInstanceData pet)
        {
            AdoptionRecord record = AdoptionRecord.From(pet);
            Debug.Log("[Pet] Adopted out: name=" + pet.petName + " growth=" + pet.growth.ToString("F1") +
                " serverPetId=" + pet.serverPetId, this);

            if (saveManager != null)
                saveManager.AddAdoptionRecord(record);

            registry.RemovePet(pet.instanceId);
            Save();
            GameBackend.Current.ReportAdoption(record);

            CloseScreen();
            ShowSelection();
        }

        // ------------------------------------------------------------ 共通

        private void Save()
        {
            if (saveManager != null)
                saveManager.SaveNow();
        }

        private static Sprite GetIcon(PetDefinition def)
        {
            if (def.Icon != null) return def.Icon;
            if (def.SmileSprite != null) return def.SmileSprite;
            Sprite[] poses = def.SittingPoses;
            return poses != null && poses.Length > 0 ? poses[0] : null;
        }

        private Transform OpenScreen(string name)
        {
            CloseScreen();
            EnsureCanvas();

            Image dim = RuntimeUi.Panel(canvas.transform, name, Dim);
            RuntimeUi.Stretch(dim.rectTransform);
            currentScreen = dim.gameObject;

            Image card = RuntimeUi.Panel(dim.transform, "Card", Card);
            card.rectTransform.anchorMin = new Vector2(0.12f, 0.08f);
            card.rectTransform.anchorMax = new Vector2(0.88f, 0.92f);
            card.rectTransform.offsetMin = Vector2.zero;
            card.rectTransform.offsetMax = Vector2.zero;

            VerticalLayoutGroup v = card.gameObject.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(40, 40, 36, 36);
            v.spacing = 20f;
            v.childAlignment = TextAnchor.UpperCenter;
            v.childControlWidth = true;
            v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;

            SetCareEnabled(false);
            return card.transform;
        }

        private void CloseScreen()
        {
            if (currentScreen != null)
            {
                Destroy(currentScreen);
                currentScreen = null;
            }

            SetCareEnabled(true);
        }

        // 画面表示中は時間経過による空腹・成長を止める
        private void SetCareEnabled(bool enabledState)
        {
            if (careSystem != null)
                careSystem.enabled = enabledState;
        }

        private void EnsureCanvas()
        {
            if (canvas != null)
                return;

            var go = new GameObject("PetLifecycleCanvas");
            go.transform.SetParent(transform, false);

            canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 1000;

            CanvasScaler scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.matchWidthOrHeight = 0.5f;

            go.AddComponent<GraphicRaycaster>();

            if (FindFirstObjectByType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem");
                es.AddComponent<EventSystem>();
                es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
            }
        }
    }
}

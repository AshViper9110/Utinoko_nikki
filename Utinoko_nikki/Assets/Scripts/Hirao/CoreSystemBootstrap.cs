using AquaGarden.Data;
using AquaGarden.Systems;
using UnityEngine;

namespace AquaGarden
{
    public sealed class CoreSystemBootstrap : MonoBehaviour
    {
        [Header("Catalog")]
        [SerializeField] private PetDefinition[] petDefinitions;

        [Header("Systems")]
        [SerializeField] private PetRegistry petRegistry;
        [SerializeField] private SaveManager saveManager;

        [Header("Initial Pet")]
        [SerializeField] private string initialPetTypeId = "cat";
        [SerializeField] private string initialPetName = "ねこ";

        [SerializeField] private bool loadSaveOnStart = true;

        [Header("Lifecycle")]
        [Tooltip("ON: starts with a default pet (old behaviour). OFF: the player picks the first pet.")]
        [SerializeField] private bool autoCreateInitialPet = false;
        [SerializeField] private PetCareSystem petCareSystem;

        [Header("Server (optional)")]
        [Tooltip("ON: sends pet registration / adoption to the Laravel API. GameApiClient base URL must be set.")]
        [SerializeField] private bool useServerBackend = false;

        // Show pet selection only after the loading screen has closed
        private System.Collections.IEnumerator InitializeAfterLoading(
            Presentation.PetLifecycleController lifecycle,
            PetCareSystem care)
        {
            LoadingScreenController loading =
                FindFirstObjectByType<LoadingScreenController>();

            if (loading != null)
            {
                // Without a pet nothing else reports completion
                loading.NotifyInitializationCompleted();

                while (loading != null && loading.isActiveAndEnabled)
                    yield return null;
            }

            lifecycle.Initialize(petRegistry, saveManager, care, petDefinitions);
        }

        private void Start()
        {
            if (petRegistry == null)
            {
                Debug.LogError(
                    "CoreSystemBootstrap: PetRegistry is not assigned.",
                    this);
                return;
            }

            petRegistry.RegisterDefinitions(petDefinitions);

            // 先にセーブデータを読み込む
            if (loadSaveOnStart && TestIdentity.ShouldLoadSave() && saveManager != null)
            {
                saveManager.LoadNow();
            }

            if (DailyCareManager.ReceivePendingRewards(FindFirstObjectByType<InventoryManager>())
                && saveManager != null)
            {
                saveManager.SaveNow();
            }

            // ペットがいなければ初期ペットを生成
            if (autoCreateInitialPet && !petRegistry.HasPet)
            {
                PetInstanceData pet = petRegistry.CreatePet(
                    initialPetTypeId,
                    initialPetName);

                if (pet == null)
                {
                    Debug.LogWarning(
                        "Aqua Garden: initial pet was not created.",
                        this);
                    return;
                }

                if (saveManager != null)
                {
                    saveManager.SaveNow();
                }
            }

            // ペットの種類に対応した飼育場所へ移動
            if (useServerBackend)
            {
                Api.GameApiClient apiClient = FindFirstObjectByType<Api.GameApiClient>();

                int elderUserId = TestIdentity.ResolveElderUserId();

                if (apiClient != null && elderUserId > 0)
                {
                    Api.GameBackend.Current =
                        new Api.HttpGameBackend(apiClient, elderUserId);
                }
                else
                {
                    Debug.LogWarning("CoreSystemBootstrap: GameApiClient or user ID (login required in builds; TestIdentity is editor only) not available; staying offline.", this);
                }
            }

            // Pet selection / naming / adoption flow
            PetCareSystem care = petCareSystem != null
                ? petCareSystem
                : FindFirstObjectByType<PetCareSystem>();

            Presentation.PetLifecycleController lifecycle =
                FindFirstObjectByType<Presentation.PetLifecycleController>();

            if (lifecycle == null)
            {
                lifecycle = new GameObject("PetLifecycle")
                    .AddComponent<Presentation.PetLifecycleController>();
            }

            StartCoroutine(InitializeAfterLoading(lifecycle, care));

            if (Application.isEditor &&
                FindFirstObjectByType<Presentation.DebugCheatPanel>() == null)
            {
                new GameObject("DebugCheatPanel")
                    .AddComponent<Presentation.DebugCheatPanel>()
                    .Initialize(petRegistry, saveManager);
            }

            PetInstanceData currentPet = petRegistry.CurrentPet;

            if (currentPet != null &&
                petRegistry.TryGetDefinition(
                    currentPet.petTypeId,
                    out PetDefinition definition))
            {
                HabitatManager habitatManager =
                    FindFirstObjectByType<HabitatManager>();

                if (habitatManager != null)
                {
                    string habitatId = definition.DefaultHabitat.ToString();

                    if (habitatManager.TrySwitch(habitatId))
                    {
                        Debug.Log(
                            "Aqua Garden: habitat switched to " + habitatId,
                            this);
                    }
                }
            }
        }
    }
}
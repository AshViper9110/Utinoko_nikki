using AquaGarden.Data;
using AquaGarden.Systems;
using UnityEngine;

namespace AquaGarden.Presentation
{
    /// <summary>
    /// デバッグ用パネル（デバッグビルド/エディタのみ）。画面左上の「DBG」で開閉。
    /// 成長値などを任意に変更できる。IMGUIなので日本語は使わない。
    /// </summary>
    public sealed class DebugCheatPanel : MonoBehaviour
    {
        private PetRegistry registry;
        private SaveManager saveManager;
        private bool open;
        private string growthInput = "";

        public void Initialize(PetRegistry petRegistry, SaveManager save)
        {
            registry = petRegistry;
            saveManager = save;
        }

        private void Awake()
        {
            if (!Application.isEditor)
                Destroy(gameObject);
        }

        private void OnGUI()
        {
            float s = Mathf.Max(1f, Screen.height / 720f);
            GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1f));

            if (GUI.Button(new Rect(8, 8, 56, 32), open ? "X" : "DBG"))
                open = !open;

            if (!open)
                return;

            GUILayout.BeginArea(new Rect(8, 46, 300, 420), GUI.skin.box);

            PetInstanceData pet = registry != null ? registry.CurrentPet : null;
            if (pet == null)
            {
                GUILayout.Label("No pet");
                if (GUILayout.Button("Complete daily task") && DailyCareManager.Instance != null)
                    DailyCareManager.Instance.CompleteTest();
                GUILayout.EndArea();
                return;
            }

            registry.TryGetDefinition(pet.petTypeId, out PetDefinition def);
            float goal = def != null ? def.GraduationGrowth : 100f;

            GUILayout.Label($"{pet.petName} ({pet.petTypeId})");
            GUILayout.Label($"growth {pet.growth:F1} / {goal:F0}");
            GUILayout.Label($"hunger {pet.hunger:F0}  affection Lv{pet.affectionLevel} {pet.affection:F0}");
            GUILayout.Label($"serverPetId {pet.serverPetId}  elderId {TestIdentity.ResolveElderUserId()}");

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("-10")) AddGrowth(pet, -10f);
            if (GUILayout.Button("+10")) AddGrowth(pet, 10f);
            if (GUILayout.Button("+50")) AddGrowth(pet, 50f);
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            growthInput = GUILayout.TextField(growthInput, GUILayout.Width(120));
            if (GUILayout.Button("Set growth") && float.TryParse(growthInput, out float v))
                SetGrowth(pet, v);
            GUILayout.EndHorizontal();

            if (GUILayout.Button("Growth = goal (adoption)")) SetGrowth(pet, goal);
            if (GUILayout.Button("Growth = 0")) SetGrowth(pet, 0f);

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Hunger 0")) SetStat(pet, 0f, pet.affection);
            if (GUILayout.Button("Hunger 100")) SetStat(pet, 100f, pet.affection);
            if (GUILayout.Button("Affection +50")) { pet.AddAffection(50f); registry.NotifyChanged(); }
            GUILayout.EndHorizontal();

            if (GUILayout.Button("Complete daily task") && DailyCareManager.Instance != null)
                DailyCareManager.Instance.CompleteTest();

            if (GUILayout.Button("Save now") && saveManager != null)
                saveManager.SaveNow();

            GUILayout.EndArea();
        }

        private void AddGrowth(PetInstanceData pet, float delta)
        {
            SetGrowth(pet, pet.growth + delta);
        }

        private void SetGrowth(PetInstanceData pet, float value)
        {
            pet.growth = Mathf.Max(0f, value);
            registry.NotifyChanged();
        }

        private void SetStat(PetInstanceData pet, float hunger, float affection)
        {
            pet.hunger = Mathf.Clamp(hunger, 0f, 100f);
            pet.affection = Mathf.Clamp(affection, 0f, 100f);
            registry.NotifyChanged();
        }
    }
}

using System;
using System.IO;
using AquaGarden.Data;
using UnityEngine;

namespace AquaGarden.Systems
{
    public sealed class SaveManager : MonoBehaviour
    {
        [SerializeField] private PetRegistry petRegistry;
        [SerializeField] private HabitatManager habitatManager;
        [SerializeField] private InventoryManager inventoryManager;
        [SerializeField] private TimeManager timeManager;
        [SerializeField] private GameSettingsData settings = new GameSettingsData();

        // one save per registered elder, so a newly registered elder starts with pet selection (editor/test without login keeps the old file)
        private string SavePath => Path.Combine(Application.persistentDataPath,
            UserSession.IsElder && UserSession.UserId > 0 ? "aquagarden_save_" + UserSession.UserId + ".json" : "aquagarden_save.json");
        public GameSettingsData Settings => settings;
        public string LastError { get; private set; }

        private readonly System.Collections.Generic.List<AdoptionRecord> adoptionHistory =
            new System.Collections.Generic.List<AdoptionRecord>();

        public System.Collections.Generic.IReadOnlyList<AdoptionRecord> AdoptionHistory => adoptionHistory;

        public void AddAdoptionRecord(AdoptionRecord record)
        {
            if (record != null) adoptionHistory.Add(record);
        }
        public event Action DataLoaded;

        public bool SaveNow()
        {
            if (!TestIdentity.IsSavingAllowed())
            {
                Debug.Log("Aqua Garden: save skipped (TestIdentity.allowSaving is OFF).", this);
                return true;
            }

            try
            {
                SaveData data = new SaveData
                {
                    currentHabitatId = habitatManager != null
                        ? habitatManager.CurrentHabitatId : "Room",
                    pets = petRegistry != null
                        ? new System.Collections.Generic.List<PetInstanceData>(petRegistry.Pets)
                        : new System.Collections.Generic.List<PetInstanceData>(),
                    inventory = inventoryManager != null
                        ? inventoryManager.Data : new InventoryData(),
                    settings = settings,
                    totalGameSeconds = timeManager != null ? timeManager.TotalGameSeconds : 0d,
                    adoptionHistory = new System.Collections.Generic.List<AdoptionRecord>(adoptionHistory)
                };
                data.Normalize();

                string json = JsonUtility.ToJson(data, true);
                string tempPath = SavePath + ".tmp";
                string backupPath = SavePath + ".bak";
                Directory.CreateDirectory(Path.GetDirectoryName(SavePath));
                File.WriteAllText(tempPath, json);

                // Keep the previous valid save as a backup before replacing it.
                if (File.Exists(SavePath))
                {
                    if (File.Exists(backupPath)) File.Delete(backupPath);
                    File.Copy(SavePath, backupPath);
                    File.Delete(SavePath);
                }
                File.Move(tempPath, SavePath);
                LastError = null;
                Debug.Log("Aqua Garden saved: " + SavePath, this);
                return true;
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                Debug.LogError("Save failed: " + ex, this);
                return false;
            }
        }

        public bool LoadNow()
        {
            string sourcePath = File.Exists(SavePath) ? SavePath : SavePath + ".bak";
            if (!File.Exists(sourcePath))
            {
                LastError = "No save file exists.";
                return false;
            }

            try
            {
                SaveData data = JsonUtility.FromJson<SaveData>(File.ReadAllText(sourcePath));
                if (data == null) throw new InvalidDataException("Save JSON was empty or invalid.");
                if (data.schemaVersion > SaveData.CurrentSchemaVersion)
                    throw new InvalidDataException("Save file was created by a newer version.");

                data.Normalize();
                if (petRegistry != null) petRegistry.ReplaceAll(data.pets);
                if (inventoryManager != null) inventoryManager.Restore(data.inventory);
                if (habitatManager != null) habitatManager.RestoreCurrent(data.currentHabitatId);
                if (timeManager != null) timeManager.Restore(data.totalGameSeconds);
                settings = data.settings;
                adoptionHistory.Clear();
                adoptionHistory.AddRange(data.adoptionHistory);

                LastError = null;

                Debug.Log("Aqua Garden loaded from: " + sourcePath, this);

                // データの復元完了を通知
                DataLoaded?.Invoke();

                return true;
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                Debug.LogError("Load failed: " + ex, this);
                DataLoaded?.Invoke();
                return false;
            }
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) SaveNow();
        }

        private void OnApplicationQuit()
        {
            SaveNow();
        }
    }
}

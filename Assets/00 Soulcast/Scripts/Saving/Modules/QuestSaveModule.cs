using UnityEngine;
using PixelCrushers;

namespace Soulcast.SaveSystem
{
    /// <summary>
    /// Bridges Pixel Crushers' SaveSystem (Quest Machine, Dialogue System, etc.)
    /// with our modular Easy Save 3 based SaveManager.
    /// Captures all registered Pixel Crushers Saver data and stores it as a single serialized string.
    /// </summary>
    public class QuestSaveModule : MonoBehaviour, ISaveModule
    {
        public static QuestSaveModule Instance { get; private set; }

        public string SaveKey => GameStrings.SaveKeys.PixelCrushersSaveData;

        private QuestSaveData questData = new QuestSaveData();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }

            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        /// <summary>
        /// Records all Pixel Crushers Saver data and writes it to the save file via ES3.
        /// This captures Quest Machine quests, Dialogue System state, and any other Pixel Crushers Savers.
        /// </summary>
        public void SaveToFile(string fileName)
        {
            SavedGameData savedGameData = PixelCrushers.SaveSystem.RecordSavedGameData();

            if (savedGameData == null)
            {
                Debug.LogWarning("[QuestSaveModule] RecordSavedGameData returned null. Nothing to save.");
                return;
            }

            questData.pixelCrushersSaveData = PixelCrushers.SaveSystem.Serialize(savedGameData);
            ES3.Save(SaveKey, questData, fileName);

            Debug.Log("[QuestSaveModule] Pixel Crushers data saved (Quest Machine, Dialogue System, etc.).");
        }

        /// <summary>
        /// Loads Pixel Crushers save data from file and applies it to all registered Savers.
        /// </summary>
        public void LoadFromFile(string fileName)
        {
            if (!ES3.KeyExists(SaveKey, fileName))
            {
                Debug.Log("[QuestSaveModule] No Pixel Crushers save data found.");
                return;
            }

            questData = ES3.Load<QuestSaveData>(SaveKey, fileName);

            if (questData == null || string.IsNullOrEmpty(questData.pixelCrushersSaveData))
            {
                Debug.LogWarning("[QuestSaveModule] Loaded data is null or empty.");
                questData = new QuestSaveData();
                return;
            }

            SavedGameData savedGameData = PixelCrushers.SaveSystem.Deserialize<SavedGameData>(
                questData.pixelCrushersSaveData
            );

            if (savedGameData != null)
            {
                PixelCrushers.SaveSystem.ApplySavedGameData(savedGameData);
                Debug.Log("[QuestSaveModule] Pixel Crushers data loaded and applied.");
            }
            else
            {
                Debug.LogWarning("[QuestSaveModule] Failed to deserialize Pixel Crushers save data.");
            }
        }

        /// <summary>
        /// Resets Pixel Crushers save data for a new game.
        /// </summary>
        public void ResetToDefault()
        {
            questData = new QuestSaveData();

            PixelCrushers.SaveSystem.ApplySavedGameData(new SavedGameData());
            Debug.Log("[QuestSaveModule] Pixel Crushers data reset to default.");
        }
    }
}

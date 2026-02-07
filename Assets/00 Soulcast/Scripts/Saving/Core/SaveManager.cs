using UnityEngine;
using System;
using Soulcast.Tutorial;

namespace Soulcast.SaveSystem
{
    public class SaveManager : MonoBehaviour
    {
        private const string SaveFileName = "GameSave.es3";
        private const string SaveDataKey = "SaveData";
        private const int CurrentSaveVersion = 1;

        private static SaveManager instance;
        public static SaveManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindFirstObjectByType<SaveManager>();
                    if (instance == null)
                    {
                        GameObject managerObject = new GameObject("SaveManager");
                        instance = managerObject.AddComponent<SaveManager>();
                    }
                }
                return instance;
            }
        }

        private SaveData currentSaveData;
        private bool isNewGame = false;

        public static event Action OnBeforeSave;
        public static event Action OnAfterSave;
        public static event Action OnBeforeLoad;
        public static event Action OnAfterLoad;
        public static event Action OnNewGameStarted;

        public bool IsNewGame => isNewGame;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);

            InitializeSaveData();
        }

        private void InitializeSaveData()
        {
            if (SaveExists())
            {
                LoadGame();
            }
            else
            {
                currentSaveData = new SaveData();
                Debug.Log("No existing save found. Initialized new save data.");
            }
        }

        public void SaveGame()
        {
            Debug.Log($"[SaveManager] SaveGame called - Invoking OnBeforeSave");
            OnBeforeSave?.Invoke();

            currentSaveData.UpdateTimestamp();

            Debug.Log($"[SaveManager] Saving to file - Team IDs: {(currentSaveData.playerTeamData?.activeTeamMonsterIds != null ? string.Join(", ", currentSaveData.playerTeamData.activeTeamMonsterIds) : "null")}");
            ES3.Save(SaveDataKey, currentSaveData, SaveFileName);

            Debug.Log($"Game saved successfully at {currentSaveData.lastSaveTime}");

            OnAfterSave?.Invoke();
        }

        public void LoadGame()
        {
            if (!SaveExists())
            {
                Debug.LogWarning("No save file found to load.");
                return;
            }

            OnBeforeLoad?.Invoke();

            currentSaveData = ES3.Load<SaveData>(SaveDataKey, SaveFileName);

            if (currentSaveData.saveVersion != CurrentSaveVersion)
            {
                Debug.LogWarning($"Save version mismatch. Current: {CurrentSaveVersion}, Loaded: {currentSaveData.saveVersion}");
                MigrateSaveData();
            }

            Debug.Log($"Game loaded successfully. Last save: {currentSaveData.lastSaveTime}");

            OnAfterLoad?.Invoke();
        }

        public bool SaveExists()
        {
            return ES3.KeyExists(SaveDataKey, SaveFileName);
        }

        public void DeleteSave()
        {
            if (ES3.FileExists(SaveFileName))
            {
                ES3.DeleteFile(SaveFileName);
                currentSaveData = new SaveData();
                Debug.Log("Save file deleted successfully.");
            }
            else
            {
                Debug.LogWarning("No save file to delete.");
            }
        }

        public void StartNewGame()
        {
            DeleteSave();
            currentSaveData = new SaveData();
            isNewGame = true;
            SaveGame();
            
            Debug.Log("[SaveManager] New game started - flag set for starter inventory");
            OnNewGameStarted?.Invoke();
        }

        public void ClearNewGameFlag()
        {
            isNewGame = false;
            Debug.Log("[SaveManager] New game flag cleared");
        }

        public SaveData GetCurrentSaveData()
        {
            if (currentSaveData == null)
            {
                currentSaveData = new SaveData();
                Debug.LogWarning("SaveData was null, created new instance.");
            }
            
            return currentSaveData;
        }
        
        public TutorialProgressData GetTutorialProgress()
        {
            if (currentSaveData == null || currentSaveData.tutorialProgress == null)
            {
                return new TutorialProgressData();
            }
            
            return currentSaveData.tutorialProgress;
        }
        
        public void SaveTutorialProgress(TutorialProgressData progressData)
        {
            if (currentSaveData != null)
            {
                currentSaveData.tutorialProgress = progressData;
                SaveGame();
            }
        }

        private void MigrateSaveData()
        {
            Debug.Log($"Migrating save data from version {currentSaveData.saveVersion} to {CurrentSaveVersion}");
            currentSaveData.saveVersion = CurrentSaveVersion;
        }

        private void OnApplicationQuit()
        {
            if (currentSaveData != null && SaveExists())
            {
                SaveGame();
            }
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus && currentSaveData != null && SaveExists())
            {
                SaveGame();
            }
        }
    }
}

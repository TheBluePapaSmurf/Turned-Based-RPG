using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using Soulcast.Tutorial;

namespace Soulcast.SaveSystem
{
    public class SaveManager : MonoBehaviour
    {
        private const string SaveFileName = "GameSave.es3";
        private const string SaveDataKey = "SaveData";
        private const int CurrentSaveVersion = 2; // Bumped for Resources folder migration

        [Header("Scene Settings")]
        [SerializeField] 
        [Tooltip("Scenes waar NIET in opgeslagen mag worden (bijvoorbeeld Main Menu, Test Scenes)")]
        private List<string> excludedSceneNames = new List<string>
        {
            "Main Menu",
            "CombatTestScene"
        };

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

            SaveCurrentScene();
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
            
            Debug.Log("[SaveManager] New game started - firing OnNewGameStarted event");
            OnNewGameStarted?.Invoke();
            
            SaveGame();
            Debug.Log("[SaveManager] New game flag set for starter inventory");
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

        private void SaveCurrentScene()
        {
            Scene activeScene = SceneManager.GetActiveScene();
            string sceneName = activeScene.name;
            
            if (IsSceneExcluded(sceneName))
            {
                Debug.Log($"[SaveManager] Scene '{sceneName}' is excluded from saving. Keeping previous scene: {currentSaveData.currentSceneName ?? "None"}");
                return;
            }
            
            currentSaveData.currentSceneName = sceneName;
            Debug.Log($"[SaveManager] Saved current scene: {sceneName}");
        }

        private bool IsSceneExcluded(string sceneName)
        {
            return excludedSceneNames != null && excludedSceneNames.Contains(sceneName);
        }

        public void LoadSavedScene()
        {
            if (currentSaveData == null || string.IsNullOrEmpty(currentSaveData.currentSceneName))
            {
                Debug.LogWarning("[SaveManager] No saved scene to load");
                return;
            }
            
            string sceneToLoad = currentSaveData.currentSceneName;
            
            if (IsSceneExcluded(sceneToLoad))
            {
                Debug.LogWarning($"[SaveManager] Cannot load excluded scene: {sceneToLoad}");
                return;
            }
            
            Debug.Log($"[SaveManager] Loading saved scene: {sceneToLoad}");
            SceneManager.LoadScene(sceneToLoad);
        }

        public string GetCurrentSavedScene()
        {
            return currentSaveData?.currentSceneName;
        }

        private void MigrateSaveData()
        {
            Debug.Log($"[SaveManager] Migrating save data from version {currentSaveData.saveVersion} to {CurrentSaveVersion}");
            
            // Migrate PlayerMonsterData paths for Resources folder
            if (currentSaveData.playerMonsterData != null)
            {
                MigratePlayerMonsterPaths(currentSaveData.playerMonsterData);
            }
            
            currentSaveData.saveVersion = CurrentSaveVersion;
            SaveGame(); // Save migrated data
        }

        private void MigratePlayerMonsterPaths(SaveSystem.SerializablePlayerMonsterData playerData)
        {
            bool pathsUpdated = false;

            // Migrate modelPrefabPath
            if (!string.IsNullOrEmpty(playerData.modelPrefabPath))
            {
                // Old format: "PlayerCombat"
                // New format: "Prefabs/Combat/PlayerCombat"
                if (playerData.modelPrefabPath == "PlayerCombat")
                {
                    playerData.modelPrefabPath = "Prefabs/Combat/PlayerCombat";
                    Debug.Log($"[SaveManager] Migrated modelPrefabPath: PlayerCombat -> Prefabs/Combat/PlayerCombat");
                    pathsUpdated = true;
                }
            }

            // Migrate animatorControllerPath
            if (!string.IsNullOrEmpty(playerData.animatorControllerPath))
            {
                // Old formats: "MagicWandStance", "SwordAndShieldStance", etc.
                // New format: "Animator/Player/CombatStyles/MagicWandStance"
                if (!playerData.animatorControllerPath.Contains("/"))
                {
                    string oldPath = playerData.animatorControllerPath;
                    playerData.animatorControllerPath = $"Animator/Player/CombatStyles/{oldPath}";
                    Debug.Log($"[SaveManager] Migrated animatorControllerPath: {oldPath} -> {playerData.animatorControllerPath}");
                    pathsUpdated = true;
                }
            }

            if (pathsUpdated)
            {
                Debug.Log($"[SaveManager] PlayerMonsterData paths successfully migrated to Resources folder structure");
            }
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

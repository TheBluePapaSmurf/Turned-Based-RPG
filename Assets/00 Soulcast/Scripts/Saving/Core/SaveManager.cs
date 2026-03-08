using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Collections.Generic;
using System.Linq;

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
            "CombatTestScene",
            "Init"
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
                // Geen save op disk — houd data puur in geheugen totdat de speler op New Game drukt
                currentSaveData = new SaveData();
                Debug.Log("[SaveManager] No existing save found. Initialized empty save data in memory.");
            }
        }

        public void SaveGame()
        {
            OnBeforeSave?.Invoke();

            SaveCurrentScene();
            currentSaveData.UpdateTimestamp();

            ES3.Save(SaveDataKey, currentSaveData, SaveFileName);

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

            // Schrijf de initiële save direct naar disk zodat SaveExists() voor andere
            // systemen meteen true teruggeeft (bijv. Continue-knop, OnApplicationQuit)
            currentSaveData.UpdateTimestamp();
            ES3.Save(SaveDataKey, currentSaveData, SaveFileName);
            Debug.Log("[SaveManager] New game started — save file created on disk.");

            OnNewGameStarted?.Invoke();
        }

        // SaveAfterNewGameSetup coroutine removed: it triggered SaveGame() one frame after
        // StartNewGame(), which could overwrite character data written by CharacterCustomizationUI
        // before the OpenWorld scene had fully loaded. Character creation saves explicitly via
        // CharacterSaveHandler.SaveCharacter() and SaveManager.SaveGame() instead.

        public void ClearNewGameFlag()
        {
            isNewGame = false;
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
            
            // Cleanup for Editor to prevent "not cleaned up" warnings
            #if UNITY_EDITOR
            CleanupInstance();
            #endif
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus && currentSaveData != null && SaveExists())
            {
                SaveGame();
            }
        }

        private void OnDestroy()
        {
            CleanupInstance();
        }

        private void CleanupInstance()
        {
            if (instance == this)
            {
                instance = null;
            }
        }
    }
}

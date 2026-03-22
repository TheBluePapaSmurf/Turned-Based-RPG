using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Soulcast.SaveSystem 
{
    /// <summary>
    /// Central orchestrator for the modular save system.
    /// Discovers and manages all ISaveModule components, coordinating save/load across all modules.
    /// </summary>
    [DefaultExecutionOrder(100)]
    public class SaveManager : MonoBehaviour
    {
        private const string SaveFileName = "GameSave.es3";
        private const string MetaKey = "SaveMeta";
        private const string LegacySaveDataKey = "SaveData";
        private const int CurrentSaveVersion = 3;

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

        private List<ISaveModule> registeredModules = new List<ISaveModule>();
        private SaveMetaData metaData = new SaveMetaData();
        private bool isNewGame;

        public static event Action OnBeforeSave;
        public static event Action OnAfterSave;
        public static event Action OnBeforeLoad;
        public static event Action OnAfterLoad;
        public static event Action OnNewGameStarted;

        public bool IsNewGame => isNewGame;

        /// <summary>
        /// Returns the number of registered save modules.
        /// </summary>
        public int ModuleCount => registeredModules.Count;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);

            DiscoverModules();
            InitializeSaveData();
        }

        /// <summary>
        /// Discovers all ISaveModule components on this GameObject and registers them.
        /// </summary>
        private void DiscoverModules()
        {
            registeredModules.Clear();
            var modules = GetComponents<ISaveModule>();

            foreach (var module in modules)
            {
                registeredModules.Add(module);
                Debug.Log($"[SaveManager] Registered save module: {module.SaveKey}");
            }

            Debug.Log($"[SaveManager] Discovered {registeredModules.Count} save module(s).");
        }

        /// <summary>
        /// Registers an external save module at runtime.
        /// </summary>
        public void RegisterModule(ISaveModule module)
        {
            if (module == null || registeredModules.Contains(module)) return;

            registeredModules.Add(module);
            Debug.Log($"[SaveManager] Registered external save module: {module.SaveKey}");
        }

        /// <summary>
        /// Unregisters a save module.
        /// </summary>
        public void UnregisterModule(ISaveModule module)
        {
            if (module == null) return;
            registeredModules.Remove(module);
        }

        /// <summary>
        /// Loads existing save or initialises empty state.
        /// </summary>
        private void InitializeSaveData()
        {
            if (HasLegacySave())
            {
                MigrateLegacySave();
            }
            else if (SaveExists())
            {
                LoadGame();
            }
            else
            {
                metaData = new SaveMetaData();
                Debug.Log("[SaveManager] No existing save found. Initialized empty save data in memory.");
            }
        }

        /// <summary>
        /// Saves game state by iterating all registered modules.
        /// </summary>
        public void SaveGame()
        {
            OnBeforeSave?.Invoke();

            SaveCurrentScene();
            metaData.UpdateTimestamp();
            metaData.saveVersion = CurrentSaveVersion;
            ES3.Save(MetaKey, metaData, SaveFileName);

            foreach (var module in registeredModules)
            {
                try
                {
                    module.SaveToFile(SaveFileName);
                }
                catch (Exception exception)
                {
                    Debug.LogError($"[SaveManager] Failed to save module '{module.SaveKey}': {exception.Message}");
                }
            }

            Debug.Log($"[SaveManager] Game saved. {registeredModules.Count} module(s) processed.");
            OnAfterSave?.Invoke();
        }

        /// <summary>
        /// Loads game state by iterating all registered modules.
        /// </summary>
        public void LoadGame()
        {
            if (!SaveExists())
            {
                Debug.LogWarning("[SaveManager] No save file found to load.");
                return;
            }

            OnBeforeLoad?.Invoke();

            if (ES3.KeyExists(MetaKey, SaveFileName))
            {
                metaData = ES3.Load<SaveMetaData>(MetaKey, SaveFileName);
            }

            foreach (var module in registeredModules)
            {
                try
                {
                    module.LoadFromFile(SaveFileName);
                }
                catch (Exception exception)
                {
                    Debug.LogError($"[SaveManager] Failed to load module '{module.SaveKey}': {exception.Message}");
                }
            }

            Debug.Log($"[SaveManager] Game loaded. {registeredModules.Count} module(s) processed.");
            OnAfterLoad?.Invoke();
        }

        /// <summary>
        /// Checks if any save data exists on disk.
        /// </summary>
        public bool SaveExists()
        {
            return ES3.KeyExists(MetaKey, SaveFileName)
                || ES3.KeyExists(LegacySaveDataKey, SaveFileName);
        }

        /// <summary>
        /// Deletes the save file and resets all module state.
        /// </summary>
        public void DeleteSave()
        {
            if (ES3.FileExists(SaveFileName))
            {
                ES3.DeleteFile(SaveFileName);
                metaData = new SaveMetaData();
                Debug.Log("[SaveManager] Save file deleted successfully.");
            }
            else
            {
                Debug.LogWarning("[SaveManager] No save file to delete.");
            }
        }

        /// <summary>
        /// Starts a new game: deletes existing save, resets all modules, writes initial save to disk.
        /// </summary>
        public void StartNewGame()
        {
            DeleteSave();
            metaData = new SaveMetaData();
            isNewGame = true;

            foreach (var module in registeredModules)
            {
                try
                {
                    module.ResetToDefault();
                }
                catch (Exception exception)
                {
                    Debug.LogError($"[SaveManager] Failed to reset module '{module.SaveKey}': {exception.Message}");
                }
            }

            metaData.UpdateTimestamp();
            metaData.saveVersion = CurrentSaveVersion;
            ES3.Save(MetaKey, metaData, SaveFileName);
            Debug.Log("[SaveManager] New game started — save file created on disk.");

            OnNewGameStarted?.Invoke();
        }

        /// <summary>
        /// Clears the new game flag after character creation is complete.
        /// </summary>
        public void ClearNewGameFlag()
        {
            isNewGame = false;
        }

        /// <summary>
        /// Provides backward-compatible access to save data.
        /// This is a bridge method during migration; new code should use the specific save modules directly.
        /// </summary>
        public SaveData GetCurrentSaveData()
        {
            var saveData = new SaveData();

            var playerCharacterModule = PlayerCharacterSaveModule.Instance;
            if (playerCharacterModule != null)
            {
                saveData.playerCharacter = playerCharacterModule.CharacterData;
                saveData.playerMonsterData = playerCharacterModule.PlayerMonsterData;
            }

            return saveData;
        }

        /// <summary>
        /// Saves the current scene name to meta data, excluding configured scenes.
        /// </summary>
        private void SaveCurrentScene()
        {
            Scene activeScene = SceneManager.GetActiveScene();
            string sceneName = activeScene.name;

            if (IsSceneExcluded(sceneName))
            {
                Debug.Log($"[SaveManager] Scene '{sceneName}' is excluded from saving. Keeping previous scene: {metaData.currentSceneName ?? "None"}");
                return;
            }

            metaData.currentSceneName = sceneName;
        }

        /// <summary>
        /// Returns true if the given scene name is in the exclusion list.
        /// </summary>
        private bool IsSceneExcluded(string sceneName)
        {
            return excludedSceneNames != null && excludedSceneNames.Contains(sceneName);
        }

        /// <summary>
        /// Loads the last saved scene.
        /// </summary>
        public void LoadSavedScene()
        {
            if (string.IsNullOrEmpty(metaData.currentSceneName))
            {
                Debug.LogWarning("[SaveManager] No saved scene to load.");
                return;
            }

            string sceneToLoad = metaData.currentSceneName;

            if (IsSceneExcluded(sceneToLoad))
            {
                Debug.LogWarning($"[SaveManager] Cannot load excluded scene: {sceneToLoad}");
                return;
            }

            Debug.Log($"[SaveManager] Loading saved scene: {sceneToLoad}");
            SceneManager.LoadScene(sceneToLoad);
        }

        /// <summary>
        /// Returns the name of the last saved scene.
        /// </summary>
        public string GetCurrentSavedScene()
        {
            return metaData.currentSceneName;
        }

        /// <summary>
        /// Checks if a legacy (pre-modular) save exists and needs migration.
        /// </summary>
        private bool HasLegacySave()
        {
            return ES3.KeyExists(LegacySaveDataKey, SaveFileName)
                && !ES3.KeyExists(MetaKey, SaveFileName);
        }

        /// <summary>
        /// Migrates a legacy monolithic save into the modular format.
        /// </summary>
        private void MigrateLegacySave()
        {
            Debug.Log("[SaveManager] Legacy save detected. Migrating to modular format...");

            try
            {
                var legacyData = ES3.Load<SaveData>(LegacySaveDataKey, SaveFileName);
                if (legacyData == null)
                {
                    Debug.LogWarning("[SaveManager] Legacy save data was null. Starting fresh.");
                    metaData = new SaveMetaData();
                    return;
                }

                MigratePlayerMonsterPaths(legacyData);

                metaData = new SaveMetaData
                {
                    saveVersion = CurrentSaveVersion,
                    currentSceneName = legacyData.currentSceneName
                };
                metaData.UpdateTimestamp();

                var playerModule = GetComponent<PlayerCharacterSaveModule>();
                if (playerModule != null && legacyData.playerCharacter != null)
                {
                    playerModule.SaveCharacter(
                        legacyData.playerCharacter.playerName,
                        legacyData.playerCharacter.ToCharacterAppearanceData(),
                        (Combat.CombatStyle)legacyData.playerCharacter.combatStyle
                    );
                    if (legacyData.playerMonsterData != null)
                    {
                        playerModule.SetPlayerMonsterData(legacyData.playerMonsterData);
                    }
                }

                var inventoryManager = Inventory.InventoryManager.Instance;
                if (inventoryManager != null && legacyData.inventoryData != null)
                {
                    var rawData = inventoryManager.RawData;
                    rawData.monsters = legacyData.inventoryData.monsters ?? new List<Inventory.SerializableMonsterInstance>();
                    rawData.runes = legacyData.inventoryData.runes ?? new List<Inventory.SerializableRuneInstance>();
                    rawData.currencies = legacyData.inventoryData.currencies ?? new Dictionary<Inventory.CurrencyType, int>();
                    rawData.soulStones = legacyData.inventoryData.soulStones ?? new List<Inventory.SoulStoneStack>();
                    rawData.materials = legacyData.inventoryData.materials ?? new Dictionary<string, int>();
                    rawData.soulFragments = legacyData.inventoryData.soulFragments ?? new Dictionary<string, int>();
                    rawData.skillLevels = legacyData.inventoryData.skillLevels ?? new Dictionary<string, int>();
                    rawData.collectedSkillIds = legacyData.inventoryData.collectedSkillIds ?? new List<string>();
                }

                var teamManager = Combat.Managers.PlayerTeamManager.Instance;
                if (teamManager != null && legacyData.playerTeamData != null)
                {
                    teamManager.RestoreTeamIds(legacyData.playerTeamData.activeTeamMonsterIds ?? new List<string>());
                }

                ES3.Save(MetaKey, metaData, SaveFileName);
                foreach (var module in registeredModules)
                {
                    module.SaveToFile(SaveFileName);
                }

                Debug.Log("[SaveManager] Legacy save migration complete.");
            }
            catch (Exception exception)
            {
                Debug.LogError($"[SaveManager] Legacy migration failed: {exception.Message}. Starting fresh.");
                metaData = new SaveMetaData();
            }
        }

        /// <summary>
        /// Migrates old resource paths in player monster data.
        /// </summary>
        private void MigratePlayerMonsterPaths(SaveData legacyData)
        {
            if (legacyData.playerMonsterData == null) return;

            var playerData = legacyData.playerMonsterData;

            if (!string.IsNullOrEmpty(playerData.modelPrefabPath)
                && playerData.modelPrefabPath == "PlayerCombat")
            {
                playerData.modelPrefabPath = "Prefabs/Combat/PlayerCombat";
                Debug.Log("[SaveManager] Migrated modelPrefabPath: PlayerCombat -> Prefabs/Combat/PlayerCombat");
            }

            if (!string.IsNullOrEmpty(playerData.animatorControllerPath)
                && !playerData.animatorControllerPath.Contains("/"))
            {
                string oldPath = playerData.animatorControllerPath;
                playerData.animatorControllerPath = $"Animator/Player/CombatStyles/{oldPath}";
                Debug.Log($"[SaveManager] Migrated animatorControllerPath: {oldPath} -> {playerData.animatorControllerPath}");
            }
        }

        private void OnApplicationQuit()
        {
            if (SaveExists())
            {
                SaveGame();
            }

            #if UNITY_EDITOR
            CleanupInstance();
            #endif
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus && SaveExists())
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

    /// <summary>
    /// Lightweight metadata stored alongside modular save data.
    /// </summary>
    [Serializable]
    public class SaveMetaData
    {
        public int saveVersion = 3;
        public string lastSaveTime;
        public string currentSceneName;

        /// <summary>
        /// Updates the save timestamp to the current time.
        /// </summary>
        public void UpdateTimestamp()
        {
            lastSaveTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }
    }
}

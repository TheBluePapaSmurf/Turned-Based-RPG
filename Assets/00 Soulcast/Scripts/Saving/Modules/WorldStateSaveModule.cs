using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Soulcast.SaveSystem
{
    /// <summary>
    /// Manages transient world state: tracks defeated enemies within a scene session.
    /// Regular enemies respawn on scene re-entry; permanently defeated enemies never respawn.
    /// </summary>
    public class WorldStateSaveModule : MonoBehaviour, ISaveModule
    {
        public static WorldStateSaveModule Instance { get; private set; }

        public string SaveKey => GameStrings.SaveKeys.WorldStateData;

        private WorldStateSaveData stateData = new WorldStateSaveData();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }

            Instance = this;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }

            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        /// <summary>
        /// Clears the transient defeated enemy list when a new scene is loaded (respawn behavior).
        /// Permanently defeated enemies are preserved.
        /// </summary>
        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (mode != LoadSceneMode.Single) return;

            string newSceneName = scene.name;

            if (stateData.trackedSceneName != newSceneName)
            {
                int clearedCount = stateData.defeatedEnemyIds.Count;
                stateData.defeatedEnemyIds.Clear();
                stateData.trackedSceneName = newSceneName;

                Debug.Log($"[WorldStateSaveModule] Scene changed to '{newSceneName}'. " +
                          $"Cleared {clearedCount} transient defeated enemies (respawn enabled).");
            }
        }

        /// <summary>
        /// Marks a regular enemy as defeated for the current scene session.
        /// This enemy will respawn when the player re-enters the scene.
        /// </summary>
        public void MarkEnemyDefeated(string enemyId)
        {
            if (string.IsNullOrEmpty(enemyId)) return;

            if (!stateData.defeatedEnemyIds.Contains(enemyId))
            {
                stateData.defeatedEnemyIds.Add(enemyId);
                Debug.Log($"[WorldStateSaveModule] Enemy '{enemyId}' marked as defeated (transient).");
            }
        }

        /// <summary>
        /// Marks an enemy as permanently defeated (e.g. bosses, story-critical enemies).
        /// This enemy will never respawn, even when re-entering the scene.
        /// </summary>
        public void MarkEnemyPermanentlyDefeated(string enemyId)
        {
            if (string.IsNullOrEmpty(enemyId)) return;

            if (!stateData.permanentlyDefeatedEnemyIds.Contains(enemyId))
            {
                stateData.permanentlyDefeatedEnemyIds.Add(enemyId);
                Debug.Log($"[WorldStateSaveModule] Enemy '{enemyId}' marked as permanently defeated.");
            }
        }

        /// <summary>
        /// Checks if an enemy is currently defeated (either transient or permanent).
        /// </summary>
        public bool IsEnemyDefeated(string enemyId)
        {
            if (string.IsNullOrEmpty(enemyId)) return false;

            return stateData.defeatedEnemyIds.Contains(enemyId)
                || stateData.permanentlyDefeatedEnemyIds.Contains(enemyId);
        }

        /// <summary>
        /// Checks if an enemy is permanently defeated.
        /// </summary>
        public bool IsEnemyPermanentlyDefeated(string enemyId)
        {
            if (string.IsNullOrEmpty(enemyId)) return false;

            return stateData.permanentlyDefeatedEnemyIds.Contains(enemyId);
        }

        /// <summary>
        /// Marks a world object as interacted with (e.g. opened chests, activated triggers).
        /// These interactions are permanent across scenes and saves.
        /// </summary>
        public void MarkObjectInteracted(string objectId)
        {
            if (string.IsNullOrEmpty(objectId)) return;

            if (!stateData.interactedObjectIds.Contains(objectId))
            {
                stateData.interactedObjectIds.Add(objectId);
                Debug.Log($"[WorldStateSaveModule] Object '{objectId}' marked as interacted.");
            }
        }

        /// <summary>
        /// Checks if a world object has been interacted with.
        /// </summary>
        public bool IsObjectInteracted(string objectId)
        {
            if (string.IsNullOrEmpty(objectId)) return false;

            return stateData.interactedObjectIds.Contains(objectId);
        }

        /// <summary>
        /// Writes world state data to the save file.
        /// </summary>
        public void SaveToFile(string fileName)
        {
            ES3.Save(SaveKey, stateData, fileName);
            Debug.Log($"[WorldStateSaveModule] Saved: {stateData.defeatedEnemyIds.Count} transient, " +
                      $"{stateData.permanentlyDefeatedEnemyIds.Count} permanent defeated enemies, " +
                      $"{stateData.interactedObjectIds.Count} interacted objects.");
        }

        /// <summary>
        /// Loads world state data from the save file.
        /// </summary>
        public void LoadFromFile(string fileName)
        {
            if (!ES3.KeyExists(SaveKey, fileName))
            {
                Debug.Log("[WorldStateSaveModule] No saved world state data found.");
                return;
            }

            stateData = ES3.Load<WorldStateSaveData>(SaveKey, fileName);

            if (stateData == null)
            {
                stateData = new WorldStateSaveData();
                Debug.LogWarning("[WorldStateSaveModule] Loaded data was null, reset to default.");
                return;
            }

            Debug.Log($"[WorldStateSaveModule] Loaded: {stateData.defeatedEnemyIds.Count} transient, " +
                      $"{stateData.permanentlyDefeatedEnemyIds.Count} permanent defeated enemies, " +
                      $"{stateData.interactedObjectIds.Count} interacted objects.");
        }

        /// <summary>
        /// Resets all world state data for a new game.
        /// </summary>
        public void ResetToDefault()
        {
            stateData = new WorldStateSaveData();
            Debug.Log("[WorldStateSaveModule] World state reset to default.");
        }
    }
}

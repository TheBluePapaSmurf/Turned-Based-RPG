using System.Collections.Generic;
using UnityEngine;

namespace Soulcast.Tutorial
{
    /// <summary>
    /// Handles persistence for guided tutorial completion states using Easy Save 3.
    /// Each completed tutorial ID is stored in a HashSet saved under a single ES3 key.
    /// </summary>
    public static class GuidedTutorialSaveService
    {
        private const string SaveKey = "GuidedTutorials_Completed";
        private static HashSet<string> completedTutorialIds;

        /// <summary>Loads completed tutorial IDs from disk into memory.</summary>
        public static void LoadFromDisk()
        {
            if (ES3.KeyExists(SaveKey))
            {
                var savedList = ES3.Load<List<string>>(SaveKey);
                completedTutorialIds = new HashSet<string>(savedList);
            }
            else
            {
                completedTutorialIds = new HashSet<string>();
            }

            Debug.Log($"[GuidedTutorialSaveService] Loaded {completedTutorialIds.Count} completed tutorial(s).");
        }

        /// <summary>Returns true if the tutorial with the given ID has already been completed.</summary>
        public static bool IsCompleted(string tutorialId)
        {
            EnsureLoaded();
            return completedTutorialIds.Contains(tutorialId);
        }

        /// <summary>Marks a tutorial as completed and persists to disk.</summary>
        public static void MarkCompleted(string tutorialId)
        {
            EnsureLoaded();

            if (completedTutorialIds.Add(tutorialId))
            {
                SaveToDisk();
                Debug.Log($"[GuidedTutorialSaveService] Tutorial '{tutorialId}' marked as completed.");
            }
        }

        /// <summary>Clears all completion records (useful for debug or new-game).</summary>
        public static void ResetAll()
        {
            completedTutorialIds = new HashSet<string>();
            SaveToDisk();
            Debug.Log("[GuidedTutorialSaveService] All tutorial completion data reset.");
        }

        /// <summary>Persists the current set to disk via ES3.</summary>
        private static void SaveToDisk()
        {
            var listToSave = new List<string>(completedTutorialIds);
            ES3.Save(SaveKey, listToSave);
        }

        /// <summary>Lazy-loads from disk if not yet initialized.</summary>
        private static void EnsureLoaded()
        {
            if (completedTutorialIds == null)
            {
                LoadFromDisk();
            }
        }
    }
}

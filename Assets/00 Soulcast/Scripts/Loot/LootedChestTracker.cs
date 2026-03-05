using UnityEngine;
using System.Collections.Generic;

namespace Soulcast.Loot
{
    /// <summary>
    /// Singleton tracker that remembers which chests have been looted during a session.
    /// Follows the same pattern as DefeatedEnemyTracker.
    /// </summary>
    public class LootedChestTracker : MonoBehaviour
    {
        private static LootedChestTracker instance;
        public static LootedChestTracker Instance
        {
            get
            {
                if (instance == null)
                {
                    GameObject trackerObject = new GameObject("LootedChestTracker");
                    instance = trackerObject.AddComponent<LootedChestTracker>();
                    DontDestroyOnLoad(trackerObject);
                }
                return instance;
            }
        }

        private HashSet<string> lootedChestIds = new HashSet<string>();

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);
        }

        /// <summary>Marks a chest as looted by its unique identifier.</summary>
        public void MarkChestAsLooted(string chestId)
        {
            if (string.IsNullOrEmpty(chestId))
            {
                Debug.LogWarning("[LootedChestTracker] Tried to mark chest with null or empty ID as looted.");
                return;
            }

            lootedChestIds.Add(chestId);
            Debug.Log($"[LootedChestTracker] Chest marked as looted: {chestId}");
        }

        /// <summary>Checks if a chest has already been looted.</summary>
        public bool IsChestLooted(string chestId)
        {
            if (string.IsNullOrEmpty(chestId))
                return false;

            return lootedChestIds.Contains(chestId);
        }

        /// <summary>Clears all looted chest records.</summary>
        public void ClearLootedChests()
        {
            lootedChestIds.Clear();
            Debug.Log("[LootedChestTracker] All looted chests cleared.");
        }
    }
}

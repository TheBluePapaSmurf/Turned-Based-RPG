using System.Collections.Generic;
using UnityEngine;
using Soulcast.Inventory;

namespace Soulcast.SaveSystem
{
    /// <summary>
    /// Handles saving and loading of the monster collection: owned monsters, equipped runes,
    /// XP, levels, unlock status, skill levels, and soul fragments per monster.
    /// </summary>
    public class MonsterSaveModule : MonoBehaviour, ISaveModule
    {
        public string SaveKey => GameStrings.SaveKeys.MonsterCollection;

        /// <summary>
        /// Syncs monster runtime data and writes it to the save file.
        /// </summary>
        public void SaveToFile(string fileName)
        {
            var inventory = InventoryManager.Instance;
            if (inventory == null || inventory.RawData == null)
            {
                Debug.LogWarning("[MonsterSaveModule] InventoryManager or RawData not initialized, skipping save.");
                return;
            }

            inventory.PrepareMonsterDataForSave();

            var rawData = inventory.RawData;
            var data = new MonsterCollectionSaveData
            {
                monsters = rawData.monsters != null
                    ? new List<SerializableMonsterInstance>(rawData.monsters)
                    : new List<SerializableMonsterInstance>(),
                soulFragments = rawData.soulFragments != null
                    ? new Dictionary<string, int>(rawData.soulFragments)
                    : new Dictionary<string, int>(),
                skillLevels = rawData.skillLevels != null
                    ? new Dictionary<string, int>(rawData.skillLevels)
                    : new Dictionary<string, int>(),
                collectedSkillIds = rawData.collectedSkillIds != null
                    ? new List<string>(rawData.collectedSkillIds)
                    : new List<string>()
            };

            ES3.Save(SaveKey, data, fileName);
            Debug.Log($"[MonsterSaveModule] Saved {data.monsters.Count} monsters, {data.soulFragments.Count} soul fragment entries, {data.skillLevels.Count} skill levels.");
        }

        /// <summary>
        /// Reads monster collection data from file and pushes it into InventoryManager.
        /// </summary>
        public void LoadFromFile(string fileName)
        {
            if (!ES3.KeyExists(SaveKey, fileName))
            {
                Debug.Log("[MonsterSaveModule] No saved monster data found.");
                return;
            }

            var data = ES3.Load<MonsterCollectionSaveData>(SaveKey, fileName);
            var inventory = InventoryManager.Instance;
            if (inventory == null || inventory.RawData == null || data == null)
            {
                Debug.LogWarning("[MonsterSaveModule] InventoryManager or RawData not initialized, skipping load.");
                return;
            }

            var rawData = inventory.RawData;
            rawData.monsters = data.monsters ?? new List<SerializableMonsterInstance>();
            rawData.soulFragments = data.soulFragments ?? new Dictionary<string, int>();
            rawData.skillLevels = data.skillLevels ?? new Dictionary<string, int>();
            rawData.collectedSkillIds = data.collectedSkillIds ?? new List<string>();

            Debug.Log($"[MonsterSaveModule] Loaded {rawData.monsters.Count} monsters, {rawData.soulFragments.Count} soul fragment entries.");
        }

        /// <summary>
        /// Clears all monster-related data for a new game.
        /// </summary>
        public void ResetToDefault()
        {
            var inventory = InventoryManager.Instance;
            if (inventory == null || inventory.RawData == null) return;

            var rawData = inventory.RawData;
            rawData.monsters.Clear();
            rawData.soulFragments?.Clear();
            rawData.skillLevels?.Clear();
            rawData.collectedSkillIds?.Clear();

            Debug.Log("[MonsterSaveModule] Monster data reset to default.");
        }
    }
}

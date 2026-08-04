using System.Collections.Generic;
using UnityEngine;
using Soulcast.Inventory;

namespace Soulcast.SaveSystem
{
    /// <summary>
    /// Handles saving and loading of the rune inventory: owned runes, their levels and stats.
    /// </summary>
    public class RuneInventorySaveModule : MonoBehaviour, ISaveModule
    {
        public string SaveKey => GameStrings.SaveKeys.RuneInventory;

        /// <summary>
        /// Reads rune data from InventoryManager and writes it to the save file.
        /// </summary>
        public void SaveToFile(string fileName)
        {
            var inventory = InventoryManager.Instance;
            if (inventory == null || inventory.RawData == null)
            {
                Debug.LogWarning("[RuneInventorySaveModule] InventoryManager or RawData not initialized, skipping save.");
                return;
            }

            var rawData = inventory.RawData;
            var data = new RuneInventorySaveData
            {
                runes = rawData.runes != null
                    ? new List<SerializableRuneInstance>(rawData.runes)
                    : new List<SerializableRuneInstance>()
            };

            ES3.Save(SaveKey, data, fileName);
            Debug.Log($"[RuneInventorySaveModule] Saved {data.runes.Count} runes.");
        }

        /// <summary>
        /// Reads rune inventory data from file and pushes it into InventoryManager.
        /// </summary>
        public void LoadFromFile(string fileName)
        {
            if (!ES3.KeyExists(SaveKey, fileName))
            {
                Debug.Log("[RuneInventorySaveModule] No saved rune data found.");
                return;
            }

            var data = ES3.Load<RuneInventorySaveData>(SaveKey, fileName);
            var inventory = InventoryManager.Instance;
            if (inventory == null || inventory.RawData == null || data == null)
            {
                Debug.LogWarning("[RuneInventorySaveModule] InventoryManager or RawData not initialized, skipping load.");
                return;
            }

            inventory.RawData.runes = data.runes ?? new List<SerializableRuneInstance>();
            Debug.Log($"[RuneInventorySaveModule] Loaded {inventory.RawData.runes.Count} runes.");
        }

        /// <summary>
        /// Clears all rune data for a new game.
        /// </summary>
        public void ResetToDefault()
        {
            var inventory = InventoryManager.Instance;
            if (inventory == null || inventory.RawData == null) return;

            inventory.RawData.runes.Clear();
            Debug.Log("[RuneInventorySaveModule] Rune data reset to default.");
        }
    }
}

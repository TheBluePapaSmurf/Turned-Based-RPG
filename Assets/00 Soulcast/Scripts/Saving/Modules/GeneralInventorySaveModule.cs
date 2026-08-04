using System.Collections.Generic;
using UnityEngine;
using Soulcast.Inventory;
using Soulcast.Combat.Managers;

namespace Soulcast.SaveSystem
{
    /// <summary>
    /// Handles saving and loading of general inventory data: currencies (soul coins, premium),
    /// soul stones, materials, and team composition.
    /// </summary>
    public class GeneralInventorySaveModule : MonoBehaviour, ISaveModule
    {
        public string SaveKey => GameStrings.SaveKeys.GeneralInventory;

        /// <summary>
        /// Reads currency, soul stone, material, and team data, then writes to file.
        /// </summary>
        public void SaveToFile(string fileName)
        {
            var data = new GeneralInventorySaveData();

            CaptureInventoryData(data);
            CaptureTeamData(data);

            ES3.Save(SaveKey, data, fileName);
            Debug.Log($"[GeneralInventorySaveModule] Saved currencies, {data.soulStones.Count} soul stones, {data.materials.Count} materials, {data.activeTeamMonsterIds.Count} team members.");
        }

        /// <summary>
        /// Reads general inventory data from file and pushes it into the relevant managers.
        /// </summary>
        public void LoadFromFile(string fileName)
        {
            if (!ES3.KeyExists(SaveKey, fileName))
            {
                Debug.Log("[GeneralInventorySaveModule] No saved general inventory data found.");
                return;
            }

            var data = ES3.Load<GeneralInventorySaveData>(SaveKey, fileName);
            if (data == null)
            {
                Debug.LogWarning("[GeneralInventorySaveModule] Loaded data is null.");
                return;
            }

            RestoreInventoryData(data);
            RestoreTeamData(data);

            Debug.Log($"[GeneralInventorySaveModule] Loaded currencies, {data.soulStones.Count} soul stones, {data.materials.Count} materials, {data.activeTeamMonsterIds.Count} team members.");
        }

        /// <summary>
        /// Resets currencies, soul stones, materials, and team for a new game.
        /// </summary>
        public void ResetToDefault()
        {
            var inventory = InventoryManager.Instance;
            if (inventory != null && inventory.RawData != null)
            {
                var rawData = inventory.RawData;
                rawData.currencies = new Dictionary<CurrencyType, int>
                {
                    { CurrencyType.SoulCoins, 0 },
                    { CurrencyType.Crystals, 0 }
                };
                rawData.soulStones.Clear();
                rawData.materials.Clear();
            }

            var teamManager = PlayerTeamManager.Instance;
            if (teamManager != null)
            {
                teamManager.ClearActiveTeam();
            }

            Debug.Log("[GeneralInventorySaveModule] General inventory data reset to default.");
        }

        /// <summary>
        /// Captures currency, soul stone, and material data from InventoryManager.
        /// </summary>
        private void CaptureInventoryData(GeneralInventorySaveData data)
        {
            var inventory = InventoryManager.Instance;
            if (inventory == null || inventory.RawData == null)
            {
                Debug.LogWarning("[GeneralInventorySaveModule] InventoryManager or RawData not initialized, skipping capture.");
                return;
            }

            var rawData = inventory.RawData;
            data.currencies = rawData.currencies != null
                ? new Dictionary<CurrencyType, int>(rawData.currencies)
                : new Dictionary<CurrencyType, int>
                {
                    { CurrencyType.SoulCoins, 0 },
                    { CurrencyType.Crystals, 0 }
                };
            data.soulStones = rawData.soulStones != null
                ? new List<SoulStoneStack>(rawData.soulStones)
                : new List<SoulStoneStack>();
            data.materials = rawData.materials != null
                ? new Dictionary<string, int>(rawData.materials)
                : new Dictionary<string, int>();
        }

        /// <summary>
        /// Captures active team monster IDs from PlayerTeamManager.
        /// </summary>
        private void CaptureTeamData(GeneralInventorySaveData data)
        {
            var teamManager = PlayerTeamManager.Instance;
            if (teamManager == null)
            {
                Debug.LogWarning("[GeneralInventorySaveModule] PlayerTeamManager not available.");
                return;
            }

            data.activeTeamMonsterIds = teamManager.GetActiveTeamIds();
        }

        /// <summary>
        /// Pushes loaded currency, soul stone, and material data into InventoryManager.
        /// </summary>
        private void RestoreInventoryData(GeneralInventorySaveData data)
        {
            var inventory = InventoryManager.Instance;
            if (inventory == null || inventory.RawData == null)
            {
                Debug.LogWarning("[GeneralInventorySaveModule] InventoryManager or RawData not initialized, skipping restore.");
                return;
            }

            var rawData = inventory.RawData;
            rawData.currencies = data.currencies ?? new Dictionary<CurrencyType, int>
            {
                { CurrencyType.SoulCoins, 0 },
                { CurrencyType.Crystals, 0 }
            };
            rawData.soulStones = data.soulStones ?? new List<SoulStoneStack>();
            rawData.materials = data.materials ?? new Dictionary<string, int>();
        }

        /// <summary>
        /// Pushes loaded team data into PlayerTeamManager.
        /// </summary>
        private void RestoreTeamData(GeneralInventorySaveData data)
        {
            var teamManager = PlayerTeamManager.Instance;
            if (teamManager == null)
            {
                Debug.LogWarning("[GeneralInventorySaveModule] PlayerTeamManager not available.");
                return;
            }

            teamManager.RestoreTeamIds(data.activeTeamMonsterIds ?? new List<string>());
        }
    }
}

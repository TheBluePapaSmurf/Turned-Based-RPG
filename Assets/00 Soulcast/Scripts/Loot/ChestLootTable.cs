using System;
using UnityEngine;
using Soulcast.Inventory;

namespace Soulcast.Loot
{
    /// <summary>
    /// Defines the possible loot drops from a chest.
    /// Each entry has a reward type, quantity range, and optional asset references.
    /// </summary>
    [CreateAssetMenu(fileName = "New ChestLootTable", menuName = "Soul Casters/Loot/Chest Loot Table")]
    public class ChestLootTable : ScriptableObject
    {
        [Header("Loot Entries")]
        [Tooltip("All possible loot entries in this chest.")]
        [SerializeField] private ChestLootEntry[] lootEntries;

        public ChestLootEntry[] LootEntries => lootEntries;

        /// <summary>Validates that at least one loot entry exists.</summary>
        private void OnValidate()
        {
            if (lootEntries == null || lootEntries.Length == 0)
            {
                Debug.LogWarning($"[ChestLootTable] '{name}' has no loot entries configured.");
            }
        }
    }

    [Serializable]
    public class ChestLootEntry
    {
        [Tooltip("The type of reward this entry gives.")]
        public ChestRewardType rewardType;

        [Header("Quantity")]
        [Tooltip("Minimum amount to give.")]
        [Min(1)] public int minQuantity = 1;

        [Tooltip("Maximum amount to give.")]
        [Min(1)] public int maxQuantity = 1;

        [Header("Currency (if reward type is Currency)")]
        [Tooltip("Which currency type to award.")]
        public CurrencyType currencyType;

        [Header("Soul Stone (if reward type is SoulStone)")]
        [Tooltip("The soul stone asset to award.")]
        public SoulStoneData soulStone;

        [Header("Material (if reward type is Material)")]
        [Tooltip("The material asset to award.")]
        public MaterialData material;

        [Header("Display Override")]
        [Tooltip("Optional custom icon. If null, the system uses the item's default icon.")]
        public Sprite customIcon;

        [Tooltip("Optional custom display name. If empty, the system uses the item's default name.")]
        public string customDisplayName;

        /// <summary>Rolls a random quantity between min and max (inclusive).</summary>
        public int RollQuantity()
        {
            return UnityEngine.Random.Range(minQuantity, maxQuantity + 1);
        }

        /// <summary>Returns a display-friendly name for this entry.</summary>
        public string GetDisplayName()
        {
            if (!string.IsNullOrEmpty(customDisplayName))
                return customDisplayName;

            return rewardType switch
            {
                ChestRewardType.Currency => currencyType.ToString(),
                ChestRewardType.SoulStone => soulStone != null ? soulStone.StoneName : "Soul Stone",
                ChestRewardType.Material => material != null ? material.MaterialName : "Material",
                _ => "Unknown"
            };
        }

        /// <summary>Returns the icon for this entry.</summary>
        public Sprite GetIcon()
        {
            if (customIcon != null)
                return customIcon;

            return rewardType switch
            {
                ChestRewardType.SoulStone => soulStone != null ? soulStone.Icon : null,
                ChestRewardType.Material => material != null ? material.Icon : null,
                _ => null
            };
        }
    }

    public enum ChestRewardType
    {
        Currency,
        SoulStone,
        Material
    }
}

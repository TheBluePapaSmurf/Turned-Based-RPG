using UnityEngine;

namespace Soulcast.Loot
{
    /// <summary>
    /// Represents a single resolved loot drop with display information.
    /// Created by LootableChest after rolling quantities from the loot table.
    /// </summary>
    public struct LootResult
    {
        public string displayName;
        public Sprite icon;
        public int quantity;

        public LootResult(string displayName, Sprite icon, int quantity)
        {
            this.displayName = displayName;
            this.icon = icon;
            this.quantity = quantity;
        }
    }
}

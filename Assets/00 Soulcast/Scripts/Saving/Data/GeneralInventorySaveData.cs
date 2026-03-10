using System;
using System.Collections.Generic;
using Soulcast.Inventory;

namespace Soulcast.SaveSystem
{
    /// <summary>
    /// Persistent data for general inventory: currencies, soul stones, materials, and team composition.
    /// </summary>
    [Serializable]
    public class GeneralInventorySaveData
    {
        public Dictionary<CurrencyType, int> currencies = new Dictionary<CurrencyType, int>
        {
            { CurrencyType.SoulCoins, 0 },
            { CurrencyType.Crystals, 0 }
        };
        public List<SoulStoneStack> soulStones = new List<SoulStoneStack>();
        public Dictionary<string, int> materials = new Dictionary<string, int>();
        public List<string> activeTeamMonsterIds = new List<string>();
    }
}

using System;
using System.Collections.Generic;
using Soulcast.Inventory;

namespace Soulcast.SaveSystem
{
    /// <summary>
    /// Persistent data for the rune inventory: owned runes and their levels.
    /// </summary>
    [Serializable]
    public class RuneInventorySaveData
    {
        public List<SerializableRuneInstance> runes = new List<SerializableRuneInstance>();
    }
}

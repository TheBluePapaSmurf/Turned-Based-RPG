using System;
using System.Collections.Generic;
using Soulcast.Inventory;

namespace Soulcast.SaveSystem
{
    /// <summary>
    /// Persistent data for the monster collection: owned monsters, soul fragments, skill levels.
    /// </summary>
    [Serializable]
    public class MonsterCollectionSaveData
    {
        public List<SerializableMonsterInstance> monsters = new List<SerializableMonsterInstance>();
        public Dictionary<string, int> soulFragments = new Dictionary<string, int>();
        public Dictionary<string, int> skillLevels = new Dictionary<string, int>();
        public List<string> collectedSkillIds = new List<string>();
    }
}

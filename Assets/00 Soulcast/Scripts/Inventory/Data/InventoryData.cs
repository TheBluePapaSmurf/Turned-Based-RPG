using System;
using System.Collections.Generic;
using Soulcast.Combat.Monsters;

namespace Soulcast.Inventory
{
    [Serializable]
    public class InventoryData
    {
        public Dictionary<CurrencyType, int> currencies;
        public List<SoulStoneStack> soulStones;
        public List<SerializableMonsterInstance> monsters;
        public List<string> collectedSkillIds;
        public List<SerializableRuneInstance> runes;
        public Dictionary<string, int> materials;
        public Dictionary<string, int> soulFragments;
        public Dictionary<string, int> skillLevels;

        public InventoryData()
        {
            currencies = new Dictionary<CurrencyType, int>
            {
                { CurrencyType.SoulCoins, 0 },
                { CurrencyType.Crystals, 0 }
            };
            soulStones = new List<SoulStoneStack>();
            monsters = new List<SerializableMonsterInstance>();
            collectedSkillIds = new List<string>();
            runes = new List<SerializableRuneInstance>();
            materials = new Dictionary<string, int>();
            soulFragments = new Dictionary<string, int>();
            skillLevels = new Dictionary<string, int>();
        }
    }

    [Serializable]
    public class SoulStoneStack
    {
        public string soulStoneId;
        public int count;

        public SoulStoneStack(string id, int amount)
        {
            soulStoneId = id;
            count = amount;
        }
    }

    [Serializable]
    public class SerializableMonsterInstance
    {
        public string monsterDataId;
        public int currentLevel;
        public int currentStars;
        public int currentExperience;
        public bool isLocked;
        public string[] equippedRuneIds;
        public string uniqueInstanceId;
        public bool isPlayerCharacter;
        public int evolutionStage;

        public SerializableMonsterInstance(MonsterInstance monster)
        {
            monsterDataId = monster.MonsterId;
            currentLevel = monster.CurrentLevel;
            currentStars = monster.CurrentStars;
            currentExperience = monster.CurrentExperience;
            isLocked = monster.IsLocked;
            uniqueInstanceId = System.Guid.NewGuid().ToString();
            isPlayerCharacter = monster.IsPlayerCharacter;
            evolutionStage = monster.CurrentEvolutionStage;

            equippedRuneIds = new string[6];
            for (int i = 0; i < 6; i++)
            {
                var rune = monster.GetEquippedRune((Combat.Data.RuneSlot)(i + 1));
                equippedRuneIds[i] = rune?.RuneId ?? string.Empty;
            }
        }
    }

    [Serializable]
    public class SerializableRuneInstance
    {
        public string runeId;
        public int runeLevel;
        public string uniqueInstanceId;

        public SerializableRuneInstance(string runeId, int level = 0)
        {
            this.runeId = runeId;
            this.runeLevel = level;
            this.uniqueInstanceId = System.Guid.NewGuid().ToString();
        }
    }
}

using System;

namespace Soulcast.SaveSystem
{
    [Serializable]
    public class SerializablePlayerMonsterData
    {
        public string monsterId;
        public string monsterName;
        public string description;
        public int baseStars;
        
        public string elementId;
        public string role;
        
        public BaseStatsData baseStats;
        public float levelScalingFactor;
        public float starScalingFactor;
        public int maxEnergy;
        public int energyRegenPerTurn;
        
        public string passiveSkillId;
        public string basicSkillId;
        public string normalSkillId;
        public string specialSkillId;
        
        public string modelPrefabPath;
        public string animatorControllerPath;
        
        public SerializablePlayerMonsterData()
        {
            monsterId = string.Empty;
            monsterName = string.Empty;
            description = string.Empty;
            baseStars = 1;
            elementId = string.Empty;
            role = string.Empty;
            baseStats = new BaseStatsData();
            levelScalingFactor = 1.0f;
            starScalingFactor = 1.0f;
            maxEnergy = 100;
            energyRegenPerTurn = 10;
            passiveSkillId = string.Empty;
            basicSkillId = string.Empty;
            normalSkillId = string.Empty;
            specialSkillId = string.Empty;
            modelPrefabPath = string.Empty;
            animatorControllerPath = string.Empty;
        }
    }
    
    [Serializable]
    public struct BaseStatsData
    {
        public int healthPoints;
        public int attack;
        public int defense;
        public int speed;
        public int criticalRate;
        public int criticalDamage;
        public int accuracy;
        public int resistance;
        
        public BaseStatsData(Combat.BaseStats stats)
        {
            healthPoints = stats.healthPoints;
            attack = stats.attack;
            defense = stats.defense;
            speed = stats.speed;
            criticalRate = stats.criticalRate;
            criticalDamage = stats.criticalDamage;
            accuracy = stats.accuracy;
            resistance = stats.resistance;
        }
        
        public Combat.BaseStats ToBaseStats()
        {
            return new Combat.BaseStats(
                healthPoints,
                attack,
                defense,
                speed,
                criticalRate,
                criticalDamage,
                accuracy,
                resistance
            );
        }
    }
}

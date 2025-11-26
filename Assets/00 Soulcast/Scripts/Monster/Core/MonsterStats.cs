using UnityEngine;

namespace Soulcast.MonsterSystem
{
    [System.Serializable]
    public class MonsterStats
    {
        public int health;
        public int attack;
        public int defense;
        public int speed;
        public int energy;
        public float criticalRate;
        public float criticalDamage;
        public float accuracy;
        public float resistance;

        public MonsterStats()
        {
            health = 0;
            attack = 0;
            defense = 0;
            speed = 0;
            energy = 0;
            criticalRate = 0f;
            criticalDamage = 0f;
            accuracy = 0f;
            resistance = 0f;
        }

        public MonsterStats(CombatEntityData entityData, int level = 1, int starLevel = 1)
        {
            if (entityData == null)
            {
                Debug.LogError("Cannot create MonsterStats from null CombatEntityData");
                return;
            }

            float totalMultiplier = CalculateTotalMultiplier(entityData, level, starLevel);

            health = Mathf.RoundToInt(entityData.baseHP * totalMultiplier);
            attack = Mathf.RoundToInt(entityData.baseATK * totalMultiplier);
            defense = Mathf.RoundToInt(entityData.baseDEF * totalMultiplier);
            speed = Mathf.RoundToInt(entityData.baseSPD * totalMultiplier);
            energy = Mathf.RoundToInt(entityData.baseEnergy * totalMultiplier);

            criticalRate = entityData.baseCriticalRate + (starLevel - 1) * RoleConstants.CRIT_RATE_PER_STAR;
            criticalDamage = entityData.baseCriticalDamage + (starLevel - 1) * RoleConstants.CRIT_DAMAGE_PER_STAR;
            accuracy = entityData.baseAccuracy + (starLevel - 1) * RoleConstants.ACCURACY_PER_STAR;
            resistance = entityData.baseResistance + (starLevel - 1) * RoleConstants.RESISTANCE_PER_STAR;
        }

        private float CalculateTotalMultiplier(CombatEntityData entityData, int level, int starLevel)
        {
            float levelMultiplier = GetLevelMultiplier(level);
            float starMultiplier = GetStarLevelMultiplier(starLevel);
            return levelMultiplier * starMultiplier;
        }

        private float GetLevelMultiplier(int level)
        {
            return 1f + (Mathf.Pow(level - 1, RoleConstants.LEVEL_SCALING_EXPONENT) * RoleConstants.LEVEL_SCALING_MULTIPLIER);
        }

        private float GetStarLevelMultiplier(int starLevel)
        {
            return starLevel switch
            {
                1 => RoleConstants.STAR_1_MULTIPLIER,
                2 => RoleConstants.STAR_2_MULTIPLIER,
                3 => RoleConstants.STAR_3_MULTIPLIER,
                4 => RoleConstants.STAR_4_MULTIPLIER,
                5 => RoleConstants.STAR_5_MULTIPLIER,
                _ => RoleConstants.STAR_1_MULTIPLIER
            };
        }
    }
}

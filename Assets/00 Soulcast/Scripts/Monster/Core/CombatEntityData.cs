using UnityEngine;
using System.Collections.Generic;

namespace Soulcast.MonsterSystem
{
    public abstract class CombatEntityData : ScriptableObject
    {
        [Header("Basic Information")]
        public string entityName;

        [TextArea(2, 4)]
        public string description;

        [Header("Visual")]
        public GameObject modelPrefab;
        public Sprite icon;
        public Color entityColor = Color.white;

        [Header("Base Stats")]
        public int baseHP = 80;
        public int baseATK = 15;
        public int baseDEF = 10;
        public int baseSPD = 8;
        public int baseEnergy = 40;

        [Header("Combat Stats")]
        [Range(0f, 100f)]
        public float baseCriticalRate = 5f;

        [Range(100f, 300f)]
        public float baseCriticalDamage = 150f;

        [Range(0f, 100f)]
        public float baseAccuracy = 85f;

        [Range(0f, 100f)]
        public float baseResistance = 15f;

        public abstract List<MonsterAction> GetAvailableActions();
        public abstract ElementType GetCurrentElement();
        public abstract MonsterRole GetCurrentRole();
        public abstract MonsterStats GetStats(int level = 1);

        public static MonsterStats ApplyRoleBonusesToStats(MonsterStats stats, MonsterRole role)
        {
            MonsterStats adjustedStats = new MonsterStats
            {
                health = stats.health,
                attack = stats.attack,
                defense = stats.defense,
                speed = stats.speed,
                energy = stats.energy,
                criticalRate = stats.criticalRate,
                criticalDamage = stats.criticalDamage,
                accuracy = stats.accuracy,
                resistance = stats.resistance
            };

            switch (role)
            {
                case MonsterRole.Tank:
                    adjustedStats.health = Mathf.RoundToInt(stats.health * RoleConstants.TANK_HEALTH_MULTIPLIER);
                    adjustedStats.defense = Mathf.RoundToInt(stats.defense * RoleConstants.TANK_DEFENSE_MULTIPLIER);
                    adjustedStats.attack = Mathf.RoundToInt(stats.attack * RoleConstants.TANK_ATTACK_MULTIPLIER);
                    adjustedStats.resistance += RoleConstants.TANK_RESISTANCE_BONUS;
                    break;

                case MonsterRole.DPS:
                    adjustedStats.attack = Mathf.RoundToInt(stats.attack * RoleConstants.DPS_ATTACK_MULTIPLIER);
                    adjustedStats.criticalRate += RoleConstants.DPS_CRIT_RATE_BONUS;
                    adjustedStats.criticalDamage += RoleConstants.DPS_CRIT_DAMAGE_BONUS;
                    adjustedStats.health = Mathf.RoundToInt(stats.health * RoleConstants.DPS_HEALTH_MULTIPLIER);
                    break;

                case MonsterRole.Support:
                    adjustedStats.energy = Mathf.RoundToInt(stats.energy * RoleConstants.SUPPORT_ENERGY_MULTIPLIER);
                    adjustedStats.speed = Mathf.RoundToInt(stats.speed * RoleConstants.SUPPORT_SPEED_MULTIPLIER);
                    adjustedStats.accuracy += RoleConstants.SUPPORT_ACCURACY_BONUS;
                    adjustedStats.attack = Mathf.RoundToInt(stats.attack * RoleConstants.SUPPORT_ATTACK_MULTIPLIER);
                    break;

                case MonsterRole.Healer:
                    adjustedStats.energy = Mathf.RoundToInt(stats.energy * RoleConstants.HEALER_ENERGY_MULTIPLIER);
                    adjustedStats.resistance += RoleConstants.HEALER_RESISTANCE_BONUS;
                    adjustedStats.attack = Mathf.RoundToInt(stats.attack * RoleConstants.HEALER_ATTACK_MULTIPLIER);
                    adjustedStats.health = Mathf.RoundToInt(stats.health * RoleConstants.HEALER_HEALTH_MULTIPLIER);
                    break;

                case MonsterRole.Assassin:
                    adjustedStats.speed = Mathf.RoundToInt(stats.speed * RoleConstants.ASSASSIN_SPEED_MULTIPLIER);
                    adjustedStats.criticalRate += RoleConstants.ASSASSIN_CRIT_RATE_BONUS;
                    adjustedStats.attack = Mathf.RoundToInt(stats.attack * RoleConstants.ASSASSIN_ATTACK_MULTIPLIER);
                    adjustedStats.health = Mathf.RoundToInt(stats.health * RoleConstants.ASSASSIN_HEALTH_MULTIPLIER);
                    adjustedStats.defense = Mathf.RoundToInt(stats.defense * RoleConstants.ASSASSIN_DEFENSE_MULTIPLIER);
                    break;

                case MonsterRole.Balanced:
                    adjustedStats.health = Mathf.RoundToInt(stats.health * RoleConstants.BALANCED_STAT_MULTIPLIER);
                    adjustedStats.attack = Mathf.RoundToInt(stats.attack * RoleConstants.BALANCED_STAT_MULTIPLIER);
                    adjustedStats.defense = Mathf.RoundToInt(stats.defense * RoleConstants.BALANCED_STAT_MULTIPLIER);
                    break;
            }

            return adjustedStats;
        }

        public static string GetRoleDescription(MonsterRole role)
        {
            return role switch
            {
                MonsterRole.Tank => "High HP and Defense. Absorbs damage for the team.",
                MonsterRole.DPS => "High Attack and Critical Rate. Primary damage dealer.",
                MonsterRole.Support => "Buffs allies and debuffs enemies. High accuracy.",
                MonsterRole.Healer => "Restores HP and provides protection. High energy.",
                MonsterRole.Assassin => "Very fast with high critical chance. Low defense.",
                MonsterRole.Balanced => "Well-rounded stats. Adaptable to many situations.",
                _ => "Unknown role"
            };
        }
    }
}

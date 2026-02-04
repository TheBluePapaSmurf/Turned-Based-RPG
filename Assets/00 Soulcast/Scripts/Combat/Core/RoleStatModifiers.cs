using System;
using UnityEngine;

namespace Soulcast.Combat
{
    [Serializable]
    public struct RoleStatModifiers
    {
        [Header("Core Stats Multipliers")]
        [Range(0.5f, 2.0f)] public float healthMultiplier;
        [Range(0.5f, 2.0f)] public float attackMultiplier;
        [Range(0.5f, 2.0f)] public float defenseMultiplier;
        [Range(0.5f, 2.0f)] public float speedMultiplier;

        [Header("Secondary Stats Bonuses")]
        [Range(-20, 20)] public int criticalRateBonus;
        [Range(-50, 50)] public int criticalDamageBonus;
        [Range(-20, 20)] public int accuracyBonus;
        [Range(-20, 20)] public int resistanceBonus;

        public static RoleStatModifiers Default => new RoleStatModifiers
        {
            healthMultiplier = 1f,
            attackMultiplier = 1f,
            defenseMultiplier = 1f,
            speedMultiplier = 1f,
            criticalRateBonus = 0,
            criticalDamageBonus = 0,
            accuracyBonus = 0,
            resistanceBonus = 0
        };

        public static RoleStatModifiers GetModifiersForRole(MonsterRole role)
        {
            return role switch
            {
                MonsterRole.Attacker => new RoleStatModifiers
                {
                    healthMultiplier = 0.85f,
                    attackMultiplier = 1.3f,
                    defenseMultiplier = 0.8f,
                    speedMultiplier = 1.1f,
                    criticalRateBonus = 10,
                    criticalDamageBonus = 20,
                    accuracyBonus = 5,
                    resistanceBonus = 0
                },

                MonsterRole.Defender => new RoleStatModifiers
                {
                    healthMultiplier = 1.3f,
                    attackMultiplier = 0.7f,
                    defenseMultiplier = 1.3f,
                    speedMultiplier = 0.8f,
                    criticalRateBonus = -5,
                    criticalDamageBonus = 0,
                    accuracyBonus = 0,
                    resistanceBonus = 15
                },

                MonsterRole.Support => new RoleStatModifiers
                {
                    healthMultiplier = 1.0f,
                    attackMultiplier = 0.9f,
                    defenseMultiplier = 1.0f,
                    speedMultiplier = 1.15f,
                    criticalRateBonus = 0,
                    criticalDamageBonus = 0,
                    accuracyBonus = 10,
                    resistanceBonus = 5
                },

                MonsterRole.Healer => new RoleStatModifiers
                {
                    healthMultiplier = 1.1f,
                    attackMultiplier = 0.75f,
                    defenseMultiplier = 1.1f,
                    speedMultiplier = 1.05f,
                    criticalRateBonus = 0,
                    criticalDamageBonus = 0,
                    accuracyBonus = 5,
                    resistanceBonus = 10
                },

                MonsterRole.Debuffer => new RoleStatModifiers
                {
                    healthMultiplier = 0.95f,
                    attackMultiplier = 1.0f,
                    defenseMultiplier = 0.9f,
                    speedMultiplier = 1.1f,
                    criticalRateBonus = 5,
                    criticalDamageBonus = 0,
                    accuracyBonus = 15,
                    resistanceBonus = 0
                },

                MonsterRole.Buffer => new RoleStatModifiers
                {
                    healthMultiplier = 1.05f,
                    attackMultiplier = 0.85f,
                    defenseMultiplier = 1.05f,
                    speedMultiplier = 1.1f,
                    criticalRateBonus = 0,
                    criticalDamageBonus = 0,
                    accuracyBonus = 5,
                    resistanceBonus = 5
                },

                MonsterRole.Hybrid => new RoleStatModifiers
                {
                    healthMultiplier = 1.0f,
                    attackMultiplier = 1.0f,
                    defenseMultiplier = 1.0f,
                    speedMultiplier = 1.0f,
                    criticalRateBonus = 5,
                    criticalDamageBonus = 10,
                    accuracyBonus = 0,
                    resistanceBonus = 0
                },

                MonsterRole.HP => new RoleStatModifiers
                {
                    healthMultiplier = 1.45f,
                    attackMultiplier = 0.8f,
                    defenseMultiplier = 1.1f,
                    speedMultiplier = 0.75f,
                    criticalRateBonus = -10,
                    criticalDamageBonus = 0,
                    accuracyBonus = 0,
                    resistanceBonus = 20
                },

                MonsterRole.Assassin => new RoleStatModifiers
                {
                    healthMultiplier = 0.7f,
                    attackMultiplier = 1.4f,
                    defenseMultiplier = 0.7f,
                    speedMultiplier = 1.3f,
                    criticalRateBonus = 20,
                    criticalDamageBonus = 40,
                    accuracyBonus = 10,
                    resistanceBonus = -5
                },

                _ => Default
            };
        }

        public BaseStats ApplyToStats(BaseStats baseStats)
        {
            return new BaseStats(
                Mathf.RoundToInt(baseStats.healthPoints * healthMultiplier),
                Mathf.RoundToInt(baseStats.attack * attackMultiplier),
                Mathf.RoundToInt(baseStats.defense * defenseMultiplier),
                Mathf.RoundToInt(baseStats.speed * speedMultiplier),
                Mathf.Clamp(baseStats.criticalRate + criticalRateBonus, 
                    GameConstants.Stats.MinCriticalRate, 
                    GameConstants.Stats.MaxCriticalRate),
                Mathf.Clamp(baseStats.criticalDamage + criticalDamageBonus, 
                    GameConstants.Stats.MinCriticalDamage, 
                    GameConstants.Stats.MaxCriticalDamage),
                Mathf.Clamp(baseStats.accuracy + accuracyBonus, 
                    GameConstants.Stats.MinAccuracy, 
                    GameConstants.Stats.MaxAccuracy),
                Mathf.Clamp(baseStats.resistance + resistanceBonus, 
                    GameConstants.Stats.MinResistance, 
                    GameConstants.Stats.MaxResistance)
            );
        }
    }
}

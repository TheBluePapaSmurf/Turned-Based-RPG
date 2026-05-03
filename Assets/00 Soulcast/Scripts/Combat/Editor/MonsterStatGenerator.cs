using UnityEngine;
using Soulcast.Combat.Data;

namespace Soulcast.Combat
{
    public static class MonsterStatGenerator
    {
        private static readonly BaseStats BaselineStats1Star = new BaseStats(
            hp: 800,
            atk: 100,
            def: 80,
            spd: 90,
            critRate: 15,
            critDmg: 50,
            acc: 15,
            res: 15
        );

        public static BaseStats GenerateStatsForRole(MonsterRole role, int baseStars)
        {
            baseStars = Mathf.Clamp(baseStars, MonsterEvolutionConfig.MinDefaultRarity, MonsterEvolutionConfig.MaxDefaultRarity);
            BaseStats baseRoleStats = GenerateBaseStatsForRole(role);
            float rarityMultiplier = MonsterEvolutionConfig.Default.GetDefaultRarityMultiplier(baseStars);

            return new BaseStats(
                Mathf.RoundToInt(baseRoleStats.healthPoints * rarityMultiplier),
                Mathf.RoundToInt(baseRoleStats.attack * rarityMultiplier),
                Mathf.RoundToInt(baseRoleStats.defense * rarityMultiplier),
                Mathf.RoundToInt(baseRoleStats.speed * rarityMultiplier),
                baseRoleStats.criticalRate,
                baseRoleStats.criticalDamage,
                baseRoleStats.accuracy,
                baseRoleStats.resistance
            );
        }

        public static BaseStats GenerateBaseStatsForRole(MonsterRole role)
        {
            RoleStatModifiers roleModifiers = RoleStatModifiers.GetModifiersForRole(role);
            return roleModifiers.ApplyToStats(BaselineStats1Star);
        }

        public static string GetStatsPreview(MonsterRole role, int baseStars)
        {
            BaseStats stats = GenerateStatsForRole(role, baseStars);
            return $"HP: {stats.healthPoints} | ATK: {stats.attack} | DEF: {stats.defense} | SPD: {stats.speed}\n" +
                   $"Crit Rate: {stats.criticalRate}% | Crit Dmg: {stats.criticalDamage}% | Acc: {stats.accuracy}% | Res: {stats.resistance}%";
        }

        public static BaseStats GetDefaultStats()
        {
            return BaselineStats1Star;
        }
    }
}

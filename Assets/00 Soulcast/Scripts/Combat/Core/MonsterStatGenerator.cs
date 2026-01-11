using UnityEngine;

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

        private const float StarScalingFactor = 1.15f;

        public static BaseStats GenerateStatsForRole(MonsterRole role, int baseStars)
        {
            baseStars = Mathf.Clamp(baseStars, GameConstants.Stars.MinStars, GameConstants.Stars.MaxStars);

            float starMultiplier = Mathf.Pow(StarScalingFactor, baseStars - 1);
            
            BaseStats scaledStats = new BaseStats(
                Mathf.RoundToInt(BaselineStats1Star.healthPoints * starMultiplier),
                Mathf.RoundToInt(BaselineStats1Star.attack * starMultiplier),
                Mathf.RoundToInt(BaselineStats1Star.defense * starMultiplier),
                Mathf.RoundToInt(BaselineStats1Star.speed * starMultiplier),
                BaselineStats1Star.criticalRate,
                BaselineStats1Star.criticalDamage,
                BaselineStats1Star.accuracy,
                BaselineStats1Star.resistance
            );

            RoleStatModifiers roleModifiers = RoleStatModifiers.GetModifiersForRole(role);
            BaseStats finalStats = roleModifiers.ApplyToStats(scaledStats);

            return finalStats;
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

using Soulcast.Combat.Data;
using System;

namespace Soulcast.Combat
{
    [Serializable]
    public struct RuneSetBonusData
    {
        public BaseStats statBonus;
        public RuneSetEffectType effectType;
        public float effectValue;

        public RuneSetBonusData(BaseStats statBonus, RuneSetEffectType effectType = RuneSetEffectType.None, float effectValue = 0f)
        {
            this.statBonus = statBonus;
            this.effectType = effectType;
            this.effectValue = effectValue;
        }
    }

    public enum RuneSetEffectType
    {
        None,
        Lifesteal,
        ExtraTurn,
        AttackBarBonus,
        ImmunityOnBattleStart,
        ShieldOnBattleStart,
        Counterattack,
        StunOnHit,
        DestroyMaxHP
    }

    public static class RuneSetBonus
    {
        public static RuneSetBonusData GetSetBonus(RuneSetType setType)
        {
            return setType switch
            {
                RuneSetType.Energy => new RuneSetBonusData(
                    new BaseStats(0, 0, 0, 0), 
                    RuneSetEffectType.None, 
                    GameConstants.Runes.EnergySetHPBonus),

                RuneSetType.Guard => new RuneSetBonusData(
                    new BaseStats(0, 0, 0, 0), 
                    RuneSetEffectType.None, 
                    GameConstants.Runes.GuardSetDefenseBonus),

                RuneSetType.Swift => new RuneSetBonusData(
                    new BaseStats(0, 0, 0, 0), 
                    RuneSetEffectType.None, 
                    GameConstants.Runes.SwiftSetSpeedBonus),

                RuneSetType.Blade => new RuneSetBonusData(
                    new BaseStats(0, 0, 0, 0, (int)GameConstants.Runes.BladeSetCritRateBonus, 0, 0, 0)),

                RuneSetType.Rage => new RuneSetBonusData(
                    new BaseStats(0, 0, 0, 0, 0, (int)GameConstants.Runes.RageSetCritDamageBonus, 0, 0)),

                RuneSetType.Focus => new RuneSetBonusData(
                    new BaseStats(0, 0, 0, 0, 0, 0, (int)GameConstants.Runes.FocusSetAccuracyBonus, 0)),

                RuneSetType.Endure => new RuneSetBonusData(
                    new BaseStats(0, 0, 0, 0, 0, 0, 0, (int)GameConstants.Runes.EndureSetResistanceBonus)),

                RuneSetType.Fatal => new RuneSetBonusData(
                    new BaseStats(0, 0, 0, 0), 
                    RuneSetEffectType.None, 
                    GameConstants.Runes.FatalSetAttackBonus),

                RuneSetType.Vampire => new RuneSetBonusData(
                    new BaseStats(0, 0, 0, 0), 
                    RuneSetEffectType.Lifesteal, 
                    GameConstants.Runes.VampireSetLifesteal),

                RuneSetType.Violent => new RuneSetBonusData(
                    new BaseStats(0, 0, 0, 0), 
                    RuneSetEffectType.ExtraTurn, 
                    GameConstants.Runes.ViolentSetExtraTurnChance),

                RuneSetType.Nemesis => new RuneSetBonusData(
                    new BaseStats(0, 0, 0, 0), 
                    RuneSetEffectType.AttackBarBonus, 
                    GameConstants.Runes.NemesisSetAttackBarBonus),

                RuneSetType.Will => new RuneSetBonusData(
                    new BaseStats(0, 0, 0, 0), 
                    RuneSetEffectType.ImmunityOnBattleStart, 
                    GameConstants.Runes.WillSetImmunityTurns),

                RuneSetType.Shield => new RuneSetBonusData(
                    new BaseStats(0, 0, 0, 0), 
                    RuneSetEffectType.ShieldOnBattleStart, 
                    GameConstants.Runes.ShieldSetShieldPercent),

                RuneSetType.Revenge => new RuneSetBonusData(
                    new BaseStats(0, 0, 0, 0), 
                    RuneSetEffectType.Counterattack, 
                    GameConstants.Runes.RevengeSetCounterChance),

                RuneSetType.Despair => new RuneSetBonusData(
                    new BaseStats(0, 0, 0, 0), 
                    RuneSetEffectType.StunOnHit, 
                    GameConstants.Runes.DespairSetStunChance),

                RuneSetType.Destroy => new RuneSetBonusData(
                    new BaseStats(0, 0, 0, 0), 
                    RuneSetEffectType.DestroyMaxHP, 
                    GameConstants.Runes.DestroySetMaxHPReduction),

                RuneSetType.Fight => new RuneSetBonusData(
                    new BaseStats(0, 0, 0, 0), 
                    RuneSetEffectType.None, 
                    GameConstants.Runes.FightSetAttackBonus),

                RuneSetType.Determination => new RuneSetBonusData(
                    new BaseStats(0, 0, 0, 0), 
                    RuneSetEffectType.None, 
                    GameConstants.Runes.DeterminationSetDefenseBonus),

                RuneSetType.Enhance => new RuneSetBonusData(
                    new BaseStats(0, 0, 0, 0), 
                    RuneSetEffectType.None, 
                    GameConstants.Runes.EnhanceSetHPBonus),

                RuneSetType.Accuracy => new RuneSetBonusData(
                    new BaseStats(0, 0, 0, 0, 0, 0, (int)GameConstants.Runes.AccuracySetAccuracyBonus, 0)),

                RuneSetType.Tolerance => new RuneSetBonusData(
                    new BaseStats(0, 0, 0, 0, 0, 0, 0, (int)GameConstants.Runes.ToleranceSetResistanceBonus)),

                _ => new RuneSetBonusData(new BaseStats(0, 0, 0, 0))
            };
        }

        public static string GetSetBonusDescription(RuneSetType setType)
        {
            var bonus = GetSetBonus(setType);
            
            return setType switch
            {
                RuneSetType.Energy => $"+{GameConstants.Runes.EnergySetHPBonus}% HP",
                RuneSetType.Guard => $"+{GameConstants.Runes.GuardSetDefenseBonus}% DEF",
                RuneSetType.Swift => $"+{GameConstants.Runes.SwiftSetSpeedBonus}% SPD",
                RuneSetType.Blade => $"+{GameConstants.Runes.BladeSetCritRateBonus}% Crit Rate",
                RuneSetType.Rage => $"+{GameConstants.Runes.RageSetCritDamageBonus}% Crit Damage",
                RuneSetType.Focus => $"+{GameConstants.Runes.FocusSetAccuracyBonus}% Accuracy",
                RuneSetType.Endure => $"+{GameConstants.Runes.EndureSetResistanceBonus}% Resistance",
                RuneSetType.Fatal => $"+{GameConstants.Runes.FatalSetAttackBonus}% ATK",
                RuneSetType.Vampire => $"{GameConstants.Runes.VampireSetLifesteal}% Lifesteal on attacks",
                RuneSetType.Violent => $"{GameConstants.Runes.ViolentSetExtraTurnChance}% chance for extra turn",
                RuneSetType.Nemesis => $"+{GameConstants.Runes.NemesisSetAttackBarBonus}% ATK Bar when hit",
                RuneSetType.Will => $"Immunity for {GameConstants.Runes.WillSetImmunityTurns} turn at battle start",
                RuneSetType.Shield => $"{GameConstants.Runes.ShieldSetShieldPercent}% Max HP shield at battle start",
                RuneSetType.Revenge => $"{GameConstants.Runes.RevengeSetCounterChance}% chance to counterattack",
                RuneSetType.Despair => $"{GameConstants.Runes.DespairSetStunChance}% chance to stun for 1 turn",
                RuneSetType.Destroy => $"Destroy {GameConstants.Runes.DestroySetMaxHPReduction}% of enemy max HP on hit",
                RuneSetType.Fight => $"+{GameConstants.Runes.FightSetAttackBonus}% ATK",
                RuneSetType.Determination => $"+{GameConstants.Runes.DeterminationSetDefenseBonus}% DEF",
                RuneSetType.Enhance => $"+{GameConstants.Runes.EnhanceSetHPBonus}% HP",
                RuneSetType.Accuracy => $"+{GameConstants.Runes.AccuracySetAccuracyBonus}% Accuracy",
                RuneSetType.Tolerance => $"+{GameConstants.Runes.ToleranceSetResistanceBonus}% Resistance",
                _ => "No bonus"
            };
        }

        public static bool IsPercentageBonus(RuneSetType setType)
        {
            return setType switch
            {
                RuneSetType.Energy or RuneSetType.Guard or RuneSetType.Swift or
                RuneSetType.Fatal or RuneSetType.Fight or RuneSetType.Determination or
                RuneSetType.Enhance => true,
                _ => false
            };
        }
    }
}

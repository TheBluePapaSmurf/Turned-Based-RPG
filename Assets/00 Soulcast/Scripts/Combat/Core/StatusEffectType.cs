namespace Soulcast.Combat
{
    public enum StatusEffectType
    {
        None,

        Bleed,
        Blind,
        BrandOfDeath,
        Burn,
        ContinuousDamage,
        DecreaseAttackBar,
        DefenseBreak,
        Freeze,
        Oblivion,
        Poison,
        Provoke,
        Silence,
        Sleep,
        Slow,
        Stun,
        Weaken,

        AccuracyBuff,
        AttackBuff,
        Counterattack,
        CritDamageBuff,
        CritRateBuff,
        DefenseBuff,
        Endure,
        Immunity,
        IncreaseAttackBar,
        Invincibility,
        Reflect,
        Regeneration,
        Revive,
        Shield,
        SpeedBuff,
        Vampire,
        
        // Momentum status effects
        Status_1,
        Status_2,
        Status_3
    }

    public enum BuffCategory
    {
        OffensiveBuff,
        DefensiveBuff,
        UtilityBuff,
        HealOverTime,
        SpecialBuff
    }

    public enum DebuffCategory
    {
        DamageOverTime,
        StatReduction,
        CrowdControl,
        UtilityDebuff,
        SpecialDebuff
    }

    public static class StatusEffectExtensions
    {
        public static bool IsBuff(this StatusEffectType effect)
        {
            return effect switch
            {
                StatusEffectType.AccuracyBuff or
                StatusEffectType.AttackBuff or
                StatusEffectType.DefenseBuff or
                StatusEffectType.SpeedBuff or
                StatusEffectType.CritRateBuff or
                StatusEffectType.CritDamageBuff or
                StatusEffectType.Immunity or
                StatusEffectType.Shield or
                StatusEffectType.Invincibility or
                StatusEffectType.Counterattack or
                StatusEffectType.Reflect or
                StatusEffectType.Regeneration or
                StatusEffectType.Endure or
                StatusEffectType.Revive or
                StatusEffectType.IncreaseAttackBar or
                StatusEffectType.Status_1 or
                StatusEffectType.Status_2 or
                StatusEffectType.Status_3 => true,
                _ => false
            };
        }

        public static bool IsDebuff(this StatusEffectType effect)
        {
            return effect switch
            {
                StatusEffectType.Burn or
                StatusEffectType.Poison or
                StatusEffectType.Bleed or
                StatusEffectType.Freeze or
                StatusEffectType.Stun or
                StatusEffectType.Sleep or
                StatusEffectType.Silence or
                StatusEffectType.Blind or
                StatusEffectType.Slow or
                StatusEffectType.Weaken or
                StatusEffectType.DefenseBreak or
                StatusEffectType.Provoke or
                StatusEffectType.Oblivion or
                StatusEffectType.DecreaseAttackBar or
                StatusEffectType.ContinuousDamage or
                StatusEffectType.BrandOfDeath or
                StatusEffectType.Vampire => true,
                _ => false
            };
        }

        public static BuffCategory GetBuffCategory(this StatusEffectType effect)
        {
            return effect switch
            {
                StatusEffectType.AccuracyBuff or
                StatusEffectType.AttackBuff or
                StatusEffectType.CritRateBuff or
                StatusEffectType.CritDamageBuff => BuffCategory.OffensiveBuff,

                StatusEffectType.DefenseBuff or
                StatusEffectType.Shield or
                StatusEffectType.Invincibility or
                StatusEffectType.Endure => BuffCategory.DefensiveBuff,

                StatusEffectType.SpeedBuff or
                StatusEffectType.IncreaseAttackBar or
                StatusEffectType.Immunity => BuffCategory.UtilityBuff,

                StatusEffectType.Regeneration => BuffCategory.HealOverTime,

                StatusEffectType.Counterattack or
                StatusEffectType.Reflect or
                StatusEffectType.Revive => BuffCategory.SpecialBuff,

                _ => BuffCategory.UtilityBuff
            };
        }

        public static DebuffCategory GetDebuffCategory(this StatusEffectType effect)
        {
            return effect switch
            {
                StatusEffectType.Burn or
                StatusEffectType.Poison or
                StatusEffectType.Bleed or
                StatusEffectType.ContinuousDamage => DebuffCategory.DamageOverTime,

                StatusEffectType.Weaken or
                StatusEffectType.DefenseBreak or
                StatusEffectType.Slow or
                StatusEffectType.Blind => DebuffCategory.StatReduction,

                StatusEffectType.Stun or
                StatusEffectType.Freeze or
                StatusEffectType.Sleep or
                StatusEffectType.Silence => DebuffCategory.CrowdControl,

                StatusEffectType.DecreaseAttackBar or
                StatusEffectType.Provoke or
                StatusEffectType.Oblivion => DebuffCategory.UtilityDebuff,

                StatusEffectType.BrandOfDeath or
                StatusEffectType.Vampire => DebuffCategory.SpecialDebuff,

                _ => DebuffCategory.UtilityDebuff
            };
        }

        public static string GetDescription(this StatusEffectType effect)
        {
            return effect switch
            {
                StatusEffectType.Burn => "Deals fire damage over time",
                StatusEffectType.Poison => "Deals poison damage over time",
                StatusEffectType.Bleed => "Deals physical damage over time",
                StatusEffectType.Freeze => "Cannot act, takes increased damage",
                StatusEffectType.Stun => "Cannot act for duration",
                StatusEffectType.Sleep => "Cannot act until damaged",
                StatusEffectType.Silence => "Cannot use skills",
                StatusEffectType.Blind => "Reduced accuracy",
                StatusEffectType.Slow => "Reduced speed",
                StatusEffectType.Weaken => "Reduced attack power",
                StatusEffectType.DefenseBreak => "Reduced defense",
                StatusEffectType.Provoke => "Forces single-target attacks on caster",
                StatusEffectType.Oblivion => "Cannot receive buffs or heal",
                StatusEffectType.AccuracyBuff => "Increased accuracy",
                StatusEffectType.AttackBuff => "Increased attack power",
                StatusEffectType.DefenseBuff => "Increased defense",
                StatusEffectType.SpeedBuff => "Increased speed",
                StatusEffectType.CritRateBuff => "Increased critical rate",
                StatusEffectType.CritDamageBuff => "Increased critical damage",
                StatusEffectType.Immunity => "Cannot receive debuffs",
                StatusEffectType.Shield => "Absorbs incoming damage",
                StatusEffectType.Invincibility => "Cannot take damage",
                StatusEffectType.Counterattack => "Attacks back when hit",
                StatusEffectType.Reflect => "Reflects portion of damage back",
                StatusEffectType.Regeneration => "Restores HP over time",
                StatusEffectType.Endure => "Survives fatal damage once",
                StatusEffectType.Revive => "Automatically revives when defeated",
                StatusEffectType.IncreaseAttackBar => "Gains turn meter",
                StatusEffectType.DecreaseAttackBar => "Loses turn meter",
                StatusEffectType.ContinuousDamage => "Takes % max HP damage per turn",
                StatusEffectType.BrandOfDeath => "Takes massive damage when HP drops to 0",
                StatusEffectType.Vampire => "Caster steals HP on attacks",
                _ => "No effect"
            };
        }

        public static bool CanStack(this StatusEffectType effect)
        {
            return effect switch
            {
                StatusEffectType.Burn or
                StatusEffectType.Poison or
                StatusEffectType.Bleed or
                StatusEffectType.ContinuousDamage or
                StatusEffectType.AccuracyBuff or
                StatusEffectType.AttackBuff or
                StatusEffectType.DefenseBuff or
                StatusEffectType.SpeedBuff or
                StatusEffectType.CritRateBuff or
                StatusEffectType.CritDamageBuff => true,
                _ => false
            };
        }

        public static bool IsCrowdControl(this StatusEffectType effect)
        {
            return effect switch
            {
                StatusEffectType.Stun or
                StatusEffectType.Freeze or
                StatusEffectType.Sleep or
                StatusEffectType.Silence => true,
                _ => false
            };
        }

        public static bool RemovableByImmunity(this StatusEffectType effect)
        {
            return effect.IsDebuff();
        }

        public static bool IsDamageOverTime(this StatusEffectType effect)
        {
            return effect switch
            {
                StatusEffectType.Burn or
                StatusEffectType.Poison or
                StatusEffectType.Bleed or
                StatusEffectType.ContinuousDamage => true,
                _ => false
            };
        }
    }
}

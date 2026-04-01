using System.Collections.Generic;
using Soulcast.Combat.Data;
using Soulcast.Inventory;

namespace Soulcast.Combat.Utilities
{
    public static class SkillLevelUtility
    {
        public static int GetCurrentSkillLevel(SkillData skill)
        {
            if (skill == null || InventoryManager.Instance == null)
                return 1;

            return InventoryManager.Instance.GetSkillLevel(skill.SkillId);
        }

        public static List<SkillEffect> GetLeveledEffects(SkillData skill, ElementType elementType = ElementType.Neutral)
        {
            if (skill == null)
                return new List<SkillEffect>();

            int skillLevel = GetCurrentSkillLevel(skill);
            List<SkillEffect> baseEffects = skill.GetEffects(elementType);
            List<SkillEffect> leveledEffects = new List<SkillEffect>();

            foreach (var baseEffect in baseEffects)
            {
                SkillEffect leveledEffect = new SkillEffect
                {
                    effectType = baseEffect.effectType,
                    statusEffect = baseEffect.statusEffect,
                    scalingStat = baseEffect.scalingStat,
                    canStack = baseEffect.canStack,
                    maxStacks = baseEffect.maxStacks
                };

                leveledEffect.scalingMultiplier = skill.GetScalingMultiplierAtLevel(baseEffect.scalingMultiplier, skillLevel);
                leveledEffect.turnDuration = skill.GetTurnDurationAtLevel(baseEffect.turnDuration, skillLevel);
                leveledEffect.baseChance = skill.GetEffectChanceAtLevel(baseEffect.baseChance, skillLevel);

                leveledEffects.Add(leveledEffect);
            }

            return leveledEffects;
        }

        public static int GetLeveledCooldown(SkillData skill)
        {
            if (skill == null)
                return 0;

            int skillLevel = GetCurrentSkillLevel(skill);
            return skill.GetCooldownAtLevel(skillLevel);
        }

        public static string GetSkillStatsDescription(SkillData skill, ElementType elementType = ElementType.Neutral)
        {
            if (skill == null)
                return "";

            int skillLevel = GetCurrentSkillLevel(skill);
            string description = skill.GetDescription(elementType);
            
            description += $"\n\nLevel: {skillLevel}/{skill.GetMaxLevel()}";
            
            int cooldown = GetLeveledCooldown(skill);
            if (cooldown > 0)
            {
                description += $"\nCooldown: {cooldown} turn(s)";
            }

            List<SkillEffect> effects = GetLeveledEffects(skill, elementType);
            foreach (var effect in effects)
            {
                description += $"\n{effect.GetEffectDescription()}";
                
                if (effect.effectType == EffectType.Damage || effect.effectType == EffectType.Heal)
                {
                    description += $" (x{effect.scalingMultiplier:F2})";
                }
                
                if (effect.turnDuration > 0)
                {
                    description += $" - {effect.turnDuration} turn(s)";
                }
                
                if (effect.baseChance < 100)
                {
                    description += $" - {effect.baseChance}% chance";
                }
            }

            return description;
        }

        public static string GetUpgradePreviewDescription(SkillData skill)
        {
            if (skill == null)
                return "";

            int currentLevel = GetCurrentSkillLevel(skill);
            
            if (!skill.CanUpgrade(currentLevel))
            {
                return "Max level bereikt!";
            }

            string preview = "Bij volgende level:\n\n";

            if (skill.LevelBonus.scalingMultiplierIncrease > 0)
            {
                float currentBonus = skill.LevelBonus.scalingMultiplierIncrease * (currentLevel - 1) * 100f;
                float nextBonus = skill.LevelBonus.scalingMultiplierIncrease * currentLevel * 100f;
                preview += $"Damage/Healing: +{currentBonus:F0}% → +{nextBonus:F0}%\n";
            }

            if (skill.LevelBonus.cooldownReduction > 0)
            {
                int currentCooldown = skill.GetCooldownAtLevel(currentLevel);
                int nextCooldown = skill.GetCooldownAtLevel(currentLevel + 1);
                preview += $"Cooldown: {currentCooldown} → {nextCooldown} turn(s)\n";
            }

            if (skill.LevelBonus.turnDurationIncrease > 0)
            {
                int currentBonus = skill.LevelBonus.turnDurationIncrease * (currentLevel - 1);
                int nextBonus = skill.LevelBonus.turnDurationIncrease * currentLevel;
                preview += $"Duration Bonus: +{currentBonus} → +{nextBonus} turn(s)\n";
            }

            if (skill.LevelBonus.effectChanceIncrease > 0)
            {
                int currentBonus = skill.LevelBonus.effectChanceIncrease * (currentLevel - 1);
                int nextBonus = skill.LevelBonus.effectChanceIncrease * currentLevel;
                preview += $"Effect Chance: +{currentBonus}% → +{nextBonus}%\n";
            }

            int upgradeCost = skill.GetUpgradeCost(currentLevel);
            preview += $"\nCost: {upgradeCost} soul fragments";

            return preview;
        }
    }
}

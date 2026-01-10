using System.Collections.Generic;
using System.Linq;
using Soulcast.Combat.Data;
using Soulcast.Combat.Systems;
using UnityEngine;

namespace Soulcast.Combat.Monsters
{
    public class MonsterInstance
    {
        private MonsterData monsterData;
        private int currentLevel;
        private int currentStars;
        private int currentExperience;
        private RuneData[] equippedRunes;
        private MonsterStats stats;
        private bool isLocked;
        private List<StatusEffect> activeStatusEffects;

        public MonsterData MonsterData => monsterData;
        public int CurrentLevel => currentLevel;
        public int CurrentStars => currentStars;
        public int CurrentExperience => currentExperience;
        public RuneData[] EquippedRunes => equippedRunes;
        public MonsterStats Stats => stats;
        public bool IsLocked => isLocked;
        public string MonsterId => monsterData.MonsterId;
        public string MonsterName => monsterData.MonsterName;
        public ElementType Element => monsterData.Element?.ElementType ?? ElementType.Neutral;
        public MonsterRole Role => monsterData.Role;
        public IReadOnlyList<StatusEffect> ActiveStatusEffects => activeStatusEffects.AsReadOnly();

        public MonsterInstance(MonsterData data, int level = 1, int stars = -1)
        {
            monsterData = data;
            currentLevel = Mathf.Max(1, level);
            currentStars = stars < 0 ? data.BaseStars : Mathf.Clamp(stars, data.BaseStars, 6);
            currentExperience = 0;
            equippedRunes = new RuneData[6];
            isLocked = false;
            activeStatusEffects = new List<StatusEffect>();

            RecalculateStats();
        }

        public void RecalculateStats()
        {
            var calculatedStats = StatsCalculator.CalculateFinalStats(
                monsterData,
                currentLevel,
                currentStars,
                equippedRunes
            );

            if (stats == null)
            {
                stats = new MonsterStats(calculatedStats, monsterData.MaxEnergy);
            }
            else
            {
                stats.UpdateStats(calculatedStats);
            }
        }

        public bool CanLevelUp()
        {
            return currentLevel < GetMaxLevel();
        }

        public void LevelUp()
        {
            if (CanLevelUp())
            {
                currentLevel++;
                currentExperience = 0;
                RecalculateStats();
            }
        }

        public bool CanUpgradeStars()
        {
            return currentStars < GameConstants.Stars.MaxStars;
        }

        public void UpgradeStars()
        {
            if (CanUpgradeStars())
            {
                currentStars++;
                RecalculateStats();
            }
        }

        public void GainExperience(int amount)
        {
            currentExperience += amount;

            while (currentExperience >= GetExperienceRequired() && CanLevelUp())
            {
                currentExperience -= GetExperienceRequired();
                LevelUp();
            }
        }

        public int GetExperienceRequired()
        {
            return GameConstants.Leveling.GetExperienceRequired(currentLevel);
        }

        public int GetMaxLevel()
        {
            return GameConstants.Leveling.GetMaxLevel(currentStars);
        }

        public bool EquipRune(RuneData rune)
        {
            if (rune == null) return false;

            int slotIndex = (int)rune.Slot - 1;

            if (slotIndex < 0 || slotIndex >= GameConstants.Runes.TotalRuneSlots)
                return false;

            equippedRunes[slotIndex] = rune;
            RecalculateStats();
            return true;
        }

        public bool UnequipRune(RuneSlot slot)
        {
            int slotIndex = (int)slot - 1;

            if (slotIndex < 0 || slotIndex >= GameConstants.Runes.TotalRuneSlots)
                return false;

            if (equippedRunes[slotIndex] == null)
                return false;

            equippedRunes[slotIndex] = null;
            RecalculateStats();
            return true;
        }

        public RuneData GetEquippedRune(RuneSlot slot)
        {
            int slotIndex = (int)slot - 1;
            return (slotIndex >= 0 && slotIndex < GameConstants.Runes.TotalRuneSlots) ? equippedRunes[slotIndex] : null;
        }

        public Dictionary<RuneSetType, int> GetRuneSetCounts()
        {
            var setCounts = new Dictionary<RuneSetType, int>();

            foreach (var rune in equippedRunes)
            {
                if (rune != null && rune.SetType != RuneSetType.None)
                {
                    if (!setCounts.ContainsKey(rune.SetType))
                        setCounts[rune.SetType] = 0;

                    setCounts[rune.SetType]++;
                }
            }

            return setCounts;
        }

        public List<RuneSetType> GetActiveSetBonuses()
        {
            var activeSets = new List<RuneSetType>();
            var setCounts = GetRuneSetCounts();

            foreach (var pair in setCounts)
            {
                int required = GetSetBonusRequirement(pair.Key);
                if (pair.Value >= required && required > 0)
                {
                    activeSets.Add(pair.Key);
                }
            }

            return activeSets;
        }

        private int GetSetBonusRequirement(RuneSetType setType)
        {
            return setType switch
            {
                RuneSetType.Energy or RuneSetType.Guard or RuneSetType.Swift or
                RuneSetType.Blade or RuneSetType.Rage or RuneSetType.Focus or
                RuneSetType.Endure or RuneSetType.Fatal or RuneSetType.Vampire or
                RuneSetType.Violent or RuneSetType.Nemesis or RuneSetType.Will or
                RuneSetType.Shield or RuneSetType.Revenge or RuneSetType.Despair or
                RuneSetType.Destroy => GameConstants.Runes.Set4PieceRequirement,

                RuneSetType.Fight or RuneSetType.Determination or
                RuneSetType.Enhance or RuneSetType.Accuracy or RuneSetType.Tolerance => GameConstants.Runes.Set2PieceRequirement,

                _ => 0
            };
        }

        public void SetLocked(bool locked)
        {
            isLocked = locked;
        }

        public void ResetHealth()
        {
            stats.FullHeal();
        }

        public bool ApplyStatusEffect(StatusEffectType effectType, int duration, float value, MonsterInstance caster = null)
        {
            if (HasImmunity() && effectType.IsDebuff())
            {
                return false;
            }

            if (HasStatusEffect(StatusEffectType.Oblivion) && effectType.IsBuff())
            {
                return false;
            }

            var existingEffect = activeStatusEffects.FirstOrDefault(e => e.Type == effectType);
            
            if (existingEffect != null)
            {
                if (effectType.CanStack())
                {
                    existingEffect.TryStack();
                }
                else
                {
                    existingEffect.RefreshDuration(duration);
                }
            }
            else
            {
                activeStatusEffects.Add(new StatusEffect(effectType, duration, value, caster));
            }

            return true;
        }

        public bool RemoveStatusEffect(StatusEffectType effectType)
        {
            var effect = activeStatusEffects.FirstOrDefault(e => e.Type == effectType);
            if (effect != null)
            {
                activeStatusEffects.Remove(effect);
                return true;
            }
            return false;
        }

        public void ClearAllStatusEffects()
        {
            activeStatusEffects.Clear();
        }

        public void ClearAllDebuffs()
        {
            activeStatusEffects.RemoveAll(e => e.Type.IsDebuff());
        }

        public void ClearAllBuffs()
        {
            activeStatusEffects.RemoveAll(e => e.Type.IsBuff());
        }

        public bool HasStatusEffect(StatusEffectType effectType)
        {
            return activeStatusEffects.Any(e => e.Type == effectType && e.IsActive);
        }

        public bool HasImmunity()
        {
            return activeStatusEffects.Any(e => e.ProvidesImmunity() && e.IsActive);
        }

        public bool CanAct()
        {
            return !activeStatusEffects.Any(e => e.PreventsAction() && e.IsActive);
        }

        public bool CanUseSkill()
        {
            return !activeStatusEffects.Any(e => e.PreventsSkillUse() && e.IsActive);
        }

        public bool CanReceiveHealing()
        {
            return !activeStatusEffects.Any(e => e.PreventsHealing() && e.IsActive);
        }

        public bool CanReceiveBuffs()
        {
            return !activeStatusEffects.Any(e => e.PreventsBuffs() && e.IsActive);
        }

        public void ProcessStatusEffects()
        {
            for (int i = activeStatusEffects.Count - 1; i >= 0; i--)
            {
                var effect = activeStatusEffects[i];
                
                effect.ApplyEffect(stats);
                
                effect.DecrementDuration();
                
                if (!effect.IsActive)
                {
                    activeStatusEffects.RemoveAt(i);
                }
            }
        }

        public BaseStats GetTotalStatModifiers()
        {
            var totalModifier = new BaseStats(0, 0, 0, 0);
            
            foreach (var effect in activeStatusEffects.Where(e => e.IsActive))
            {
                totalModifier += effect.GetStatModifier();
            }
            
            return totalModifier;
        }

        public int GetStatusEffectCount(StatusEffectType effectType)
        {
            var effect = activeStatusEffects.FirstOrDefault(e => e.Type == effectType && e.IsActive);
            return effect?.StackCount ?? 0;
        }

        public void ResetEnergy()
        {
            stats.ResetEnergy(monsterData.MaxEnergy);
        }
    }
}

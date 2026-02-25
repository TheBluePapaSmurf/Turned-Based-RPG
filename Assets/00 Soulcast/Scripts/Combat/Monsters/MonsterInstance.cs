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
        private StatusEffectManager statusEffectManager;
        private string instanceId;
        private bool isEnemy;
        private int chapterId;
        private bool isPlayerCharacter;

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
        public StatusEffectManager StatusEffects => statusEffectManager;
        public IReadOnlyList<StatusEffect> ActiveStatusEffects => statusEffectManager.ActiveEffects;
        public string InstanceId => instanceId;
        public Sprite Icon => monsterData.Portrait;
        public bool IsEnemy => isEnemy;
        public int ChapterId => chapterId;
        public bool IsPlayerCharacter => isPlayerCharacter;

        public MonsterInstance(MonsterData data, int level = 1, int stars = -1, bool isEnemy = false, int chapterId = 0, string existingInstanceId = null, bool isPlayerCharacter = false)
        {
            monsterData = data;
            currentLevel = Mathf.Max(1, level);
            currentStars = stars < 0 ? data.BaseStars : Mathf.Clamp(stars, data.BaseStars, 6);
            currentExperience = 0;
            equippedRunes = new RuneData[6];
            isLocked = false;
            statusEffectManager = new StatusEffectManager(this);
            instanceId = string.IsNullOrEmpty(existingInstanceId) ? System.Guid.NewGuid().ToString() : existingInstanceId;
            this.isEnemy = isEnemy;
            this.chapterId = chapterId;
            this.isPlayerCharacter = isPlayerCharacter;

            RecalculateStats();
        }
        
        public void SetPlayerCharacter(bool value)
        {
            isPlayerCharacter = value;
        }

        public void RecalculateStats()
        {
            var calculatedStats = StatsCalculator.CalculateFinalStats(
                monsterData,
                currentLevel,
                currentStars,
                equippedRunes,
                isEnemy,
                chapterId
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

        public BaseStats GetBaseStatsWithoutRunes()
        {
            return StatsCalculator.CalculateFinalStats(
                monsterData,
                currentLevel,
                currentStars,
                null,
                isEnemy,
                chapterId
            );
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
            Debug.Log($"[MonsterInstance] {MonsterName} GainExperience called with {amount} XP");
            Debug.Log($"[MonsterInstance] BEFORE: currentExperience = {currentExperience}, currentLevel = {currentLevel}");
            
            currentExperience += amount;
            Debug.Log($"[MonsterInstance] AFTER adding XP: currentExperience = {currentExperience}");

            while (currentExperience >= GetExperienceRequired() && CanLevelUp())
            {
                int requiredXP = GetExperienceRequired();
                Debug.Log($"[MonsterInstance] Level up check: {currentExperience} >= {requiredXP}, CanLevelUp = {CanLevelUp()}");
                
                currentExperience -= requiredXP;
                Debug.Log($"[MonsterInstance] Subtracting {requiredXP} XP, new currentExperience = {currentExperience}");
                
                LevelUp();
                Debug.Log($"[MonsterInstance] After LevelUp: currentLevel = {currentLevel}, currentExperience = {currentExperience}");
            }
            
            Debug.Log($"[MonsterInstance] FINAL: {MonsterName} - Level {currentLevel}, XP {currentExperience}/{GetExperienceRequired()}");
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

        public bool ApplyStatusEffect(StatusEffectType effectType, int duration, float value, MonsterInstance caster = null, int maxStacks = 1)
        {
            return statusEffectManager.AddStatusEffect(effectType, duration, value, caster, maxStacks);
        }

        public bool RemoveStatusEffect(StatusEffectType effectType)
        {
            statusEffectManager.RemoveStatusEffect(effectType);
            return true;
        }

        public void ClearAllStatusEffects()
        {
            statusEffectManager.ClearAllEffects();
        }

        public void ClearAllDebuffs()
        {
            statusEffectManager.ClearDebuffs();
        }

        public void ClearAllBuffs()
        {
            statusEffectManager.ClearBuffs();
        }

        public void RemoveRandomDebuffs(int count)
        {
            statusEffectManager.RemoveRandomDebuffs(count);
        }

        public bool HasStatusEffect(StatusEffectType effectType)
        {
            return statusEffectManager.HasEffect(effectType);
        }

        public MonsterInstance GetProvoker()
        {
            var provokeEffect = statusEffectManager.GetEffect(StatusEffectType.Provoke);
            return provokeEffect?.Caster;
        }

        public bool IsImmune(StatusEffectType effectType)
        {
            return statusEffectManager.IsImmune();
        }

        public bool HasImmunity()
        {
            return statusEffectManager.IsImmune();
        }

        public bool CanAct()
        {
            return statusEffectManager.CanAct();
        }

        public bool CanUseSkill()
        {
            return statusEffectManager.CanUseSkills();
        }

        public bool CanReceiveHealing()
        {
            return statusEffectManager.CanReceiveHealing();
        }

        public bool CanReceiveBuffs()
        {
            return statusEffectManager.CanReceiveBuffs();
        }

        public void ProcessStatusEffects()
        {
            statusEffectManager.UpdateEffects();
            RecalculateStats();
        }

        public void ProcessCrowdControlEffects()
        {
            statusEffectManager.UpdateCrowdControlEffects();
            RecalculateStats();
        }

        public BaseStats GetTotalStatModifiers()
        {
            return statusEffectManager.CalculateStatModifiers();
        }

        public int GetStatusEffectCount(StatusEffectType effectType)
        {
            var effect = statusEffectManager.GetEffect(effectType);
            return effect?.StackCount ?? 0;
        }

        public List<RuneSetType> GetActiveRuneSets()
        {
            return StatsCalculator.GetActiveRuneSets(equippedRunes);
        }

        public Dictionary<RuneSetType, RuneSetEffectType> GetActiveRuneSetEffects()
        {
            return StatsCalculator.GetActiveRuneSetEffects(equippedRunes);
        }

        public bool HasRuneSetActive(RuneSetType setType)
        {
            return GetActiveRuneSets().Contains(setType);
        }

        public void ResetEnergy()
        {
            stats.ResetEnergy(monsterData.MaxEnergy);
        }
    }
}

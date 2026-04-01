using System;
using UnityEngine;
using Soulcast.Combat.Data;
using Soulcast.Inventory;

namespace Soulcast.Combat.Systems
{
    public class SkillUpgradeManager : MonoBehaviour
    {
        private static SkillUpgradeManager instance;
        public static SkillUpgradeManager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindFirstObjectByType<SkillUpgradeManager>();
                    if (instance == null)
                    {
                        GameObject managerObject = new GameObject("SkillUpgradeManager");
                        instance = managerObject.AddComponent<SkillUpgradeManager>();
                    }
                }
                return instance;
            }
        }

        public static event Action<SkillData, int> OnSkillUpgraded;
        public static event Action<SkillData, string> OnSkillUpgradeFailed;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public bool UpgradeSkill(SkillData skill)
        {
            if (skill == null)
            {
                Debug.LogError("[SkillUpgradeManager] Skill is null.");
                OnSkillUpgradeFailed?.Invoke(null, "Geen skill geselecteerd.");
                return false;
            }

            if (InventoryManager.Instance == null)
            {
                Debug.LogError("[SkillUpgradeManager] InventoryManager niet gevonden.");
                OnSkillUpgradeFailed?.Invoke(skill, "Systeem niet beschikbaar.");
                return false;
            }

            if (string.IsNullOrEmpty(skill.OwnerMonsterId))
            {
                string error = $"Skill '{skill.SkillName}' heeft geen eigenaar ingesteld.";
                Debug.LogError($"[SkillUpgradeManager] {error}");
                OnSkillUpgradeFailed?.Invoke(skill, error);
                return false;
            }

            int currentLevel = GetSkillLevel(skill);
            
            if (!skill.CanUpgrade(currentLevel))
            {
                string error = $"'{skill.SkillName}' is al op maximum level ({skill.GetMaxLevel()}).";
                Debug.LogWarning($"[SkillUpgradeManager] {error}");
                OnSkillUpgradeFailed?.Invoke(skill, error);
                return false;
            }

            int upgradeCost = skill.GetUpgradeCost(currentLevel);
            int availableFragments = InventoryManager.Instance.GetSoulFragments(skill.OwnerMonsterId);

            if (availableFragments < upgradeCost)
            {
                MonsterData ownerMonster = InventoryManager.Instance.MonsterDatabase?.GetMonsterById(skill.OwnerMonsterId);
                string monsterName = ownerMonster?.MonsterName ?? "dit monster";
                string error = $"Niet genoeg soul fragments. Nodig: {upgradeCost}x {monsterName}, Beschikbaar: {availableFragments}";
                
                Debug.LogWarning($"[SkillUpgradeManager] {error}");
                OnSkillUpgradeFailed?.Invoke(skill, error);
                return false;
            }

            if (InventoryManager.Instance.UpgradeSkill(skill))
            {
                int newLevel = currentLevel + 1;
                Debug.Log($"[SkillUpgradeManager] '{skill.SkillName}' succesvol upgraded naar level {newLevel}!");
                OnSkillUpgraded?.Invoke(skill, newLevel);
                return true;
            }

            OnSkillUpgradeFailed?.Invoke(skill, "Upgrade mislukt.");
            return false;
        }

        public bool CanUpgradeSkill(SkillData skill)
        {
            if (skill == null || InventoryManager.Instance == null)
                return false;

            return InventoryManager.Instance.CanUpgradeSkill(skill);
        }

        public int GetSkillLevel(SkillData skill)
        {
            if (skill == null || InventoryManager.Instance == null)
                return 1;

            return InventoryManager.Instance.GetSkillLevel(skill.SkillId);
        }

        public SkillUpgradeInfo GetUpgradeInfo(SkillData skill)
        {
            if (skill == null || InventoryManager.Instance == null)
            {
                return new SkillUpgradeInfo
                {
                    skill = skill,
                    currentLevel = 1,
                    maxLevel = 1,
                    upgradeCost = 0,
                    availableFragments = 0,
                    canUpgrade = false,
                    ownerMonsterName = "Unknown"
                };
            }

            var info = InventoryManager.Instance.GetSkillUpgradeInfo(skill);
            MonsterData ownerMonster = InventoryManager.Instance.MonsterDatabase?.GetMonsterById(skill.OwnerMonsterId);

            return new SkillUpgradeInfo
            {
                skill = skill,
                currentLevel = info.currentLevel,
                maxLevel = info.maxLevel,
                upgradeCost = info.upgradeCost,
                availableFragments = info.availableFragments,
                canUpgrade = info.canUpgrade,
                ownerMonsterName = ownerMonster?.MonsterName ?? "Unknown"
            };
        }

        public string GetSkillLevelDescription(SkillData skill, int skillLevel)
        {
            if (skill == null)
                return "";

            string description = $"Level {skillLevel}/{skill.GetMaxLevel()}\n\n";

            if (skill.LevelBonus.scalingMultiplierIncrease > 0)
            {
                float bonusPercent = skill.LevelBonus.scalingMultiplierIncrease * (skillLevel - 1) * 100f;
                description += $"Damage/Healing: +{bonusPercent:F0}%\n";
            }

            if (skill.LevelBonus.cooldownReduction > 0)
            {
                int baseCooldown = skill.CooldownTurns;
                int currentCooldown = skill.GetCooldownAtLevel(skillLevel);
                int reduction = baseCooldown - currentCooldown;
                description += $"Cooldown: {currentCooldown} turn(s) (-{reduction})\n";
            }

            if (skill.LevelBonus.turnDurationIncrease > 0)
            {
                int bonusTurns = skill.LevelBonus.turnDurationIncrease * (skillLevel - 1);
                description += $"Duration: +{bonusTurns} turn(s)\n";
            }

            if (skill.LevelBonus.effectChanceIncrease > 0)
            {
                int bonusChance = skill.LevelBonus.effectChanceIncrease * (skillLevel - 1);
                description += $"Effect Chance: +{bonusChance}%\n";
            }

            return description;
        }

        private void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
            }
        }
    }

    [Serializable]
    public struct SkillUpgradeInfo
    {
        public SkillData skill;
        public int currentLevel;
        public int maxLevel;
        public int upgradeCost;
        public int availableFragments;
        public bool canUpgrade;
        public string ownerMonsterName;
    }
}

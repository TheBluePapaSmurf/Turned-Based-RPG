using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using Soulcast.Combat.Data;
using Soulcast.Combat.Monsters;
using Soulcast.Combat.Systems;
using Soulcast.Combat.Utilities;
using Soulcast.Inventory;
using Soulcast.Combat;

namespace Soulcast.UI
{
    public class MonsterSkillUpgradePanel : MonoBehaviour
    {
        [Header("Skill Icons")]
        [SerializeField] private SkillIconButton passiveSkillIcon;
        [SerializeField] private SkillIconButton basicSkillIcon;
        [SerializeField] private SkillIconButton normalSkillIcon;
        [SerializeField] private SkillIconButton specialSkillIcon;

        [Header("Skill Info Panel")]
        [SerializeField] private TextMeshProUGUI skillInfoNameText;
        [SerializeField] private TextMeshProUGUI skillInfoDescriptionText;
        [SerializeField] private TextMeshProUGUI skillInfoEffectsText;

        [Header("Skill Level Selector")]
        [SerializeField] private Button decreaseSkillLevelButton;
        [SerializeField] private TextMeshProUGUI skillLevelSelectorText;
        [SerializeField] private Button increaseSkillLevelButton;

        [Header("Enhance Button")]
        [SerializeField] private Button enhanceSkillButton;
        [SerializeField] private TextMeshProUGUI fragmentCostText;
        [SerializeField] private TextMeshProUGUI coinCostText;
        [SerializeField] private Image fragmentIcon;

        [Header("Currency Display")]
        [SerializeField] private TextMeshProUGUI playerFragmentCountText;
        [SerializeField] private TextMeshProUGUI playerCoinCountText;

        private MonsterInstance currentMonster;
        private SkillData currentSelectedSkill;
        private ElementType currentElementType;
        private int currentPreviewLevel = 1;
        private List<SkillIconButton> allSkillIcons = new List<SkillIconButton>();

        private void Awake()
        {
            InitializeSkillIcons();
            InitializeSkillLevelSelector();
            InitializeEnhanceButton();
        }

        private void OnEnable()
        {
            if (InventoryManager.Instance != null)
            {
                InventoryManager.OnSkillUpgraded += OnSkillUpgraded;
                InventoryManager.OnSoulFragmentsChanged += OnSoulFragmentsChanged;
                InventoryManager.OnCurrencyChanged += OnCurrencyChanged;
                InventoryManager.OnMonsterEvolved += OnMonsterEvolved;
            }
        }

        private void OnDisable()
        {
            if (InventoryManager.Instance != null)
            {
                InventoryManager.OnSkillUpgraded -= OnSkillUpgraded;
                InventoryManager.OnSoulFragmentsChanged -= OnSoulFragmentsChanged;
                InventoryManager.OnCurrencyChanged -= OnCurrencyChanged;
                InventoryManager.OnMonsterEvolved -= OnMonsterEvolved;
            }
        }

        private void InitializeSkillIcons()
        {
            allSkillIcons.Clear();

            if (passiveSkillIcon != null)
            {
                allSkillIcons.Add(passiveSkillIcon);
                passiveSkillIcon.OnSkillIconClicked += OnSkillIconClicked;
            }

            if (basicSkillIcon != null)
            {
                allSkillIcons.Add(basicSkillIcon);
                basicSkillIcon.OnSkillIconClicked += OnSkillIconClicked;
            }

            if (normalSkillIcon != null)
            {
                allSkillIcons.Add(normalSkillIcon);
                normalSkillIcon.OnSkillIconClicked += OnSkillIconClicked;
            }

            if (specialSkillIcon != null)
            {
                allSkillIcons.Add(specialSkillIcon);
                specialSkillIcon.OnSkillIconClicked += OnSkillIconClicked;
            }
        }

        private void InitializeSkillLevelSelector()
        {
            if (decreaseSkillLevelButton != null)
            {
                decreaseSkillLevelButton.onClick.AddListener(OnDecreaseSkillLevelClicked);
            }

            if (increaseSkillLevelButton != null)
            {
                increaseSkillLevelButton.onClick.AddListener(OnIncreaseSkillLevelClicked);
            }
        }

        private void InitializeEnhanceButton()
        {
            if (enhanceSkillButton != null)
            {
                enhanceSkillButton.onClick.AddListener(OnEnhanceSkillButtonClicked);
            }
        }

        public void SetMonster(MonsterInstance monster)
        {
            currentMonster = monster;
            currentElementType = monster != null ? monster.Element : ElementType.Neutral;

            if (monster == null)
            {
                ClearPanel();
                return;
            }

            UpdateSkillIcons();
            
            SelectFirstAvailableSkill();
        }

        private void SelectFirstAvailableSkill()
        {
            foreach (var icon in allSkillIcons)
            {
                if (icon != null && icon.gameObject.activeSelf && icon.SkillData != null)
                {
                    SelectSkill(icon.SkillData);
                    return;
                }
            }
        }

        private void UpdateSkillIcons()
        {
            if (currentMonster == null) return;

            var data = currentMonster.MonsterData;
            int evolutionStage = currentMonster.CurrentEvolutionStage;

            SetSkillIconForSlot(passiveSkillIcon, data.PassiveSkill, SkillType.Passive, data, evolutionStage);
            SetSkillIconForSlot(basicSkillIcon, data.BasicSkill, SkillType.Basic, data, evolutionStage);
            SetSkillIconForSlot(normalSkillIcon, data.NormalSkill, SkillType.Normal, data, evolutionStage);
            SetSkillIconForSlot(specialSkillIcon, data.SpecialSkill, SkillType.Special, data, evolutionStage);
        }

        /// <summary>Sets the skill on the icon if unlocked at the current evolution stage, otherwise hides the icon.</summary>
        private void SetSkillIconForSlot(SkillIconButton icon, SkillData skill, SkillType skillType, MonsterData data, int evolutionStage)
        {
            if (icon == null)
                return;

            bool isUnlocked = skill != null && data.IsSkillUnlockedAtStage(skillType, evolutionStage);

            icon.gameObject.SetActive(isUnlocked);

            if (isUnlocked)
                icon.SetSkill(skill, currentElementType);
        }

        private void OnSkillIconClicked(SkillData skill)
        {
            SelectSkill(skill);
        }

        private void SelectSkill(SkillData skill)
        {
            if (skill == null) return;

            currentSelectedSkill = skill;
            int currentLevel = SkillLevelUtility.GetCurrentSkillLevel(skill);
            int maxLevel = skill.GetMaxLevel();
            currentPreviewLevel = Mathf.Clamp(currentLevel + 1, 1, maxLevel);

            UpdateSkillInfoPanel();
            UpdateSkillLevelControls();
            UpdateEnhanceButton();
            UpdateCurrencyDisplay();
        }

        private void OnDecreaseSkillLevelClicked()
        {
            SetPreviewLevel(currentPreviewLevel - 1);
        }

        private void OnIncreaseSkillLevelClicked()
        {
            SetPreviewLevel(currentPreviewLevel + 1);
        }

        private void SetPreviewLevel(int level)
        {
            if (currentSelectedSkill == null) return;

            int maxLevel = currentSelectedSkill.GetMaxLevel();
            currentPreviewLevel = Mathf.Clamp(level, 1, maxLevel);

            UpdateSkillLevelControls();
            UpdateEnhanceButton();
        }

        private void UpdateSkillInfoPanel()
        {
            if (currentSelectedSkill == null) return;

            if (skillInfoNameText != null)
                skillInfoNameText.text = currentSelectedSkill.GetSkillName(currentElementType);

            if (skillInfoDescriptionText != null)
                skillInfoDescriptionText.text = currentSelectedSkill.GetDescription(currentElementType);

            if (skillInfoEffectsText != null)
                skillInfoEffectsText.text = GetSkillEffectsPerLevelText();
        }

        private string GetSkillEffectsPerLevelText()
        {
            if (currentSelectedSkill == null) return "";

            string text = "";
            int maxLevel = currentSelectedSkill.GetMaxLevel();

            for (int level = 1; level <= maxLevel; level++)
            {
                text += $"<color=#00FF00><b>Lvl {level}.</b></color> ";
                text += GetSkillEffectsForLevel(level, detailed: false);
                text += "\n";
            }

            return text;
        }

        private string GetSkillEffectsForLevel(int level, bool detailed)
        {
            if (currentSelectedSkill == null) return "";

            string text = "";
            var effects = currentSelectedSkill.GetEffects(currentElementType);

            foreach (var effect in effects)
            {
                float scalingMultiplier = currentSelectedSkill.GetScalingMultiplierAtLevel(effect.scalingMultiplier, level);
                int turnDuration = currentSelectedSkill.GetTurnDurationAtLevel(effect.turnDuration, level);
                int effectChance = currentSelectedSkill.GetEffectChanceAtLevel(effect.baseChance, level);

                if (effect.effectType == EffectType.Damage)
                {
                    if (detailed && level > 1)
                    {
                        float baseMultiplier = effect.scalingMultiplier;
                        float bonus = scalingMultiplier - baseMultiplier;
                        float bonusPercent = bonus * 100f;
                        float totalPercent = scalingMultiplier * 100f;
                        
                        text += $"BaseAttack damage ({baseMultiplier * 100f:F0}%) + skill damage increase ({bonusPercent:F0}%) = {totalPercent:F0}% of ATK as damage\n";
                    }
                    else
                    {
                        text += $"{scalingMultiplier * 100f:F0}% of ATK as damage\n";
                    }
                }
                else if (effect.effectType == EffectType.Heal)
                {
                    if (detailed && level > 1)
                    {
                        float baseMultiplier = effect.scalingMultiplier;
                        float bonus = scalingMultiplier - baseMultiplier;
                        float bonusPercent = bonus * 100f;
                        float totalPercent = scalingMultiplier * 100f;
                        
                        text += $"Base healing ({baseMultiplier * 100f:F0}%) + skill healing increase ({bonusPercent:F0}%) = {totalPercent:F0}% of ATK as healing\n";
                    }
                    else
                    {
                        text += $"{scalingMultiplier * 100f:F0}% of ATK as healing\n";
                    }
                }
                else if (effect.effectType == EffectType.Buff || effect.effectType == EffectType.Debuff)
                {
                    string effectName = effect.statusEffect.ToString();
                    text += $"Applies {effectName}";
                    
                    if (turnDuration > 0)
                        text += $" for {turnDuration} turn(s)";
                    
                    if (effectChance < 100)
                        text += $" ({effectChance}% chance)";
                    
                    text += "\n";
                }
            }

            return text;
        }

        private void UpdateSkillLevelControls()
        {
            UpdateSkillLevelSelector();
        }

        private void UpdateSkillLevelSelector()
        {
            if (currentSelectedSkill == null)
            {
                if (skillLevelSelectorText != null)
                    skillLevelSelectorText.text = "";

                if (decreaseSkillLevelButton != null)
                    decreaseSkillLevelButton.interactable = false;

                if (increaseSkillLevelButton != null)
                    increaseSkillLevelButton.interactable = false;

                return;
            }

            int maxLevel = currentSelectedSkill.GetMaxLevel();
            currentPreviewLevel = Mathf.Clamp(currentPreviewLevel, 1, maxLevel);

            if (skillLevelSelectorText != null)
                skillLevelSelectorText.text = $"{currentPreviewLevel}/{maxLevel}";

            if (decreaseSkillLevelButton != null)
                decreaseSkillLevelButton.interactable = currentPreviewLevel > 1;

            if (increaseSkillLevelButton != null)
                increaseSkillLevelButton.interactable = currentPreviewLevel < maxLevel;
        }

        private void UpdateEnhanceButton()
        {
            UpdateFragmentIcon();

            if (currentSelectedSkill == null || enhanceSkillButton == null)
            {
                if (enhanceSkillButton != null)
                    enhanceSkillButton.interactable = false;
                
                if (fragmentCostText != null)
                    fragmentCostText.text = "0 / 0";

                if (coinCostText != null)
                    coinCostText.text = "0";
                    
                return;
            }

            int currentLevel = SkillLevelUtility.GetCurrentSkillLevel(currentSelectedSkill);
            int maxLevel = currentSelectedSkill.GetMaxLevel();

            if (currentLevel >= maxLevel)
            {
                currentPreviewLevel = maxLevel;

                if (fragmentCostText != null)
                    fragmentCostText.text = "MAX";

                if (coinCostText != null)
                    coinCostText.text = "0";

                enhanceSkillButton.interactable = false;
                return;
            }
            
            int levelToUpgradeTo = currentPreviewLevel > currentLevel ? currentPreviewLevel : currentLevel + 1;
            int levelToCalculateCostFor = levelToUpgradeTo - 1;
            
            int fragmentCost = currentSelectedSkill.GetUpgradeCost(levelToCalculateCostFor);
            int coinCost = currentSelectedSkill.GetUpgradeCoinCost(levelToCalculateCostFor);
            
            int availableFragments = 0;
            if (!string.IsNullOrEmpty(currentSelectedSkill.OwnerMonsterId) && InventoryManager.Instance != null)
            {
                availableFragments = InventoryManager.Instance.GetSoulFragments(currentSelectedSkill.OwnerMonsterId);
            }
            
            int availableCoins = InventoryManager.Instance != null ? InventoryManager.Instance.GetCurrency(CurrencyType.SoulCoins) : 0;
            
            if (fragmentCostText != null)
                fragmentCostText.text = $"{availableFragments} / {fragmentCost}";
            
            if (coinCostText != null)
                coinCostText.text = coinCost.ToString("N0");
            
            if (currentPreviewLevel <= currentLevel)
            {
                enhanceSkillButton.interactable = false;
                return;
            }

            if (currentPreviewLevel != currentLevel + 1)
            {
                enhanceSkillButton.interactable = false;
                return;
            }

            if (string.IsNullOrEmpty(currentSelectedSkill.OwnerMonsterId))
            {
                enhanceSkillButton.interactable = false;
                return;
            }

            bool canAfford = availableFragments >= fragmentCost && availableCoins >= coinCost;
            enhanceSkillButton.interactable = canAfford;
        }

        private void UpdateFragmentIcon()
        {
            if (fragmentIcon == null || currentSelectedSkill == null)
            {
                return;
            }

            if (string.IsNullOrEmpty(currentSelectedSkill.OwnerMonsterId))
            {
                fragmentIcon.enabled = false;
                return;
            }

            if (InventoryManager.Instance == null || InventoryManager.Instance.MonsterDatabase == null)
            {
                return;
            }

            MonsterData ownerMonster = InventoryManager.Instance.MonsterDatabase.GetMonsterById(currentSelectedSkill.OwnerMonsterId);
            
            if (ownerMonster == null || ownerMonster.Portrait == null)
            {
                fragmentIcon.enabled = false;
                return;
            }

            fragmentIcon.sprite = ownerMonster.Portrait;
            fragmentIcon.enabled = true;
        }

        private void UpdateCurrencyDisplay()
        {
            if (currentSelectedSkill == null) return;

            if (playerFragmentCountText != null && !string.IsNullOrEmpty(currentSelectedSkill.OwnerMonsterId))
            {
                int currentFragments = InventoryManager.Instance.GetSoulFragments(currentSelectedSkill.OwnerMonsterId);
                int currentLevel = SkillLevelUtility.GetCurrentSkillLevel(currentSelectedSkill);
                int requiredFragments = currentSelectedSkill.GetUpgradeCost(currentLevel);
                
                playerFragmentCountText.text = $"{currentFragments} / {requiredFragments}";
            }

            if (playerCoinCountText != null)
            {
                int coins = InventoryManager.Instance.GetCurrency(CurrencyType.SoulCoins);
                playerCoinCountText.text = coins.ToString("N0");
            }
        }

        private int CalculateCoinCost(int fragmentCost)
        {
            return fragmentCost * 1000;
        }

        private void OnEnhanceSkillButtonClicked()
        {
            if (currentSelectedSkill == null || InventoryManager.Instance == null)
                return;

            int currentLevel = SkillLevelUtility.GetCurrentSkillLevel(currentSelectedSkill);
            
            if (currentPreviewLevel != currentLevel + 1)
            {
                Debug.LogWarning("[MonsterSkillUpgradePanel] Can only upgrade to next level!");
                return;
            }

            int fragmentCost = currentSelectedSkill.GetUpgradeCost(currentLevel);
            int coinCost = currentSelectedSkill.GetUpgradeCoinCost(currentLevel);

            int availableFragments = InventoryManager.Instance.GetSoulFragments(currentSelectedSkill.OwnerMonsterId);
            int availableCoins = InventoryManager.Instance.GetCurrency(CurrencyType.SoulCoins);

            if (availableFragments < fragmentCost)
            {
                Debug.LogWarning($"[MonsterSkillUpgradePanel] Not enough soul fragments! Need {fragmentCost}, have {availableFragments}");
                return;
            }

            if (availableCoins < coinCost)
            {
                Debug.LogWarning($"[MonsterSkillUpgradePanel] Not enough soul coins! Need {coinCost}, have {availableCoins}");
                return;
            }

            if (!InventoryManager.Instance.SpendCurrency(CurrencyType.SoulCoins, coinCost))
            {
                Debug.LogError("[MonsterSkillUpgradePanel] Failed to spend soul coins!");
                return;
            }

            if (SkillUpgradeManager.Instance.UpgradeSkill(currentSelectedSkill))
            {
                Debug.Log($"[MonsterSkillUpgradePanel] Successfully upgraded {currentSelectedSkill.SkillName} to level {currentLevel + 1}!");
            }
            else
            {
                InventoryManager.Instance.AddCurrency(CurrencyType.SoulCoins, coinCost);
                Debug.LogError("[MonsterSkillUpgradePanel] Failed to upgrade skill!");
            }
        }

        private void OnSkillUpgraded(string skillId, int newLevel)
        {
            if (currentSelectedSkill != null && currentSelectedSkill.SkillId == skillId)
            {
                currentPreviewLevel = newLevel;
                UpdateSkillIcons();
                SelectSkill(currentSelectedSkill);
            }
        }

        private void OnSoulFragmentsChanged(string monsterId, int newAmount)
        {
            if (currentSelectedSkill != null && currentSelectedSkill.OwnerMonsterId == monsterId)
            {
                UpdateEnhanceButton();
                UpdateCurrencyDisplay();
            }
        }

        private void OnCurrencyChanged(CurrencyType currencyType, int newAmount)
        {
            if (currencyType == CurrencyType.SoulCoins)
            {
                UpdateEnhanceButton();
                UpdateCurrencyDisplay();
            }
        }

        private void ClearPanel()
        {
            currentSelectedSkill = null;
            currentMonster = null;

            foreach (var icon in allSkillIcons)
            {
                if (icon != null)
                    icon.SetSkill(null, ElementType.Neutral);
            }

            if (skillInfoNameText != null)
                skillInfoNameText.text = "";
            
            if (skillInfoDescriptionText != null)
                skillInfoDescriptionText.text = "";
            
            if (skillInfoEffectsText != null)
                skillInfoEffectsText.text = "";

            UpdateSkillLevelControls();

            if (enhanceSkillButton != null)
                enhanceSkillButton.interactable = false;
        }

        /// <summary>Refreshes skill icons when the displayed monster evolves, revealing newly unlocked skills.</summary>
        private void OnMonsterEvolved(MonsterInstance evolvedMonster)
        {
            if (currentMonster == null || currentMonster.InstanceId != evolvedMonster.InstanceId)
                return;

            UpdateSkillIcons();
            SelectFirstAvailableSkill();
        }

        private void OnDestroy()
        {
            foreach (var icon in allSkillIcons)
            {
                if (icon != null)
                    icon.OnSkillIconClicked -= OnSkillIconClicked;
            }

            if (decreaseSkillLevelButton != null)
                decreaseSkillLevelButton.onClick.RemoveListener(OnDecreaseSkillLevelClicked);

            if (increaseSkillLevelButton != null)
                increaseSkillLevelButton.onClick.RemoveListener(OnIncreaseSkillLevelClicked);

            if (enhanceSkillButton != null)
                enhanceSkillButton.onClick.RemoveListener(OnEnhanceSkillButtonClicked);
        }
    }
}

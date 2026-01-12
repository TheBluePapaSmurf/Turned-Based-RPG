using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Soulcast.Combat.Data;
using Soulcast.Combat;
using System;

namespace Soulcast.Inventory.UI
{
    public class RunePopup : MonoBehaviour
    {
        public event Action OnPopupClosed;

        [Header("UI References")]
        [SerializeField] private GameObject popupPanel;
        [SerializeField] private Image runeIcon;
        [SerializeField] private Image runeRarityBackground;
        [SerializeField] private TMP_Text runeNameText;
        [SerializeField] private TMP_Text runeLevelText;
        
        [Header("Main Stat")]
        [SerializeField] private TMP_Text mainStatNameText;
        [SerializeField] private TMP_Text mainStatCurrentValueText;
        [SerializeField] private TMP_Text mainStatNextValueText;
        
        [Header("Sub Stats")]
        [SerializeField] private Transform subStatsContainer;
        [SerializeField] private GameObject subStatItemPrefab;
        
        [Header("Set Bonus")]
        [SerializeField] private TMP_Text setBonusText;
        
        [Header("Currency")]
        [SerializeField] private TMP_Text currentCoinsText;
        [SerializeField] private TMP_Text upgradeCostText;
        
        [Header("Buttons")]
        [SerializeField] private Button powerUpButton;
        [SerializeField] private Button powerUp10xButton;
        [SerializeField] private Button sellButton;
        [SerializeField] private Button closeButton;
        
        [Header("Database References")]
        [SerializeField] private RuneRarityDatabase rarityDatabase;
        
        private RuneData currentRune;
        private string currentRuneInstanceId;
        
        private void Awake()
        {
            if (powerUpButton != null)
            {
                powerUpButton.onClick.AddListener(OnPowerUpClicked);
            }
            
            if (powerUp10xButton != null)
            {
                powerUp10xButton.onClick.AddListener(OnPowerUp10xClicked);
            }
            
            if (sellButton != null)
            {
                sellButton.onClick.AddListener(OnSellClicked);
            }
            
            if (closeButton != null)
            {
                closeButton.onClick.AddListener(ClosePopup);
            }
            
            InventoryManager.OnCurrencyChanged += OnCurrencyUpdated;
            
            if (popupPanel != null)
            {
                popupPanel.SetActive(false);
            }
        }
        
        private void OnDestroy()
        {
            InventoryManager.OnCurrencyChanged -= OnCurrencyUpdated;
        }
        
        public void ShowPopup(RuneData rune, string runeInstanceId)
        {
            if (rune == null)
            {
                Debug.LogWarning("[RunePopup] Cannot show popup for null rune!");
                return;
            }
            
            currentRune = rune;
            currentRuneInstanceId = runeInstanceId;
            
            UpdateDisplay();
            
            if (popupPanel != null)
            {
                popupPanel.SetActive(true);
            }
        }
        
        public void ClosePopup()
        {
            if (popupPanel != null)
            {
                popupPanel.SetActive(false);
            }
            
            currentRune = null;
            currentRuneInstanceId = null;
            
            OnPopupClosed?.Invoke();
        }
        
        private void UpdateDisplay()
        {
            if (currentRune == null) return;
            
            UpdateRuneInfo();
            UpdateMainStat();
            UpdateSubStats();
            UpdateSetBonus();
            UpdateCurrency();
            UpdateButtons();
        }
        
        private void UpdateRuneInfo()
        {
            if (runeIcon != null)
            {
                runeIcon.sprite = currentRune.Icon;
            }
            
            if (runeRarityBackground != null && rarityDatabase != null)
            {
                Sprite raritySprite = rarityDatabase.GetRarityBackground(currentRune.Slot, currentRune.Rarity);
                if (raritySprite != null)
                {
                    runeRarityBackground.sprite = raritySprite;
                }
            }
            
            if (runeNameText != null)
            {
                string rarityName = GetRarityDisplayName(currentRune.Rarity);
                runeNameText.text = $"+{currentRune.Level} {currentRune.SetType} Rune ({(int)currentRune.Slot}) - {rarityName}";
            }
            
            if (runeLevelText != null)
            {
                int nextMilestone = GetNextSubStatUpgradeMilestone();
                if (nextMilestone > 0)
                {
                    runeLevelText.text = $"Level {currentRune.Level}/{currentRune.MaxLevel} (Next upgrade: {nextMilestone})";
                }
                else
                {
                    runeLevelText.text = $"Level {currentRune.Level}/{currentRune.MaxLevel}";
                }
            }
        }
        
        private void UpdateMainStat()
        {
            if (mainStatNameText != null)
            {
                mainStatNameText.text = GetStatDisplayName(currentRune.MainStat);
            }
            
            if (mainStatCurrentValueText != null)
            {
                string valueStr = GetStatValueString(currentRune.MainStat, currentRune.MainStatValue);
                mainStatCurrentValueText.text = $"+{valueStr}";
            }
            
            if (mainStatNextValueText != null)
            {
                if (currentRune.CanUpgrade())
                {
                    int nextValue = CalculateNextMainStatValue();
                    string valueStr = GetStatValueString(currentRune.MainStat, nextValue);
                    mainStatNextValueText.text = $"▶ +{valueStr}";
                    mainStatNextValueText.gameObject.SetActive(true);
                }
                else
                {
                    mainStatNextValueText.text = "MAX";
                    mainStatNextValueText.gameObject.SetActive(true);
                }
            }
        }
        
        private void UpdateSubStats()
        {
            if (subStatsContainer == null || subStatItemPrefab == null) return;
            
            foreach (Transform child in subStatsContainer)
            {
                Destroy(child.gameObject);
            }
            
            foreach (var subStat in currentRune.SubStats)
            {
                if (subStat == null) continue;
                
                GameObject item = Instantiate(subStatItemPrefab, subStatsContainer);
                
                TMP_Text statNameText = item.transform.Find("StatName")?.GetComponent<TMP_Text>();
                TMP_Text statValueText = item.transform.Find("StatValue")?.GetComponent<TMP_Text>();
                
                if (statNameText != null)
                {
                    statNameText.text = GetStatDisplayName(subStat.stat);
                }
                
                if (statValueText != null)
                {
                    string valueStr = GetStatValueString(subStat.stat, subStat.value);
                    statValueText.text = $"+{valueStr}";
                }
            }
        }
        
        private void UpdateSetBonus()
        {
            if (setBonusText == null) return;
            
            int requirement = currentRune.GetSetBonusRequirement();
            string setBonusDescription = GetSetBonusDescription(currentRune.SetType);
            
            setBonusText.text = $"Set ({requirement}): {setBonusDescription}";
        }
        
        private void UpdateCurrency()
        {
            if (currentCoinsText != null)
            {
                int currentCoins = InventoryManager.Instance.GetCurrency(CurrencyType.SoulCoins);
                currentCoinsText.text = $"Current: {currentCoins:N0}";
            }
            
            if (upgradeCostText != null)
            {
                int cost = CalculateUpgradeCost();
                upgradeCostText.text = $"Cost: {cost:N0}";
            }
        }
        
        private void UpdateButtons()
        {
            bool canAffordUpgrade = CanAffordUpgrade(1);
            bool canUpgrade = currentRune.CanUpgrade();
            
            if (powerUpButton != null)
            {
                powerUpButton.interactable = canUpgrade && canAffordUpgrade;
            }
            
            if (powerUp10xButton != null)
            {
                bool canAfford10x = CanAffordUpgrade(10);
                bool canUpgrade10x = (currentRune.Level + 10) <= currentRune.MaxLevel;
                powerUp10xButton.interactable = canUpgrade10x && canAfford10x;
            }
        }
        
        private void OnPowerUpClicked()
        {
            UpgradeRune(1);
        }
        
        private void OnPowerUp10xClicked()
        {
            UpgradeRune(10);
        }
        
        private void UpgradeRune(int times)
        {
            if (currentRune == null || string.IsNullOrEmpty(currentRuneInstanceId))
            {
                Debug.LogWarning("[RunePopup] Cannot upgrade: No rune selected!");
                return;
            }
            
            int actualUpgrades = Mathf.Min(times, currentRune.MaxLevel - currentRune.Level);
            if (actualUpgrades <= 0)
            {
                Debug.LogWarning("[RunePopup] Rune is already at max level!");
                return;
            }
            
            int totalCost = CalculateTotalUpgradeCost(actualUpgrades);
            
            if (!InventoryManager.Instance.HasCurrency(CurrencyType.SoulCoins, totalCost))
            {
                Debug.LogWarning($"[RunePopup] Not enough Soul Coins! Need {totalCost}, have {InventoryManager.Instance.GetCurrency(CurrencyType.SoulCoins)}");
                return;
            }
            
            if (!InventoryManager.Instance.SpendCurrency(CurrencyType.SoulCoins, totalCost))
            {
                Debug.LogError("[RunePopup] Failed to spend currency!");
                return;
            }
            
            for (int i = 0; i < actualUpgrades; i++)
            {
                currentRune.UpgradeLevel();
            }
            
            Debug.Log($"[RunePopup] Successfully upgraded rune {actualUpgrades} time(s) to level {currentRune.Level}!");
            UpdateDisplay();
        }
        
        private void OnSellClicked()
        {
            if (currentRune == null || string.IsNullOrEmpty(currentRuneInstanceId))
            {
                Debug.LogWarning("[RunePopup] Cannot sell: No rune selected!");
                return;
            }
            
            int sellValue = CalculateSellValue();
            
            if (InventoryManager.Instance.RemoveRune(currentRuneInstanceId))
            {
                InventoryManager.Instance.AddCurrency(CurrencyType.SoulCoins, sellValue);
                Debug.Log($"[RunePopup] Sold rune for {sellValue} Soul Coins!");
                ClosePopup();
            }
            else
            {
                Debug.LogError("[RunePopup] Failed to remove rune from inventory!");
            }
        }
        
        private void OnCurrencyUpdated(CurrencyType currencyType, int newAmount)
        {
            if (currencyType == CurrencyType.SoulCoins)
            {
                UpdateCurrency();
                UpdateButtons();
            }
        }
        
        private int CalculateUpgradeCost()
        {
            int baseCost = 500;
            int levelMultiplier = currentRune.Level + 1;
            int rarityMultiplier = GetRarityMultiplier(currentRune.Rarity);
            
            return baseCost * levelMultiplier * rarityMultiplier;
        }
        
        private int CalculateTotalUpgradeCost(int times)
        {
            int totalCost = 0;
            int currentLevel = currentRune.Level;
            
            for (int i = 0; i < times; i++)
            {
                int baseCost = 500;
                int levelMultiplier = currentLevel + 1 + i;
                int rarityMultiplier = GetRarityMultiplier(currentRune.Rarity);
                totalCost += baseCost * levelMultiplier * rarityMultiplier;
            }
            
            return totalCost;
        }
        
        private bool CanAffordUpgrade(int times)
        {
            int totalCost = CalculateTotalUpgradeCost(times);
            return InventoryManager.Instance.HasCurrency(CurrencyType.SoulCoins, totalCost);
        }
        
        private int CalculateSellValue()
        {
            int baseValue = 100;
            int rarityMultiplier = GetRarityMultiplier(currentRune.Rarity);
            int levelBonus = currentRune.Level * 50;
            
            return (baseValue * rarityMultiplier) + levelBonus;
        }
        
        private int GetNextSubStatUpgradeMilestone()
        {
            if (currentRune == null || !currentRune.CanUpgrade()) return 0;
            
            int interval = GameConstants.Runes.SubStatUpgradeInterval;
            int currentLevel = currentRune.Level;
            int nextMilestone = ((currentLevel / interval) + 1) * interval;
            
            if (nextMilestone > currentRune.MaxLevel)
            {
                return 0;
            }
            
            return nextMilestone;
        }
        
        private int CalculateNextMainStatValue()
        {
            float growthRate = GameConstants.Runes.MainStatGrowthRatePerLevel;
            return Mathf.RoundToInt(currentRune.MainStatValue * growthRate);
        }
        
        private int GetRarityMultiplier(RuneRarity rarity)
        {
            return rarity switch
            {
                RuneRarity.Common => 1,
                RuneRarity.Rare => 2,
                RuneRarity.Heroic => 3,
                RuneRarity.Legendary => 4,
                RuneRarity.Ancient => 5,
                _ => 1
            };
        }
        
        private string GetRarityDisplayName(RuneRarity rarity)
        {
            return rarity switch
            {
                RuneRarity.Common => "Common",
                RuneRarity.Rare => "Rare",
                RuneRarity.Heroic => "Hero",
                RuneRarity.Legendary => "Legend",
                RuneRarity.Ancient => "Ancient",
                _ => rarity.ToString()
            };
        }
        
        private string GetStatDisplayName(RuneStat stat)
        {
            return stat switch
            {
                RuneStat.HealthPointsFlat => "HP",
                RuneStat.HealthPointsPercent => "HP",
                RuneStat.AttackFlat => "ATK",
                RuneStat.AttackPercent => "ATK",
                RuneStat.DefenseFlat => "DEF",
                RuneStat.DefensePercent => "DEF",
                RuneStat.SpeedFlat => "SPD",
                RuneStat.CriticalRate => "CRI Rate",
                RuneStat.CriticalDamage => "CRI DMG",
                RuneStat.Accuracy => "ACC",
                RuneStat.Resistance => "RES",
                _ => stat.ToString()
            };
        }
        
        private string GetStatValueString(RuneStat stat, int value)
        {
            bool isPercentage = stat == RuneStat.HealthPointsPercent ||
                               stat == RuneStat.AttackPercent ||
                               stat == RuneStat.DefensePercent ||
                               stat == RuneStat.CriticalRate ||
                               stat == RuneStat.CriticalDamage ||
                               stat == RuneStat.Accuracy ||
                               stat == RuneStat.Resistance;
            
            return isPercentage ? $"{value}%" : value.ToString();
        }
        
        private string GetSetBonusDescription(RuneSetType setType)
        {
            return setType switch
            {
                RuneSetType.Energy => "+15% HP",
                RuneSetType.Guard => "+15% DEF",
                RuneSetType.Swift => "+25% SPD",
                RuneSetType.Blade => "+12% CRI Rate",
                RuneSetType.Rage => "+40% CRI DMG",
                RuneSetType.Focus => "+20% ACC",
                RuneSetType.Endure => "+20% RES",
                RuneSetType.Fatal => "+35% ATK",
                RuneSetType.Vampire => "35% Lifesteal",
                RuneSetType.Violent => "22% Extra Turn",
                RuneSetType.Nemesis => "+4% ATK Bar on Hit",
                RuneSetType.Will => "Immunity 1 Turn",
                RuneSetType.Shield => "+15% Shield",
                RuneSetType.Revenge => "15% Counter",
                RuneSetType.Despair => "25% Stun",
                RuneSetType.Destroy => "-30% Max HP",
                RuneSetType.Fight => "+8% ATK",
                RuneSetType.Determination => "+8% DEF",
                RuneSetType.Enhance => "+8% HP",
                RuneSetType.Accuracy => "+10% ACC",
                RuneSetType.Tolerance => "+10% RES",
                _ => "No Bonus"
            };
        }
    }
}

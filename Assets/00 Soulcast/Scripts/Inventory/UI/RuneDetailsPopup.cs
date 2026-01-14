using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Soulcast.Combat.Data;
using Soulcast.Combat.Monsters;
using System.Collections.Generic;

namespace Soulcast.Inventory.UI
{
    public class RuneDetailsPopup : MonoBehaviour
    {
        public static RuneDetailsPopup Instance { get; private set; }
        [Header("Panel References")]
        [SerializeField] private GameObject popupPanel;
        [SerializeField] private Button closeButton;
        [SerializeField] private Button backgroundButton;

        [Header("Rune Display")]
        [SerializeField] private Image runeIcon;
        [SerializeField] private Image runeRarityBackground;
        [SerializeField] private TextMeshProUGUI runeTitleText;
        [SerializeField] private TextMeshProUGUI runeLevelText;
        [SerializeField] private TextMeshProUGUI runeMainStatText;
        [SerializeField] private TextMeshProUGUI runeRarityText;
        [SerializeField] private TextMeshProUGUI runeSubStatsText;
        [SerializeField] private TextMeshProUGUI runeSetBonusText;

        [Header("Action Buttons")]
        [SerializeField] private Button engraveButton;
        [SerializeField] private Button powerUpButton;
        [SerializeField] private Button sellButton;
        [SerializeField] private Button removeButton;

        [Header("Databases")]
        [SerializeField] private RuneRarityDatabase rarityDatabase;
        [SerializeField] private RuneIconDatabase iconDatabase;

        private RuneData currentRune;
        private string currentRuneInstanceId;
        private bool isEquippedRune;
        private MonsterInstance currentMonster;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Debug.LogWarning($"[RuneDetailsPopup] Multiple instances detected. Destroying duplicate on {gameObject.name}");
                Destroy(gameObject);
                return;
            }

            Instance = this;

            InitializeButtons();
            Hide();
        }

        private void InitializeButtons()
        {
            if (closeButton != null)
            {
                closeButton.onClick.AddListener(Hide);
            }

            if (backgroundButton != null)
            {
                backgroundButton.onClick.AddListener(Hide);
            }

            if (engraveButton != null)
            {
                engraveButton.onClick.AddListener(OnEngraveClicked);
            }

            if (powerUpButton != null)
            {
                powerUpButton.onClick.AddListener(OnPowerUpClicked);
            }

            if (sellButton != null)
            {
                sellButton.onClick.AddListener(OnSellClicked);
            }

            if (removeButton != null)
            {
                removeButton.onClick.AddListener(OnRemoveClicked);
            }
        }

        public void ShowRuneDetails(RuneData rune, string instanceId, bool isEquipped, MonsterInstance monster = null)
        {
            if (rune == null)
            {
                Debug.LogWarning("[RuneDetailsPopup] Rune is null!");
                return;
            }

            currentRune = rune;
            currentRuneInstanceId = instanceId;
            isEquippedRune = isEquipped;
            currentMonster = monster;

            UpdateDisplay();
            UpdateButtonVisibility();
            Show();
        }

        private void UpdateDisplay()
        {
            if (currentRune == null) return;

            if (runeIcon != null && iconDatabase != null)
            {
                runeIcon.sprite = iconDatabase.GetIconForSet(currentRune.SetType);
            }

            if (runeRarityBackground != null && rarityDatabase != null)
            {
                runeRarityBackground.sprite = rarityDatabase.GetRarityBackground(currentRune.Slot, currentRune.Rarity);
            }

            if (runeTitleText != null)
            {
                runeTitleText.text = $"+{currentRune.Level} {currentRune.SetType} Rune ({(int)currentRune.Slot})";
            }

            if (runeLevelText != null)
            {
                runeLevelText.text = $"+{currentRune.Level}";
            }

            if (runeMainStatText != null)
            {
                runeMainStatText.text = GetMainStatText();
            }

            if (runeRarityText != null)
            {
                runeRarityText.text = currentRune.Rarity.ToString();
            }

            if (runeSubStatsText != null)
            {
                runeSubStatsText.text = GetSubStatsText();
            }

            if (runeSetBonusText != null)
            {
                runeSetBonusText.text = GetSetBonusText();
            }
        }

        private string GetMainStatText()
        {
            string statName = GetStatName(currentRune.MainStat);
            float value = currentRune.MainStatValue;
            bool isPercentage = IsPercentageStat(currentRune.MainStat);

            if (isPercentage)
            {
                return $"{statName} +{value:F0}%";
            }
            else
            {
                return $"{statName} +{value:F0}";
            }
        }

        private string GetSubStatsText()
        {
            if (currentRune.SubStats == null || currentRune.SubStats.Length == 0)
            {
                return "No substats";
            }

            List<string> subStatLines = new List<string>();

            foreach (var subStat in currentRune.SubStats)
            {
                if (subStat != null && subStat.value > 0)
                {
                    string statName = GetStatName(subStat.stat);
                    bool isPercentage = IsPercentageStat(subStat.stat);

                    if (isPercentage)
                    {
                        subStatLines.Add($"{statName} +{subStat.value}%");
                    }
                    else
                    {
                        subStatLines.Add($"{statName} +{subStat.value}");
                    }
                }
            }

            return string.Join("\n", subStatLines);
        }

        private string GetSetBonusText()
        {
            int requiredPieces = GetSetRequirement(currentRune.SetType);
            string bonusDescription = GetSetBonusDescription(currentRune.SetType);

            return $"{requiredPieces} Set : {bonusDescription}";
        }

        private string GetStatName(RuneStat stat)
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
                RuneStat.CriticalDamage => "CRI Dmg",
                RuneStat.Resistance => "Resistance",
                RuneStat.Accuracy => "Accuracy",
                _ => stat.ToString()
            };
        }

        private bool IsPercentageStat(RuneStat stat)
        {
            return stat switch
            {
                RuneStat.HealthPointsPercent => true,
                RuneStat.AttackPercent => true,
                RuneStat.DefensePercent => true,
                RuneStat.CriticalRate => true,
                RuneStat.CriticalDamage => true,
                RuneStat.Resistance => true,
                RuneStat.Accuracy => true,
                _ => false
            };
        }

        private int GetSetRequirement(RuneSetType setType)
        {
            return setType switch
            {
                RuneSetType.Fatal or RuneSetType.Swift or RuneSetType.Violent or 
                RuneSetType.Rage or RuneSetType.Despair or RuneSetType.Vampire or 
                RuneSetType.Will => 4,
                _ => 2
            };
        }

        private string GetSetBonusDescription(RuneSetType setType)
        {
            return setType switch
            {
                RuneSetType.Fatal => "ATK +30%",
                RuneSetType.Swift => "SPD +25%",
                RuneSetType.Rage => "CRI Dmg +40%",
                RuneSetType.Violent => "Get Extra Turn +22%",
                RuneSetType.Despair => "25% chance to stun",
                RuneSetType.Vampire => "35% lifesteal",
                RuneSetType.Will => "Immunity +1turn(s)",
                RuneSetType.Energy => "HP +15%",
                RuneSetType.Guard => "DEF +15%",
                RuneSetType.Blade => "CRI Rate +12%",
                RuneSetType.Focus => "Accuracy +20%",
                RuneSetType.Endure => "Resistance +20%",
                RuneSetType.Shield => "Shield 15% HP",
                RuneSetType.Revenge => "22% counter chance",
                RuneSetType.Nemesis => "ATB +4% per hit",
                RuneSetType.Destroy => "Max HP -30% damage",
                RuneSetType.Fight => "ATK +8%",
                RuneSetType.Determination => "DEF +8%",
                RuneSetType.Enhance => "HP +8%",
                RuneSetType.Accuracy => "Accuracy +10%",
                RuneSetType.Tolerance => "Resistance +10%",
                _ => "Unknown bonus"
            };
        }

        private void UpdateButtonVisibility()
        {
            if (sellButton != null)
            {
                sellButton.gameObject.SetActive(!isEquippedRune);
            }

            if (removeButton != null)
            {
                removeButton.gameObject.SetActive(isEquippedRune);
            }

            if (engraveButton != null)
            {
                engraveButton.gameObject.SetActive(!isEquippedRune);
            }

            if (powerUpButton != null)
            {
                powerUpButton.gameObject.SetActive(true);
            }
        }

        private void OnEngraveClicked()
        {
            Debug.Log($"[RuneDetailsPopup] Engrave clicked for rune: {currentRune.SetType}");
        }

        private void OnPowerUpClicked()
        {
            Debug.Log($"[RuneDetailsPopup] Power-up clicked for rune: {currentRune.SetType}");
        }

        private void OnSellClicked()
        {
            Debug.Log($"[RuneDetailsPopup] Sell clicked for rune: {currentRune.SetType}");
            
            if (InventoryManager.Instance != null && !string.IsNullOrEmpty(currentRuneInstanceId))
            {
                InventoryManager.Instance.RemoveRune(currentRuneInstanceId);
                Debug.Log($"[RuneDetailsPopup] Rune sold and removed from inventory");
                
                Hide();
            }
        }

        private void OnRemoveClicked()
        {
            Debug.Log($"[RuneDetailsPopup] Remove clicked for rune: {currentRune.SetType}");

            if (currentMonster != null)
            {
                int slotIndex = GetRuneSlotIndex(currentRune);
                if (slotIndex >= 0)
                {
                    RuneEquipManager equipManager = FindFirstObjectByType<RuneEquipManager>();
                    if (equipManager != null)
                    {
                        equipManager.UnequipRuneByDrag(slotIndex);
                        Debug.Log($"[RuneDetailsPopup] Rune removed from slot {slotIndex + 1}");
                    }
                }
            }

            Hide();
        }

        private int GetRuneSlotIndex(RuneData rune)
        {
            if (currentMonster == null || currentMonster.EquippedRunes == null) return -1;

            for (int i = 0; i < currentMonster.EquippedRunes.Length; i++)
            {
                if (currentMonster.EquippedRunes[i] == rune)
                {
                    return i;
                }
            }

            return -1;
        }

        private void Show()
        {
            if (popupPanel != null)
            {
                popupPanel.SetActive(true);
            }
        }

        public void Hide()
        {
            if (popupPanel != null)
            {
                popupPanel.SetActive(false);
            }

            currentRune = null;
            currentRuneInstanceId = null;
            currentMonster = null;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }

            if (closeButton != null)
            {
                closeButton.onClick.RemoveListener(Hide);
            }

            if (backgroundButton != null)
            {
                backgroundButton.onClick.RemoveListener(Hide);
            }

            if (engraveButton != null)
            {
                engraveButton.onClick.RemoveListener(OnEngraveClicked);
            }

            if (powerUpButton != null)
            {
                powerUpButton.onClick.RemoveListener(OnPowerUpClicked);
            }

            if (sellButton != null)
            {
                sellButton.onClick.RemoveListener(OnSellClicked);
            }

            if (removeButton != null)
            {
                removeButton.onClick.RemoveListener(OnRemoveClicked);
            }
        }
    }
}

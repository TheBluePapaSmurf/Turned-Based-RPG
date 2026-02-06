using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Soulcast.Combat.Data;
using Soulcast.Combat.Monsters;
using Soulcast.Inventory.Systems;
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
            if (currentRune == null)
            {
                Debug.LogWarning("[RuneDetailsPopup] No rune selected for engraving!");
                return;
            }

            if (string.IsNullOrEmpty(currentRuneInstanceId))
            {
                Debug.LogWarning("[RuneDetailsPopup] No rune instance ID available!");
                return;
            }

            MonsterInstance selectedMonster = GetSelectedMonster();
            if (selectedMonster == null)
            {
                Debug.LogWarning("[RuneDetailsPopup] No monster selected! Please select a monster first.");
                return;
            }

            int slotIndex = (int)currentRune.Slot - 1;
            if (slotIndex < 0 || slotIndex >= 6)
            {
                Debug.LogError($"[RuneDetailsPopup] Invalid rune slot: {currentRune.Slot}");
                return;
            }

            RuneData currentlyEquippedRune = selectedMonster.EquippedRunes[slotIndex];
            if (currentlyEquippedRune != null)
            {
                Debug.Log($"[RuneDetailsPopup] Unequipping existing rune from slot {currentRune.Slot}");
                selectedMonster.UnequipRune(currentRune.Slot);
            }

            bool success = selectedMonster.EquipRune(currentRune);

            if (success)
            {
                Debug.Log($"[RuneDetailsPopup] Engraved {currentRune.RuneName} to {selectedMonster.MonsterName} in slot {currentRune.Slot}");

                if (Soulcast.Audio.UIInventorySound.Instance != null)
                {
                    Soulcast.Audio.UIInventorySound.Instance.PlayRuneEquip();
                }

                RefreshRunePanel(selectedMonster);
                Hide();
            }
            else
            {
                Debug.LogError($"[RuneDetailsPopup] Failed to engrave rune {currentRune.RuneName}");
            }
        }

        private MonsterInstance GetSelectedMonster()
        {
            RunePanelMonsterSelector monsterSelector = FindFirstObjectByType<RunePanelMonsterSelector>();
            if (monsterSelector != null)
            {
                return monsterSelector.GetCurrentlySelectedMonster();
            }

            Debug.LogWarning("[RuneDetailsPopup] RunePanelMonsterSelector not found!");
            return null;
        }

        private void RefreshRunePanel(MonsterInstance monster)
        {
            MonsterRunePanel runePanel = FindFirstObjectByType<MonsterRunePanel>();
            if (runePanel != null)
            {
                runePanel.UpdateRunes(monster);
            }
        }

        private void OnPowerUpClicked()
        {
            if (currentRune == null)
            {
                Debug.LogWarning("[RuneDetailsPopup] No rune selected for upgrade!");
                return;
            }

            if (RuneUpgradeSystem.Instance == null)
            {
                Debug.LogError("[RuneDetailsPopup] RuneUpgradeSystem not found!");
                return;
            }

            if (!RuneUpgradeSystem.Instance.CanUpgradeRune(currentRune, out string reason))
            {
                Debug.LogWarning($"[RuneDetailsPopup] Cannot upgrade rune: {reason}");
                ShowUpgradeError(reason);
                return;
            }

            if (RuneUpgradeConfirmationPopup.Instance != null)
            {
                RuneUpgradeConfirmationPopup.Instance.ShowUpgradeConfirmation(currentRune, OnUpgradeConfirmed);
            }
            else
            {
                OnUpgradeConfirmed(true);
            }
        }

        private void OnUpgradeConfirmed(bool confirmed)
        {
            if (!confirmed)
            {
                Debug.Log("[RuneDetailsPopup] Upgrade cancelled by user");
                return;
            }

            if (currentRune == null || RuneUpgradeSystem.Instance == null)
            {
                Debug.LogError("[RuneDetailsPopup] Missing rune or upgrade system!");
                return;
            }

            UpgradeResult result = RuneUpgradeSystem.Instance.AttemptUpgrade(currentRune);

            if (RuneUpgradeResultPopup.Instance != null)
            {
                RuneUpgradeResultPopup.Instance.ShowUpgradeResult(result, currentRune, OnUpgradeResultClosed);
            }
            else
            {
                Debug.Log($"[RuneDetailsPopup] Upgrade result: {result.message}");
                OnUpgradeResultClosed();
            }
        }

        private void OnUpgradeResultClosed()
        {
            UpdateDisplay();
        }

        private void ShowUpgradeError(string errorMessage)
        {
            Debug.LogWarning($"[RuneDetailsPopup] {errorMessage}");
        }

        private void OnSellClicked()
        {
            if (currentRune == null)
            {
                Debug.LogWarning("[RuneDetailsPopup] No rune selected for selling!");
                return;
            }

            if (string.IsNullOrEmpty(currentRuneInstanceId))
            {
                Debug.LogWarning("[RuneDetailsPopup] No rune instance ID available!");
                return;
            }

            if (RuneSellSystem.Instance == null)
            {
                Debug.LogError("[RuneDetailsPopup] RuneSellSystem not found!");
                return;
            }

            if (RuneSellConfirmationPopup.Instance != null)
            {
                RuneSellConfirmationPopup.Instance.ShowSellConfirmation(currentRune, currentRuneInstanceId, OnSellConfirmed);
            }
            else
            {
                Debug.LogWarning("[RuneDetailsPopup] RuneSellConfirmationPopup not found, selling directly");
                OnSellConfirmed(true);
            }
        }

        private void OnSellConfirmed(bool confirmed)
        {
            if (!confirmed)
            {
                return;
            }

            if (currentRune == null || string.IsNullOrEmpty(currentRuneInstanceId))
            {
                Debug.LogError("[RuneDetailsPopup] Missing rune or instance ID!");
                return;
            }

            if (RuneSellSystem.Instance == null)
            {
                Debug.LogError("[RuneDetailsPopup] RuneSellSystem not found!");
                return;
            }

            bool success = RuneSellSystem.Instance.SellRune(currentRune, currentRuneInstanceId);

            if (success)
            {
                Hide();
            }
            else
            {
                Debug.LogError("[RuneDetailsPopup] Failed to sell rune - it may no longer exist in inventory");
            }
        }

        private void OnRemoveClicked()
        {
            if (currentRune == null || currentMonster == null || string.IsNullOrEmpty(currentRuneInstanceId))
            {
                return;
            }

            RuneSlot slot = currentRune.Slot;
            RuneData equippedRune = currentMonster.GetEquippedRune(slot);

            if (equippedRune == null || equippedRune != currentRune)
            {
                return;
            }

            bool success = currentMonster.UnequipRune(slot);

            if (success)
            {
                if (Soulcast.Audio.UIInventorySound.Instance != null)
                {
                    Soulcast.Audio.UIInventorySound.Instance.PlayRuneUnequip();
                }

                RefreshRunePanel(currentMonster);
                Hide();
            }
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

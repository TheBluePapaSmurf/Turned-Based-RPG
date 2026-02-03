using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Soulcast.Combat.Data;
using Soulcast.Inventory.Systems;

namespace Soulcast.Inventory.UI
{
    public class RuneUpgradeConfirmationPopup : MonoBehaviour
    {
        public static RuneUpgradeConfirmationPopup Instance { get; private set; }

        [Header("Panel References")]
        [SerializeField] private GameObject popupPanel;
        [SerializeField] private Button confirmButton;
        [SerializeField] private Button cancelButton;
        [SerializeField] private Button backgroundButton;

        [Header("Display Elements")]
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI currentLevelText;
        [SerializeField] private TextMeshProUGUI nextLevelText;
        [SerializeField] private TextMeshProUGUI successRateText;
        [SerializeField] private TextMeshProUGUI costText;
        [SerializeField] private TextMeshProUGUI warningText;
        [SerializeField] private Image successRateFillBar;

        [Header("Colors")]
        [SerializeField] private Color highSuccessColor = Color.green;
        [SerializeField] private Color mediumSuccessColor = Color.yellow;
        [SerializeField] private Color lowSuccessColor = Color.red;

        private RuneData currentRune;
        private System.Action<bool> onConfirmCallback;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            InitializeButtons();
            Hide();
        }

        private void InitializeButtons()
        {
            if (confirmButton != null)
            {
                confirmButton.onClick.AddListener(OnConfirmClicked);
            }

            if (cancelButton != null)
            {
                cancelButton.onClick.AddListener(OnCancelClicked);
            }

            if (backgroundButton != null)
            {
                backgroundButton.onClick.AddListener(OnCancelClicked);
            }
        }

        public void ShowUpgradeConfirmation(RuneData rune, System.Action<bool> onConfirm)
        {
            if (rune == null)
            {
                Debug.LogWarning("[RuneUpgradeConfirmationPopup] Rune is null!");
                return;
            }

            currentRune = rune;
            onConfirmCallback = onConfirm;

            UpdateDisplay();
            Show();
        }

        private void UpdateDisplay()
        {
            if (currentRune == null || RuneUpgradeSystem.Instance == null) return;

            int cost = RuneUpgradeSystem.Instance.CalculateUpgradeCost(currentRune);
            float successRate = RuneUpgradeSystem.Instance.CalculateSuccessRate(currentRune);

            if (titleText != null)
            {
                titleText.text = $"Upgrade {currentRune.RuneName}?";
            }

            if (currentLevelText != null)
            {
                currentLevelText.text = $"+{currentRune.Level}";
            }

            if (nextLevelText != null)
            {
                nextLevelText.text = $"+{currentRune.Level + 1}";
            }

            if (successRateText != null)
            {
                successRateText.text = $"Succes Kans: {successRate:F1}%";
                
                Color rateColor = successRate >= 70f ? highSuccessColor :
                                 successRate >= 40f ? mediumSuccessColor :
                                 lowSuccessColor;
                successRateText.color = rateColor;
            }

            if (successRateFillBar != null)
            {
                successRateFillBar.fillAmount = successRate / 100f;
                
                Color barColor = successRate >= 70f ? highSuccessColor :
                                successRate >= 40f ? mediumSuccessColor :
                                lowSuccessColor;
                successRateFillBar.color = barColor;
            }

            if (costText != null)
            {
                bool hasEnough = InventoryManager.Instance.HasCurrency(CurrencyType.SoulCoins, cost);
                costText.text = $"Kosten: {cost} Soul Coins";
                costText.color = hasEnough ? Color.white : Color.red;
            }

            if (warningText != null)
            {
                if (successRate < 50f)
                {
                    warningText.gameObject.SetActive(true);
                    warningText.text = "⚠ Lage succes kans! Bij mislukking kan de rune degraderen.";
                }
                else
                {
                    warningText.gameObject.SetActive(false);
                }
            }

            if (confirmButton != null)
            {
                bool canAfford = InventoryManager.Instance.HasCurrency(CurrencyType.SoulCoins, cost);
                confirmButton.interactable = canAfford;
            }
        }

        private void OnConfirmClicked()
        {
            onConfirmCallback?.Invoke(true);
            Hide();
        }

        private void OnCancelClicked()
        {
            onConfirmCallback?.Invoke(false);
            Hide();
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
            onConfirmCallback = null;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }

            if (confirmButton != null)
            {
                confirmButton.onClick.RemoveListener(OnConfirmClicked);
            }

            if (cancelButton != null)
            {
                cancelButton.onClick.RemoveListener(OnCancelClicked);
            }

            if (backgroundButton != null)
            {
                backgroundButton.onClick.RemoveListener(OnCancelClicked);
            }
        }
    }
}

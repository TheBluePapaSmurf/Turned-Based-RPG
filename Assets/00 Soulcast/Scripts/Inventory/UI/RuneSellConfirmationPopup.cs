using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Soulcast.Combat.Data;
using Soulcast.Inventory.Systems;

namespace Soulcast.Inventory.UI
{
    public class RuneSellConfirmationPopup : MonoBehaviour
    {
        public static RuneSellConfirmationPopup Instance { get; private set; }

        [Header("Panel References")]
        [SerializeField] private GameObject popupPanel;
        [SerializeField] private Button confirmButton;
        [SerializeField] private Button cancelButton;
        [SerializeField] private Button backgroundButton;

        [Header("Display Elements")]
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI runeNameText;
        [SerializeField] private TextMeshProUGUI runeLevelText;
        [SerializeField] private TextMeshProUGUI runeRarityText;
        [SerializeField] private TextMeshProUGUI confirmationAndSellText;
        [SerializeField] private Image runeIcon;
        [SerializeField] private Image rarityBackground;

        [Header("Databases")]
        [SerializeField] private RuneRarityDatabase rarityDatabase;
        [SerializeField] private RuneIconDatabase iconDatabase;

        private RuneData currentRune;
        private string currentRuneInstanceId;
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

        public void ShowSellConfirmation(RuneData rune, string runeInstanceId, System.Action<bool> onConfirm)
        {
            if (rune == null)
            {
                Debug.LogWarning("[RuneSellConfirmationPopup] Rune is null!");
                return;
            }

            currentRune = rune;
            currentRuneInstanceId = runeInstanceId;
            onConfirmCallback = onConfirm;

            UpdateDisplay();
            Show();
        }

        private void UpdateDisplay()
        {
            if (currentRune == null || RuneSellSystem.Instance == null) return;

            int sellValue = RuneSellSystem.Instance.CalculateSellValue(currentRune);

            if (titleText != null)
            {
                titleText.text = "Rune Verkopen?";
            }

            if (runeNameText != null)
            {
                runeNameText.text = currentRune.RuneName;
            }

            if (runeLevelText != null)
            {
                runeLevelText.text = $"+{currentRune.Level}";
            }

            if (runeRarityText != null)
            {
                runeRarityText.text = GetRarityDisplayName(currentRune.Rarity);
            }

            if (confirmationAndSellText != null)
            {
                confirmationAndSellText.text = $"Weet je zeker dat je deze rune wilt verkopen?\n\n<color=#FFD700>Je ontvangt {sellValue} Soul Coins</color>";
            }

            if (runeIcon != null && iconDatabase != null)
            {
                Sprite iconSprite = iconDatabase.GetIconForSet(currentRune.SetType);
                if (iconSprite != null)
                {
                    runeIcon.sprite = iconSprite;
                    runeIcon.gameObject.SetActive(true);
                }
                else
                {
                    runeIcon.gameObject.SetActive(false);
                }
            }
        }

        private string GetRarityDisplayName(RuneRarity rarity)
        {
            return rarity switch
            {
                RuneRarity.Common => "Common",
                RuneRarity.Rare => "Rare",
                RuneRarity.Heroic => "Heroic",
                RuneRarity.Legendary => "Legendary",
                RuneRarity.Ancient => "Ancient",
                _ => rarity.ToString()
            };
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
            currentRuneInstanceId = null;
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

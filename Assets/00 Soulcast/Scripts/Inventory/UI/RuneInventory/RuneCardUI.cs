using System;
using Soulcast.Combat.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Soulcast.Inventory.UI
{
    public class RuneCardUI : MonoBehaviour
    {
        public event Action<RuneCardUI> OnClicked;

        [Header("UI References")]
        [SerializeField] private Button button;
        [SerializeField] private Image background;
        [SerializeField] private Image runeIcon;
        [SerializeField] private TextMeshProUGUI setText;
        [SerializeField] private TextMeshProUGUI slotText;
        [SerializeField] private TextMeshProUGUI mainStatText;
        [SerializeField] private TextMeshProUGUI subStatsText;
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private TextMeshProUGUI rarityText;
        [SerializeField] private TextMeshProUGUI equippedText;

        [Header("Colors")]
        [SerializeField] private Color normalColor = new Color(0.08f, 0.07f, 0.1f, 0.96f);
        [SerializeField] private Color selectedColor = new Color(0.34f, 0.21f, 0.02f, 0.98f);
        [SerializeField] private Color equippedColor = new Color(0.12f, 0.17f, 0.22f, 0.98f);
        [SerializeField] private Color textColor = new Color(1f, 0.82f, 0.55f);

        private RuneData rune;
        private string instanceId;
        private bool isEquipped;
        private bool isSelected;

        public RuneData Rune => rune;
        public string InstanceId => instanceId;

        private void Awake()
        {
            EnsureReferences();
            if (button != null)
            {
                button.onClick.AddListener(HandleClick);
            }
        }

        private void OnDestroy()
        {
            if (button != null)
            {
                button.onClick.RemoveListener(HandleClick);
            }
        }

        public void Setup(RuneData runeData, string runeInstanceId, bool equipped, bool selected)
        {
            rune = runeData;
            instanceId = runeInstanceId;
            isEquipped = equipped;
            isSelected = selected;
            UpdateDisplay();
        }

        public void SetSelected(bool selected)
        {
            isSelected = selected;
            UpdateBackground();
        }

        private void UpdateDisplay()
        {
            if (rune == null)
            {
                return;
            }

            if (runeIcon != null)
            {
                runeIcon.sprite = rune.Icon;
                runeIcon.enabled = rune.Icon != null;
            }

            if (setText != null) setText.text = rune.SetType.ToString();
            if (slotText != null) slotText.text = $"Slot {(int)rune.Slot}";
            if (mainStatText != null) mainStatText.text = RuneUIFormatting.FormatRuneStat(rune.MainStat, rune.MainStatValue);
            if (subStatsText != null) subStatsText.text = RuneUIFormatting.FormatSubStats(rune);
            if (levelText != null) levelText.text = $"+{rune.Level}";
            if (rarityText != null)
            {
                rarityText.text = rune.Rarity.ToString();
                rarityText.color = RuneUIFormatting.RarityColor(rune.Rarity);
            }

            if (equippedText != null)
            {
                equippedText.text = isEquipped ? "Equipped" : string.Empty;
                equippedText.gameObject.SetActive(isEquipped);
            }

            UpdateBackground();
        }

        private void UpdateBackground()
        {
            if (background == null)
            {
                return;
            }

            background.color = isSelected ? selectedColor : isEquipped ? equippedColor : normalColor;
        }

        private void HandleClick()
        {
            OnClicked?.Invoke(this);
        }

        private void EnsureReferences()
        {
            if (button == null)
            {
                button = GetComponent<Button>();
                if (button == null)
                {
                    button = gameObject.AddComponent<Button>();
                }
            }

            if (background == null)
            {
                background = GetComponent<Image>();
                if (background == null)
                {
                    background = gameObject.AddComponent<Image>();
                }
            }

            if (setText != null)
            {
                return;
            }

            GameObject contentObject = new GameObject("Rune Card Content", typeof(RectTransform), typeof(VerticalLayoutGroup));
            contentObject.transform.SetParent(transform, false);

            VerticalLayoutGroup layout = contentObject.GetComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(8, 8, 8, 8);
            layout.spacing = 2f;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandHeight = false;

            setText = RuneUIFactory.CreateText(contentObject.transform, "Set", 16, textColor, TextAlignmentOptions.Center);
            slotText = RuneUIFactory.CreateText(contentObject.transform, "Slot", 14, Color.white, TextAlignmentOptions.Center);
            mainStatText = RuneUIFactory.CreateText(contentObject.transform, "Main Stat", 14, Color.white, TextAlignmentOptions.Left);
            subStatsText = RuneUIFactory.CreateText(contentObject.transform, "Sub Stats", 12, new Color(0.86f, 0.78f, 0.65f), TextAlignmentOptions.Left);
            levelText = RuneUIFactory.CreateText(contentObject.transform, "Level", 15, Color.white, TextAlignmentOptions.Center);
            rarityText = RuneUIFactory.CreateText(contentObject.transform, "Rarity", 13, textColor, TextAlignmentOptions.Center);
            equippedText = RuneUIFactory.CreateText(contentObject.transform, "Equipped", 12, new Color(0.55f, 1f, 0.3f), TextAlignmentOptions.Center);
        }
    }
}

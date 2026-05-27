using System;
using Soulcast.Combat.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Soulcast.Inventory.UI
{
    public class RuneSlotUI : MonoBehaviour
    {
        public event Action<int, RuneData> OnSlotSelected;

        [Header("UI References")]
        [SerializeField] private Button button;
        [SerializeField] private Image background;
        [SerializeField] private Image runeIcon;
        [SerializeField] private TextMeshProUGUI slotNumberText;
        [SerializeField] private TextMeshProUGUI setText;
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private TextMeshProUGUI rarityText;
        [SerializeField] private TextMeshProUGUI mainStatText;
        [SerializeField] private TextMeshProUGUI emptyText;
        [SerializeField] private GameObject emptyRoot;
        [SerializeField] private GameObject equippedRoot;

        [Header("Colors")]
        [SerializeField] private Color emptyColor = new Color(0.06f, 0.07f, 0.08f, 0.88f);
        [SerializeField] private Color equippedColor = new Color(0.16f, 0.11f, 0.22f, 0.95f);
        [SerializeField] private Color textColor = new Color(1f, 0.84f, 0.52f);

        private int slotNumber;
        private RuneData currentRune;

        public RuneData CurrentRune => currentRune;
        public int SlotNumber => slotNumber;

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

        public void Setup(int slot, RuneData rune)
        {
            slotNumber = slot;
            currentRune = rune;
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            bool hasRune = currentRune != null;

            if (background != null)
            {
                background.color = hasRune ? equippedColor : emptyColor;
            }

            if (slotNumberText != null)
            {
                slotNumberText.text = $"Slot {slotNumber}";
            }

            if (emptyRoot != null)
            {
                emptyRoot.SetActive(!hasRune);
            }

            if (equippedRoot != null)
            {
                equippedRoot.SetActive(hasRune);
            }

            if (emptyText != null)
            {
                emptyText.text = "Empty";
            }

            if (!hasRune)
            {
                if (runeIcon != null)
                {
                    runeIcon.enabled = false;
                    runeIcon.sprite = null;
                }

                SetText(setText, string.Empty);
                SetText(levelText, string.Empty);
                SetText(rarityText, string.Empty);
                SetText(mainStatText, string.Empty);
                return;
            }

            if (runeIcon != null)
            {
                runeIcon.sprite = currentRune.Icon;
                runeIcon.enabled = currentRune.Icon != null;
            }

            SetText(setText, currentRune.SetType.ToString());
            SetText(levelText, $"+{currentRune.Level}");
            SetText(rarityText, currentRune.Rarity.ToString(), RuneUIFormatting.RarityColor(currentRune.Rarity));
            SetText(mainStatText, RuneUIFormatting.FormatRuneStat(currentRune.MainStat, currentRune.MainStatValue));
        }

        private void HandleClick()
        {
            OnSlotSelected?.Invoke(slotNumber, currentRune);
        }

        private void SetText(TextMeshProUGUI text, string value)
        {
            SetText(text, value, textColor);
        }

        private void SetText(TextMeshProUGUI text, string value, Color color)
        {
            if (text == null)
            {
                return;
            }

            text.text = value;
            text.color = color;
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

            if (slotNumberText != null)
            {
                return;
            }

            GameObject contentObject = new GameObject("Rune Slot Content", typeof(RectTransform), typeof(VerticalLayoutGroup));
            contentObject.transform.SetParent(transform, false);

            VerticalLayoutGroup layout = contentObject.GetComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(8, 8, 8, 8);
            layout.spacing = 2f;
            layout.childControlHeight = true;
            layout.childControlWidth = true;
            layout.childForceExpandHeight = false;

            equippedRoot = contentObject;
            slotNumberText = RuneUIFactory.CreateText(contentObject.transform, "Slot Number", 18, textColor, TextAlignmentOptions.Center);
            setText = RuneUIFactory.CreateText(contentObject.transform, "Rune Set", 17, textColor, TextAlignmentOptions.Center);
            levelText = RuneUIFactory.CreateText(contentObject.transform, "Rune Level", 16, Color.white, TextAlignmentOptions.Center);
            rarityText = RuneUIFactory.CreateText(contentObject.transform, "Rune Rarity", 15, textColor, TextAlignmentOptions.Center);
            mainStatText = RuneUIFactory.CreateText(contentObject.transform, "Main Stat", 14, Color.white, TextAlignmentOptions.Center);

            emptyText = RuneUIFactory.CreateText(contentObject.transform, "Empty Label", 15, new Color(0.78f, 0.72f, 0.62f), TextAlignmentOptions.Center);
            emptyRoot = emptyText.gameObject;
        }
    }
}

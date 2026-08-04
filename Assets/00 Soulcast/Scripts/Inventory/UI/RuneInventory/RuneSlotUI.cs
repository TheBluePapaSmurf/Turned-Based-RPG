using System;
using Soulcast.Combat.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Soulcast.Inventory.UI
{
    [RequireComponent(typeof(Button))]
    public class RuneSlotUI : MonoBehaviour
    {
        private const string EmptyLabel = "Empty";

        public event Action<int, RuneData> OnSlotSelected;

        [Header("UI References")]
        [SerializeField] private Button button;
        [SerializeField] private Image background;
        [SerializeField] private Image rarityBackground;
        [SerializeField] private Image selectionFrame;
        [SerializeField] private Image runeIcon;
        [SerializeField] private TextMeshProUGUI slotNumberText;
        [SerializeField] private TextMeshProUGUI setText;
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private TextMeshProUGUI rarityText;
        [SerializeField] private TextMeshProUGUI mainStatText;
        [SerializeField] private TextMeshProUGUI emptyText;
        [SerializeField] private GameObject emptyRoot;
        [SerializeField] private GameObject equippedRoot;

        [Header("Data")]
        [SerializeField] private RuneRarityDatabase rarityDatabase;

        [Header("Colors")]
        [SerializeField] private Color emptyColor = new Color(0.08f, 0.1f, 0.13f, 0.92f);
        [SerializeField] private Color equippedColor = new Color(0.2f, 0.16f, 0.28f, 0.96f);
        [SerializeField] private Color selectedColor = new Color(0.25f, 0.52f, 0.78f, 0.98f);
        [SerializeField] private Color textColor = new Color(0.88f, 0.96f, 1f);

        private int _slotNumber;
        private RuneData _currentRune;
        private bool _isSelected;

        public RuneData CurrentRune => _currentRune;
        public int SlotNumber => _slotNumber;

        private void Awake()
        {
            ResolveLocalReferences();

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
            _slotNumber = slot;
            _currentRune = rune;
            UpdateDisplay();
        }

        public void SetSelected(bool selected)
        {
            _isSelected = selected;
            UpdateBackground();
        }

        private void UpdateDisplay()
        {
            bool hasRune = _currentRune != null;

            UpdateBackground();
            SetObjectActive(emptyRoot, !hasRune);
            SetObjectActive(equippedRoot, hasRune);

            SetText(slotNumberText, _slotNumber.ToString(), textColor);

            if (emptyText != null)
            {
                emptyText.text = EmptyLabel;
            }

            if (!hasRune)
            {
                ClearRarityBackground();

                if (runeIcon != null)
                {
                    runeIcon.enabled = false;
                    runeIcon.sprite = null;
                }

                SetText(setText, string.Empty, textColor);
                SetText(levelText, string.Empty, textColor);
                SetText(rarityText, string.Empty, textColor);
                SetText(mainStatText, string.Empty, textColor);
                return;
            }

            UpdateRarityBackground(_currentRune);

            if (runeIcon != null)
            {
                runeIcon.sprite = _currentRune.Icon;
                runeIcon.enabled = _currentRune.Icon != null;
                runeIcon.preserveAspect = true;
            }

            SetText(setText, _currentRune.SetType.ToString(), textColor);
            SetText(levelText, RuneUIFormatting.FormatRuneLevel(_currentRune.Level), Color.white);
            SetText(rarityText, RuneUIFormatting.FormatRarityStars(_currentRune.Rarity), RuneUIFormatting.RarityColor(_currentRune.Rarity));
            SetText(mainStatText, RuneUIFormatting.FormatRuneStat(_currentRune.MainStat, _currentRune.MainStatValue), Color.white);
        }

        private void UpdateRarityBackground(RuneData rune)
        {
            if (rarityBackground == null)
            {
                return;
            }

            Sprite raritySprite = rarityDatabase != null
                ? rarityDatabase.GetRarityBackground(rune.Slot, rune.Rarity)
                : null;

            rarityBackground.sprite = raritySprite;
            rarityBackground.color = Color.white;
            rarityBackground.preserveAspect = true;
            rarityBackground.enabled = raritySprite != null;
        }

        private void ClearRarityBackground()
        {
            if (rarityBackground == null)
            {
                return;
            }

            rarityBackground.sprite = null;
            rarityBackground.enabled = false;
        }

        private void UpdateBackground()
        {
            if (background != null)
            {
                background.color = _isSelected ? selectedColor : _currentRune != null ? equippedColor : emptyColor;
            }

            if (selectionFrame != null)
            {
                selectionFrame.gameObject.SetActive(_isSelected);
            }
        }

        private void HandleClick()
        {
            OnSlotSelected?.Invoke(_slotNumber, _currentRune);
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

        private void SetObjectActive(GameObject target, bool active)
        {
            if (target != null)
            {
                target.SetActive(active);
            }
        }

        private void ResolveLocalReferences()
        {
            if (button == null)
            {
                button = GetComponent<Button>();
            }

            if (background == null)
            {
                background = GetComponent<Image>();
            }
        }
    }
}

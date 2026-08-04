using System;
using Soulcast.Combat.Data;
using Soulcast.Combat.Monsters;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Soulcast.Inventory.UI
{
    [RequireComponent(typeof(Button))]
    public class RuneCardUI : MonoBehaviour
    {
        private const string EquippedLabel = "Equipped";
        private const string EmptyOwnerLabel = "";

        public event Action<RuneCardUI> OnClicked;

        [Header("UI References")]
        [SerializeField] private Button button;
        [SerializeField] private Image background;
        [SerializeField] private Image rarityBackground;
        [SerializeField] private Image selectionFrame;
        [SerializeField] private Image runeIcon;
        [SerializeField] private TextMeshProUGUI setText;
        [SerializeField] private TextMeshProUGUI slotText;
        [SerializeField] private TextMeshProUGUI mainStatText;
        [SerializeField] private TextMeshProUGUI subStatsText;
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private TextMeshProUGUI rarityText;
        [SerializeField] private TextMeshProUGUI equippedText;
        [SerializeField] private TextMeshProUGUI ownerText;

        [Header("Data")]
        [SerializeField] private RuneRarityDatabase rarityDatabase;

        [Header("Colors")]
        [SerializeField] private Color normalColor = new Color(0.08f, 0.16f, 0.22f, 0.96f);
        [SerializeField] private Color selectedColor = new Color(0.22f, 0.48f, 0.72f, 0.98f);
        [SerializeField] private Color equippedColor = new Color(0.16f, 0.24f, 0.3f, 0.98f);
        [SerializeField] private Color textColor = new Color(0.88f, 0.96f, 1f);
        [SerializeField] private Color ownerColor = new Color(0.58f, 0.9f, 1f);

        private RuneData _rune;
        private string _instanceId;
        private bool _isEquipped;
        private bool _isSelected;
        private MonsterInstance _owner;

        public RuneData Rune => _rune;
        public string InstanceId => _instanceId;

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

        public void Setup(RuneData runeData, string runeInstanceId, bool equipped, bool selected)
        {
            Setup(runeData, runeInstanceId, equipped, selected, null);
        }

        public void Setup(RuneData runeData, string runeInstanceId, bool equipped, bool selected, MonsterInstance owner)
        {
            _rune = runeData;
            _instanceId = runeInstanceId;
            _isEquipped = equipped;
            _isSelected = selected;
            _owner = owner;
            UpdateDisplay();
        }

        public void SetSelected(bool selected)
        {
            _isSelected = selected;
            UpdateBackground();
        }

        private void UpdateDisplay()
        {
            if (_rune == null)
            {
                ClearDisplay();
                return;
            }

            UpdateRarityBackground(_rune);

            if (runeIcon != null)
            {
                runeIcon.sprite = _rune.Icon;
                runeIcon.enabled = _rune.Icon != null;
                runeIcon.preserveAspect = true;
            }

            SetText(setText, _rune.SetType.ToString(), textColor);
            SetText(slotText, ((int)_rune.Slot).ToString(), textColor);
            SetText(mainStatText, RuneUIFormatting.FormatRuneStat(_rune.MainStat, _rune.MainStatValue), Color.white);
            SetText(subStatsText, RuneUIFormatting.FormatSubStats(_rune), new Color(0.82f, 0.92f, 1f));
            SetText(levelText, RuneUIFormatting.FormatRuneLevel(_rune.Level), Color.white);
            SetText(rarityText, RuneUIFormatting.FormatRarityStars(_rune.Rarity), RuneUIFormatting.RarityColor(_rune.Rarity));

            if (equippedText != null)
            {
                equippedText.text = _isEquipped ? EquippedLabel : string.Empty;
                equippedText.gameObject.SetActive(_isEquipped);
            }

            if (ownerText != null)
            {
                ownerText.text = _owner != null ? _owner.MonsterName : EmptyOwnerLabel;
                ownerText.color = ownerColor;
                ownerText.gameObject.SetActive(_owner != null);
            }

            UpdateBackground();
        }

        private void ClearDisplay()
        {
            ClearRarityBackground();

            if (runeIcon != null)
            {
                runeIcon.sprite = null;
                runeIcon.enabled = false;
            }

            SetText(setText, string.Empty, textColor);
            SetText(slotText, string.Empty, textColor);
            SetText(mainStatText, string.Empty, Color.white);
            SetText(subStatsText, string.Empty, Color.white);
            SetText(levelText, string.Empty, Color.white);
            SetText(rarityText, string.Empty, Color.white);

            if (equippedText != null)
            {
                equippedText.gameObject.SetActive(false);
            }

            if (ownerText != null)
            {
                ownerText.gameObject.SetActive(false);
            }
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
                background.color = _isSelected ? selectedColor : _isEquipped ? equippedColor : normalColor;
            }

            if (selectionFrame != null)
            {
                selectionFrame.gameObject.SetActive(_isSelected);
            }
        }

        private void HandleClick()
        {
            OnClicked?.Invoke(this);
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

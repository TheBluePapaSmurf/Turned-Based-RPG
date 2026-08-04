using System;
using Soulcast.Combat.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Soulcast.Inventory.UI
{
    [RequireComponent(typeof(Button))]
    public class RuneSetFilterRowUI : MonoBehaviour
    {
        private const string AllRunesLabel = "All";
        private const string AllRunesDescription = "All rune sets";

        public event Action<RuneSetType?> OnClicked;

        [Header("UI References")]
        [SerializeField] private Button button;
        [SerializeField] private Image background;
        [SerializeField] private Image iconImage;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI bonusText;
        [SerializeField] private TextMeshProUGUI countText;

        [Header("Colors")]
        [SerializeField] private Color normalColor = new Color(0.44f, 0.51f, 0.56f, 0.9f);
        [SerializeField] private Color selectedColor = new Color(0.62f, 0.79f, 0.93f, 0.98f);
        [SerializeField] private Color textColor = Color.white;
        [SerializeField] private Color bonusColor = new Color(0.64f, 0.9f, 1f);

        private RuneSetType? _setType;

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

        public void Setup(RuneSetType? setType, int count, Sprite icon, string bonusDescription, bool selected)
        {
            _setType = setType;

            if (nameText != null)
            {
                nameText.text = setType.HasValue ? setType.Value.ToString() : AllRunesLabel;
                nameText.color = textColor;
            }

            if (bonusText != null)
            {
                bonusText.text = string.IsNullOrWhiteSpace(bonusDescription)
                    ? AllRunesDescription
                    : bonusDescription;
                bonusText.color = bonusColor;
            }

            if (countText != null)
            {
                countText.text = count.ToString();
                countText.color = textColor;
            }

            if (iconImage != null)
            {
                iconImage.sprite = icon;
                iconImage.enabled = icon != null;
                iconImage.preserveAspect = true;
            }

            SetSelected(selected);
        }

        public void SetSelected(bool selected)
        {
            if (background != null)
            {
                background.color = selected ? selectedColor : normalColor;
            }
        }

        private void HandleClick()
        {
            OnClicked?.Invoke(_setType);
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

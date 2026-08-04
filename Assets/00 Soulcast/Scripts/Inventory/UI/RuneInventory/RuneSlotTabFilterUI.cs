using System;
using Soulcast.Combat.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Soulcast.Inventory.UI
{
    public class RuneSlotTabFilterUI : MonoBehaviour
    {
        private const string AllLabel = "All";

        public event Action<RuneSlot?> OnSlotFilterChanged;

        [Header("Buttons")]
        [SerializeField] private Button allButton;
        [SerializeField] private Button[] slotButtons = new Button[GameConstants.Runes.TotalRuneSlots];

        [Header("Colors")]
        [SerializeField] private Color normalColor = new Color(0.82f, 0.84f, 0.82f, 0.9f);
        [SerializeField] private Color selectedColor = new Color(0.58f, 0.8f, 0.96f, 0.98f);
        [SerializeField] private Color normalTextColor = new Color(0.18f, 0.22f, 0.28f);
        [SerializeField] private Color selectedTextColor = Color.white;

        private RuneSlot? _currentFilter;

        private void Awake()
        {
            SubscribeButtons();
            RefreshVisuals();
        }

        private void OnDestroy()
        {
            UnsubscribeButtons();
        }

        public RuneSlot? GetCurrentFilter()
        {
            return _currentFilter;
        }

        public void SetFilter(RuneSlot? slot)
        {
            _currentFilter = slot;
            RefreshVisuals();
            OnSlotFilterChanged?.Invoke(_currentFilter);
        }

        private void SubscribeButtons()
        {
            if (allButton != null)
            {
                allButton.onClick.AddListener(HandleAllClicked);
            }

            for (int i = 0; i < slotButtons.Length; i++)
            {
                int slotIndex = i;
                if (slotButtons[i] != null)
                {
                    slotButtons[i].onClick.AddListener(() => HandleSlotClicked(slotIndex));
                }
            }
        }

        private void UnsubscribeButtons()
        {
            if (allButton != null)
            {
                allButton.onClick.RemoveListener(HandleAllClicked);
            }

            for (int i = 0; i < slotButtons.Length; i++)
            {
                if (slotButtons[i] != null)
                {
                    slotButtons[i].onClick.RemoveAllListeners();
                }
            }
        }

        private void HandleAllClicked()
        {
            SetFilter(null);
        }

        private void HandleSlotClicked(int slotIndex)
        {
            SetFilter((RuneSlot)(slotIndex + 1));
        }

        private void RefreshVisuals()
        {
            UpdateButton(allButton, !_currentFilter.HasValue, AllLabel);

            for (int i = 0; i < slotButtons.Length; i++)
            {
                RuneSlot slot = (RuneSlot)(i + 1);
                UpdateButton(slotButtons[i], _currentFilter == slot, (i + 1).ToString());
            }
        }

        private void UpdateButton(Button button, bool selected, string label)
        {
            if (button == null)
            {
                return;
            }

            Image image = button.GetComponent<Image>();
            if (image != null)
            {
                image.color = selected ? selectedColor : normalColor;
            }

            TextMeshProUGUI text = button.GetComponentInChildren<TextMeshProUGUI>(true);
            if (text != null)
            {
                text.text = label;
                text.color = selected ? selectedTextColor : normalTextColor;
            }
        }
    }
}

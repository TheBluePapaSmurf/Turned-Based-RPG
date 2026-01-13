using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Soulcast.Combat.Data;
using System;

namespace Soulcast.Inventory.UI
{
    public class RuneSlotFilter : MonoBehaviour
    {
        public event Action<RuneSlot?> OnSlotFilterChanged;

        [Header("Filter Buttons")]
        [SerializeField] private Button allButton;
        [SerializeField] private Button slot1Button;
        [SerializeField] private Button slot2Button;
        [SerializeField] private Button slot3Button;
        [SerializeField] private Button slot4Button;
        [SerializeField] private Button slot5Button;
        [SerializeField] private Button slot6Button;

        [Header("Highlight Colors")]
        [SerializeField] private Color selectedColor = new Color(0.2f, 0.5f, 1f, 1f);
        [SerializeField] private Color normalColor = new Color(0.3f, 0.3f, 0.3f, 1f);

        private RuneSlot? currentFilter = null;
        private Button[] allButtons;

        private void Awake()
        {
            allButtons = new Button[] { allButton, slot1Button, slot2Button, slot3Button, slot4Button, slot5Button, slot6Button };

            if (allButton != null) allButton.onClick.AddListener(() => SetFilter(null));
            if (slot1Button != null) slot1Button.onClick.AddListener(() => SetFilter(RuneSlot.Slot1));
            if (slot2Button != null) slot2Button.onClick.AddListener(() => SetFilter(RuneSlot.Slot2));
            if (slot3Button != null) slot3Button.onClick.AddListener(() => SetFilter(RuneSlot.Slot3));
            if (slot4Button != null) slot4Button.onClick.AddListener(() => SetFilter(RuneSlot.Slot4));
            if (slot5Button != null) slot5Button.onClick.AddListener(() => SetFilter(RuneSlot.Slot5));
            if (slot6Button != null) slot6Button.onClick.AddListener(() => SetFilter(RuneSlot.Slot6));

            SetFilter(null);
        }

        public void SetFilter(RuneSlot? slot)
        {
            if (currentFilter.HasValue && slot.HasValue && currentFilter.Value == slot.Value)
            {
                ResetFilter();
            }
            else
            {
                currentFilter = slot;
                UpdateButtonHighlights();
                OnSlotFilterChanged?.Invoke(currentFilter);
            }
        }

        public RuneSlot? GetCurrentFilter() => currentFilter;

        public void ResetFilter()
        {
            SetFilter(null);
        }

        private void UpdateButtonHighlights()
        {
            UpdateButtonHighlight(allButton, currentFilter == null);
            UpdateButtonHighlight(slot1Button, currentFilter == RuneSlot.Slot1);
            UpdateButtonHighlight(slot2Button, currentFilter == RuneSlot.Slot2);
            UpdateButtonHighlight(slot3Button, currentFilter == RuneSlot.Slot3);
            UpdateButtonHighlight(slot4Button, currentFilter == RuneSlot.Slot4);
            UpdateButtonHighlight(slot5Button, currentFilter == RuneSlot.Slot5);
            UpdateButtonHighlight(slot6Button, currentFilter == RuneSlot.Slot6);
        }

        private void UpdateButtonHighlight(Button button, bool isSelected)
        {
            if (button == null) return;

            Image buttonImage = button.GetComponent<Image>();
            if (buttonImage != null)
            {
                buttonImage.color = isSelected ? selectedColor : normalColor;
            }
        }
    }
}

using System;
using Soulcast.Combat.Data;
using Soulcast.Combat.Monsters;
using UnityEngine;

namespace Soulcast.Inventory.UI
{
    public class RuneEquipmentPanelUI : MonoBehaviour
    {
        public event Action<int, RuneData> OnSlotSelected;

        [Header("Slots")]
        [SerializeField] private Transform slotsContainer;
        [SerializeField] private RuneSlotUI[] slots = new RuneSlotUI[GameConstants.Runes.TotalRuneSlots];

        private MonsterInstance _currentMonster;
        private RuneData _selectedRune;

        private void Awake()
        {
            ResolveSlots();
            SubscribeSlots();
        }

        private void OnDestroy()
        {
            UnsubscribeSlots();
        }

        public void SetMonster(MonsterInstance monster)
        {
            _currentMonster = monster;
            _selectedRune = null;
            Refresh();
        }

        public void SetSelectedRune(RuneData rune)
        {
            _selectedRune = rune;
            UpdateSlotSelection();
        }

        public void Refresh()
        {
            ResolveSlots();

            RuneData[] equippedRunes = _currentMonster?.EquippedRunes;
            for (int i = 0; i < GameConstants.Runes.TotalRuneSlots; i++)
            {
                RuneData rune = equippedRunes != null && i < equippedRunes.Length ? equippedRunes[i] : null;
                if (slots[i] != null)
                {
                    slots[i].Setup(i + 1, rune);
                }
            }

            UpdateSlotSelection();
        }

        private void ResolveSlots()
        {
            if (slotsContainer == null)
            {
                slotsContainer = transform;
            }

            if (slots == null || slots.Length != GameConstants.Runes.TotalRuneSlots)
            {
                slots = new RuneSlotUI[GameConstants.Runes.TotalRuneSlots];
            }

            RuneSlotUI[] discoveredSlots = slotsContainer.GetComponentsInChildren<RuneSlotUI>(true);
            for (int i = 0; i < Mathf.Min(GameConstants.Runes.TotalRuneSlots, discoveredSlots.Length); i++)
            {
                if (slots[i] == null)
                {
                    slots[i] = discoveredSlots[i];
                }
            }
        }

        private void SubscribeSlots()
        {
            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i] == null)
                {
                    Debug.LogWarning($"[RuneEquipmentPanelUI] Rune slot {i + 1} is not assigned.");
                    continue;
                }

                slots[i].OnSlotSelected -= HandleSlotSelected;
                slots[i].OnSlotSelected += HandleSlotSelected;
            }
        }

        private void UnsubscribeSlots()
        {
            if (slots == null)
            {
                return;
            }

            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i] != null)
                {
                    slots[i].OnSlotSelected -= HandleSlotSelected;
                }
            }
        }

        private void UpdateSlotSelection()
        {
            if (slots == null)
            {
                return;
            }

            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i] != null)
                {
                    slots[i].SetSelected(_selectedRune != null && slots[i].CurrentRune == _selectedRune);
                }
            }
        }

        private void HandleSlotSelected(int slotNumber, RuneData rune)
        {
            _selectedRune = rune;
            UpdateSlotSelection();
            OnSlotSelected?.Invoke(slotNumber, rune);
        }
    }
}

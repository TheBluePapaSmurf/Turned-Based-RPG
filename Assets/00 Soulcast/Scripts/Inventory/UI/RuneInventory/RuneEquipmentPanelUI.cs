using System;
using Soulcast.Combat.Data;
using Soulcast.Combat.Monsters;
using UnityEngine;
using UnityEngine.UI;

namespace Soulcast.Inventory.UI
{
    public class RuneEquipmentPanelUI : MonoBehaviour
    {
        public event Action<int, RuneData> OnSlotSelected;

        [Header("Slots")]
        [SerializeField] private Transform slotsContainer;
        [SerializeField] private RuneSlotUI slotPrefab;
        [SerializeField] private RuneSlotUI[] slots = new RuneSlotUI[6];

        private MonsterInstance currentMonster;

        private void Awake()
        {
            EnsureSlots();
        }

        public void SetMonster(MonsterInstance monster)
        {
            currentMonster = monster;
            Refresh();
        }

        public void Refresh()
        {
            EnsureSlots();

            RuneData[] equippedRunes = currentMonster?.EquippedRunes;
            for (int i = 0; i < 6; i++)
            {
                RuneData rune = equippedRunes != null && i < equippedRunes.Length ? equippedRunes[i] : null;
                if (slots[i] != null)
                {
                    slots[i].Setup(i + 1, rune);
                }
            }
        }

        private void EnsureSlots()
        {
            if (slotsContainer == null)
            {
                slotsContainer = transform;
            }

            RuneSlotUI[] discoveredSlots = slotsContainer.GetComponentsInChildren<RuneSlotUI>(true);
            for (int i = 0; i < Mathf.Min(6, discoveredSlots.Length); i++)
            {
                if (slots[i] == null)
                {
                    slots[i] = discoveredSlots[i];
                }
            }

            GridLayoutGroup grid = slotsContainer.GetComponent<GridLayoutGroup>();
            if (grid == null)
            {
                grid = slotsContainer.gameObject.AddComponent<GridLayoutGroup>();
                grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
                grid.constraintCount = 2;
                grid.cellSize = new Vector2(150f, 118f);
                grid.spacing = new Vector2(8f, 8f);
            }

            for (int i = 0; i < 6; i++)
            {
                if (slots[i] == null)
                {
                    slots[i] = CreateSlot(i + 1);
                }

                if (slots[i] != null)
                {
                    slots[i].OnSlotSelected -= HandleSlotSelected;
                    slots[i].OnSlotSelected += HandleSlotSelected;
                }
            }
        }

        private RuneSlotUI CreateSlot(int slotNumber)
        {
            RuneSlotUI slot = null;
            if (slotPrefab != null)
            {
                slot = Instantiate(slotPrefab, slotsContainer);
            }
            else
            {
                GameObject slotObject = new GameObject($"Rune Slot {slotNumber}", typeof(RectTransform), typeof(Image), typeof(Button), typeof(RuneSlotUI));
                slotObject.transform.SetParent(slotsContainer, false);
                slot = slotObject.GetComponent<RuneSlotUI>();
            }

            slot.Setup(slotNumber, null);
            return slot;
        }

        private void HandleSlotSelected(int slotNumber, RuneData rune)
        {
            OnSlotSelected?.Invoke(slotNumber, rune);
        }
    }
}

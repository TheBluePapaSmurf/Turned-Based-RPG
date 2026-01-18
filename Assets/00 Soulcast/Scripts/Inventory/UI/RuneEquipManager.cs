using UnityEngine;
using UnityEngine.EventSystems;
using Soulcast.Combat.Monsters;
using Soulcast.Combat.Data;
using Soulcast.Audio;

namespace Soulcast.Inventory.UI
{
    public class RuneEquipManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private RunePanelMonsterSelector monsterSelector;
        [SerializeField] private MonsterRunePanel runePanel;

        [Header("Double Click Settings")]
        [SerializeField] private float doubleClickTimeThreshold = 0.3f;

        private float lastClickTime;
        private RuneData lastClickedRune;
        private int lastClickedSlotIndex = -1;

        private void Awake()
        {
            if (runePanel != null)
            {
                runePanel.OnRuneSlotClicked += HandleRuneSlotClicked;
            }
        }

        private void OnDestroy()
        {
            if (runePanel != null)
            {
                runePanel.OnRuneSlotClicked -= HandleRuneSlotClicked;
            }
        }

        public void HandleRuneItemDoubleClick(RuneData rune, string runeInstanceId)
        {
            if (rune == null)
            {
                Debug.LogWarning("[RuneEquipManager] Cannot equip null rune!");
                return;
            }

            MonsterInstance selectedMonster = GetSelectedMonster();
            if (selectedMonster == null)
            {
                Debug.LogWarning("[RuneEquipManager] No monster selected! Please select a monster first.");
                return;
            }

            EquipRuneToMonster(selectedMonster, rune, runeInstanceId);
        }

        public void UnequipRuneByDrag(int slotIndex)
        {
            UnequipRuneFromSlot(slotIndex);
        }

        private void HandleRuneSlotClicked(int slotIndex)
        {
            float currentTime = Time.realtimeSinceStartup;
            bool isDoubleClick = (currentTime - lastClickTime) < doubleClickTimeThreshold && 
                               lastClickedSlotIndex == slotIndex;

            if (isDoubleClick)
            {
                UnequipRuneFromSlot(slotIndex);
                lastClickTime = 0f;
                lastClickedSlotIndex = -1;
            }
            else
            {
                lastClickTime = currentTime;
                lastClickedSlotIndex = slotIndex;
            }
        }

        private void EquipRuneToMonster(MonsterInstance monster, RuneData rune, string runeInstanceId)
        {
            if (monster == null || rune == null)
            {
                return;
            }

            int slotIndex = (int)rune.Slot - 1;

            if (slotIndex < 0 || slotIndex >= 6)
            {
                Debug.LogError($"[RuneEquipManager] Invalid rune slot: {rune.Slot}");
                return;
            }

            RuneData currentlyEquippedRune = monster.EquippedRunes[slotIndex];
            if (currentlyEquippedRune != null)
            {
                Debug.Log($"[RuneEquipManager] Unequipping existing rune from slot {rune.Slot}");
                monster.UnequipRune(rune.Slot);
            }

            bool success = monster.EquipRune(rune);

            if (success)
            {
                Debug.Log($"[RuneEquipManager] Equipped {rune.RuneName} to {monster.MonsterName} in slot {rune.Slot}");

                if (UIInventorySound.Instance != null)
                {
                    UIInventorySound.Instance.PlayRuneEquip();
                }
                
                if (runePanel != null)
                {
                    runePanel.UpdateRunes(monster);
                }
            }
            else
            {
                Debug.LogError($"[RuneEquipManager] Failed to equip rune {rune.RuneName}");
            }
        }

        private void UnequipRuneFromSlot(int slotIndex)
        {
            MonsterInstance selectedMonster = GetSelectedMonster();
            if (selectedMonster == null)
            {
                Debug.LogWarning("[RuneEquipManager] No monster selected!");
                return;
            }

            RuneSlot slot = (RuneSlot)(slotIndex + 1);
            RuneData equippedRune = selectedMonster.GetEquippedRune(slot);

            if (equippedRune == null)
            {
                Debug.Log($"[RuneEquipManager] Slot {slot} is already empty.");
                return;
            }

            bool success = selectedMonster.UnequipRune(slot);

            if (success)
            {
                Debug.Log($"[RuneEquipManager] Unequipped {equippedRune.RuneName} from {selectedMonster.MonsterName} slot {slot}");

                if (UIInventorySound.Instance != null)
                {
                    UIInventorySound.Instance.PlayRuneUnequip();
                }
                
                if (runePanel != null)
                {
                    runePanel.UpdateRunes(selectedMonster);
                }
            }
            else
            {
                Debug.LogError($"[RuneEquipManager] Failed to unequip rune from slot {slot}");
            }
        }

        private MonsterInstance GetSelectedMonster()
        {
            if (monsterSelector != null)
            {
                return monsterSelector.GetCurrentlySelectedMonster();
            }

            Debug.LogError("[RuneEquipManager] MonsterSelector reference is missing!");
            return null;
        }
    }
}

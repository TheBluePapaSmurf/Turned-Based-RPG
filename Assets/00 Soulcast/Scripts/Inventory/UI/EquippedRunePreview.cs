using UnityEngine;
using TMPro;
using Soulcast.Combat.Monsters;

namespace Soulcast.Inventory.UI
{
    public class EquippedRunePreview : MonoBehaviour
    {
        [Header("Rune Slot References")]
        [SerializeField] private MonsterRuneSlot[] runeSlots = new MonsterRuneSlot[6];

        [Header("Optional Header")]
        [SerializeField] private TextMeshProUGUI headerText;

        private MonsterInstance currentMonster;

        private void Start()
        {
            if (headerText != null)
            {
                headerText.text = "Equipped Runes";
            }
        }

        public void ShowMonsterRunes(MonsterInstance monster)
        {
            currentMonster = monster;

            if (monster == null)
            {
                ClearAllSlots();
                return;
            }

            var equippedRunes = monster.EquippedRunes;

            for (int i = 0; i < runeSlots.Length; i++)
            {
                if (runeSlots[i] != null)
                {
                    int slotNumber = i + 1;
                    
                    if (equippedRunes != null && i < equippedRunes.Length && equippedRunes[i] != null)
                    {
                        runeSlots[i].SetRune(equippedRunes[i], slotNumber);
                    }
                    else
                    {
                        runeSlots[i].SetRune(null, slotNumber);
                    }
                }
            }
        }

        public void ClearAllSlots()
        {
            for (int i = 0; i < runeSlots.Length; i++)
            {
                if (runeSlots[i] != null)
                {
                    runeSlots[i].SetRune(null, i + 1);
                }
            }
        }

        public void RefreshDisplay()
        {
            if (currentMonster != null)
            {
                ShowMonsterRunes(currentMonster);
            }
        }
    }
}

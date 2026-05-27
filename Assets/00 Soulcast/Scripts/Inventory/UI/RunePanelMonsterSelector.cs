using UnityEngine;
using System;
using Soulcast.Combat.Monsters;

namespace Soulcast.Inventory.UI
{
    [Obsolete("Replaced by new RuneInventoryPanelUI.")]
    public class RunePanelMonsterSelector : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private MonsterHeaderDisplay monsterHeader;
        [SerializeField] private MonsterRunePanel runePanel;

        private MonsterInstance currentMonster;

        private void OnEnable()
        {
        }

        private void OnDisable()
        {
        }

        private void OnMonsterSelected(MonsterInstance monster)
        {
            if (monster == null)
            {
                Debug.LogWarning("[RunePanelMonsterSelector] Selected monster is null!");
                return;
            }

            currentMonster = monster;
            UpdateMonsterHeader(monster);
            UpdateRunePanel(monster);

            Debug.Log($"[RunePanelMonsterSelector] Monster selected: {monster.MonsterData.MonsterName} - Lv.{monster.CurrentLevel}");
        }

        private void UpdateMonsterHeader(MonsterInstance monster)
        {
            if (monsterHeader != null)
            {
                monsterHeader.UpdateDisplay(monster);
            }
        }

        private void UpdateRunePanel(MonsterInstance monster)
        {
            if (runePanel != null)
            {
                runePanel.UpdateRunes(monster);
            }
        }

        public MonsterInstance GetCurrentlySelectedMonster()
        {
            return currentMonster;
        }
    }
}

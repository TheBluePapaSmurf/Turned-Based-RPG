using UnityEngine;
using Soulcast.Combat.Monsters;

namespace Soulcast.Inventory.UI
{
    public class RunePanelMonsterSelector : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private MonsterSelectionScrollView monsterScrollView;
        [SerializeField] private MonsterHeaderDisplay monsterHeader;
        [SerializeField] private MonsterRunePanel runePanel;

        private void OnEnable()
        {
            if (monsterScrollView != null)
            {
                monsterScrollView.OnMonsterSelected += OnMonsterSelected;
            }
        }

        private void OnDisable()
        {
            if (monsterScrollView != null)
            {
                monsterScrollView.OnMonsterSelected -= OnMonsterSelected;
            }
        }

        private void Start()
        {
            RefreshMonsterList();
        }

        public void RefreshMonsterList()
        {
            if (monsterScrollView != null)
            {
                monsterScrollView.RefreshMonsterList();
            }
        }

        public void SyncWithSelectedMonster(MonsterInstance monster)
        {
            if (monsterScrollView != null && monster != null)
            {
                monsterScrollView.SelectMonsterSilently(monster);
                UpdateMonsterHeader(monster);
                UpdateRunePanel(monster);
            }
        }

        private void OnMonsterSelected(MonsterInstance monster)
        {
            if (monster == null)
            {
                Debug.LogWarning("[RunePanelMonsterSelector] Selected monster is null!");
                return;
            }

            UpdateMonsterHeader(monster);
            UpdateRunePanel(monster);

            MonsterRightPanelController panelController = GetComponentInParent<MonsterRightPanelController>();
            if (panelController != null)
            {
                panelController.SetMonster(monster);
            }

            Debug.Log($"[RunePanelMonsterSelector] Selected: {monster.MonsterData.MonsterName} - Lv.{monster.CurrentLevel}");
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
            if (monsterScrollView != null)
            {
                return monsterScrollView.GetCurrentlySelectedMonster();
            }

            return null;
        }
    }
}

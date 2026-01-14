using UnityEngine;
using Soulcast.Combat.Monsters;

namespace Soulcast.Inventory.UI
{
    public class MonsterRightPanelController : MonoBehaviour
    {
        [Header("Tab System")]
        [SerializeField] private MonsterDetailsTabs tabsController;

        [Header("Panel Components")]
        [SerializeField] private MonsterInfoPanel infoPanel;
        [SerializeField] private MonsterSkillPanel skillPanel;
        [SerializeField] private MonsterRunePanel runePanel;
        [SerializeField] private RunePanelMonsterSelector runePanelMonsterSelector;

        private MonsterInstance currentMonster;

        private void Awake()
        {
            if (tabsController != null)
            {
                tabsController.OnTabChanged += HandleTabChanged;
            }

            if (runePanel != null)
            {
                runePanel.OnRuneSlotClicked += HandleRuneSlotClicked;
            }
        }

        public void SetMonster(MonsterInstance monster)
        {
            currentMonster = monster;
            
            if (runePanelMonsterSelector != null)
            {
                runePanelMonsterSelector.SyncWithSelectedMonster(monster);
            }
            
            RefreshCurrentPanel();
        }

        public void ResetToDefaultState()
        {
            if (tabsController != null)
            {
                tabsController.ResetToDefaultTab();
            }
        }

        private void HandleTabChanged(MonsterDetailsTabs.TabType newTab)
        {
            RefreshCurrentPanel();
        }

        private void RefreshCurrentPanel()
        {
            if (currentMonster == null) return;

            if (tabsController == null) return;

            var currentTab = tabsController.GetCurrentTab();

            switch (currentTab)
            {
                case MonsterDetailsTabs.TabType.Info:
                    if (infoPanel != null)
                        infoPanel.UpdateMonsterInfo(currentMonster);
                    break;

                case MonsterDetailsTabs.TabType.Skill:
                    if (skillPanel != null)
                        skillPanel.UpdateSkills(currentMonster);
                    break;

                case MonsterDetailsTabs.TabType.Awaken:
                    break;

                case MonsterDetailsTabs.TabType.Rune:
                    if (runePanel != null)
                        runePanel.UpdateRunes(currentMonster);
                    break;
            }
        }

        private void HandleRuneSlotClicked(int slotIndex)
        {
            Debug.Log($"Rune slot {slotIndex + 1} clicked");
        }

        public void ClearMonster()
        {
            currentMonster = null;
            
            if (tabsController != null)
                tabsController.ResetToDefaultTab();
            
            if (infoPanel != null)
                infoPanel.UpdateMonsterInfo(null);
            
            if (skillPanel != null)
                skillPanel.UpdateSkills(null);
            
            if (runePanel != null)
                runePanel.UpdateRunes(null);
        }

        private void OnDestroy()
        {
            if (tabsController != null)
            {
                tabsController.OnTabChanged -= HandleTabChanged;
            }

            if (runePanel != null)
            {
                runePanel.OnRuneSlotClicked -= HandleRuneSlotClicked;
            }
        }
    }
}

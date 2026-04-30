using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections.Generic;
using Soulcast.Combat;
using Soulcast.Combat.Monsters;
using Soulcast.Combat.Data;
using Soulcast.UI;

namespace Soulcast.Inventory.UI
{
    public class MonsterInventoryUI : MonoBehaviour
    {
        public static MonsterInventoryUI Instance { get; private set; }
        
        public static event Action<MonsterInstance> OnMonsterSelected;

        [Header("Tab Panels")]
        [SerializeField] private GameObject monstersPanel;

        [Header("Tab Buttons")]
        [SerializeField] private Button infoTabButton;
        [SerializeField] private Button skillTabButton;
        [SerializeField] private Button awakenTabButton;
        [SerializeField] private Button monsterRuneTabButton;

        [Header("Tab Highlights")]
        [SerializeField] private GameObject infoTabHighlight;
        [SerializeField] private GameObject skillTabHighlight;
        [SerializeField] private GameObject awakenTabHighlight;
        [SerializeField] private GameObject monsterRuneTabHighlight;

        [Header("Content Panels")]
        [SerializeField] private GameObject infoPanel;
        [SerializeField] private GameObject skillPanel;
        [SerializeField] private GameObject awakenPanel;
        [SerializeField] private GameObject monsterRunePanel;

        [Header("Evolve")]
        [SerializeField] private MonsterEvolvePanel monsterEvolvePanel;

        [Header("Monster List")]
        [SerializeField] private Transform monsterListContent;
        [SerializeField] private GameObject monsterItemPrefab;

        [Header("Skills List")]
        [SerializeField] private Transform skillListContent;
        [SerializeField] private GameObject skillItemPrefab;

        [Header("Monster Details")]
        [SerializeField] private MonsterRightPanelController monsterRightPanelController;
        [SerializeField] private GameObject monsterLeftPanel;
        [SerializeField] private GameObject monsterRuneSlots;
        [SerializeField] private Monster3DPreview monster3DPreview;
        [SerializeField] private EquippedRunePreview equippedRunePreview;

        private List<GameObject> monsterListItems = new List<GameObject>();
        private List<GameObject> skillListItems = new List<GameObject>();

        private MonsterInstance selectedMonster;

        public enum TabType
        {
            Info,
            Skills,
            Awaken,
            MonsterRune
        }

        private TabType currentTab = TabType.Info;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Debug.LogWarning("[InventoryUI] Multiple InventoryUI instances detected!");
            }

            SetupTabButtons();
        }

        private void OnEnable()
        {
            InventoryManager.OnMonsterAdded += OnMonsterChanged;
            InventoryManager.OnMonsterRemoved += OnMonsterRemoved;
            InventoryManager.OnSkillCollected += OnSkillCollected;
            InventoryManager.OnMonsterEvolved += OnMonsterEvolved;
        }

        private void OnDisable()
        {
            InventoryManager.OnMonsterAdded -= OnMonsterChanged;
            InventoryManager.OnMonsterRemoved -= OnMonsterRemoved;
            InventoryManager.OnSkillCollected -= OnSkillCollected;
            InventoryManager.OnMonsterEvolved -= OnMonsterEvolved;
        }

        private void Start()
        {
            RefreshAllLists();
            
            if (monsterRightPanelController == null)
            {
                monsterRightPanelController = GetComponentInChildren<MonsterRightPanelController>(true);
                if (monsterRightPanelController == null)
                {
                    Debug.LogWarning("[InventoryUI] MonsterRightPanelController not found! Make sure it exists in the scene hierarchy.");
                }
            }

            ShowMonstersTab();
            SwitchTab(TabType.Info);
        }

        private void SetupTabButtons()
        {
            if (infoTabButton != null)
                infoTabButton.onClick.AddListener(() => SwitchTab(TabType.Info));

            if (skillTabButton != null)
                skillTabButton.onClick.AddListener(() => SwitchTab(TabType.Skills));

            if (awakenTabButton != null)
                awakenTabButton.onClick.AddListener(() => SwitchTab(TabType.Awaken));

            if (monsterRuneTabButton != null)
                monsterRuneTabButton.onClick.AddListener(() => SwitchTab(TabType.MonsterRune));
        }

        public void SwitchTab(TabType tab)
        {
            currentTab = tab;

            if (infoPanel != null)
                infoPanel.SetActive(tab == TabType.Info);

            if (skillPanel != null)
                skillPanel.SetActive(tab == TabType.Skills);

            if (awakenPanel != null)
            {
                awakenPanel.SetActive(tab == TabType.Awaken);

                if (tab == TabType.Awaken)
                {
                    CanvasGroup awakenCanvasGroup = awakenPanel.GetComponent<CanvasGroup>();
                    if (awakenCanvasGroup != null)
                    {
                        awakenCanvasGroup.alpha = 1f;
                        awakenCanvasGroup.interactable = true;
                        awakenCanvasGroup.blocksRaycasts = true;
                    }
                }
            }

            if (monsterRunePanel != null)
                monsterRunePanel.SetActive(tab == TabType.MonsterRune);

            UpdateTabHighlights(tab);
            UpdateMonster3DDisplayVisibility(tab);
            
            if (monsterRightPanelController != null && selectedMonster != null)
            {
                monsterRightPanelController.SetMonster(selectedMonster);
            }
            
            if (tab == TabType.MonsterRune && selectedMonster != null)
            {
                OnMonsterSelected?.Invoke(selectedMonster);
            }

            if (tab == TabType.Awaken && monsterEvolvePanel != null && selectedMonster != null)
            {
                monsterEvolvePanel.SetMonster(selectedMonster);
            }
        }

        private void UpdateMonster3DDisplayVisibility(TabType tab)
        {
            if (monster3DPreview != null)
            {
                bool shouldShow = tab != TabType.MonsterRune;
                monster3DPreview.gameObject.SetActive(shouldShow);
                
                if (shouldShow && selectedMonster != null)
                {
                    monster3DPreview.ShowMonster(selectedMonster);
                    Debug.Log($"[MonsterInventoryUI] Refreshing 3D preview for: {selectedMonster.MonsterName}");
                }
                
                Debug.Log($"[MonsterInventoryUI] Monster3DDisplay {(shouldShow ? "enabled" : "disabled")} for tab: {tab}");
            }
        }

        private void UpdateTabHighlights(TabType tab)
        {
            if (infoTabHighlight != null)
                infoTabHighlight.SetActive(tab == TabType.Info);

            if (skillTabHighlight != null)
                skillTabHighlight.SetActive(tab == TabType.Skills);

            if (awakenTabHighlight != null)
                awakenTabHighlight.SetActive(tab == TabType.Awaken);

            if (monsterRuneTabHighlight != null)
                monsterRuneTabHighlight.SetActive(tab == TabType.MonsterRune);
        }

        public void OnInventoryOpened()
        {
            ShowMonstersTab();
        }

        private void ShowMonstersTab()
        {
            monstersPanel.SetActive(true);
            
            RefreshMonsterList();
            
            if (monsterLeftPanel != null)
            {
                monsterLeftPanel.SetActive(true);
            }
            
            if (monsterRuneSlots != null)
                monsterRuneSlots.SetActive(false);
            
            SelectFirstMonster();
        }

        private void RefreshAllLists()
        {
            RefreshMonsterList();
            RefreshSkillList();
        }

        private void RefreshMonsterList()
        {
            foreach (var item in monsterListItems)
            {
                Destroy(item);
            }
            monsterListItems.Clear();

            var monsters = InventoryManager.Instance.GetAllMonsters();
            foreach (var monster in monsters)
            {
                CreateMonsterListItem(monster);
            }
        }

        private void CreateMonsterListItem(MonsterInstance monster)
        {
            if (monsterItemPrefab == null)
            {
                Debug.LogWarning("[InventoryUI] MonsterItemPrefab is null!");
                return;
            }

            GameObject item = Instantiate(monsterItemPrefab, monsterListContent);
            monsterListItems.Add(item);

            MonsterItem monsterItem = item.GetComponent<MonsterItem>();
            if (monsterItem != null)
            {
                monsterItem.Setup(monster);
            }
            else
            {
                Debug.LogError("[InventoryUI] MonsterItemPrefab missing MonsterItem component!");
            }
        }

        private void RefreshSkillList()
        {
            foreach (var item in skillListItems)
            {
                Destroy(item);
            }
            skillListItems.Clear();

            var skills = InventoryManager.Instance.CollectedSkills;
            foreach (var skillId in skills)
            {
                CreateSkillListItem(skillId);
            }
        }

        private void CreateSkillListItem(string skillId)
        {
            if (skillItemPrefab == null)
            {
                Debug.LogWarning("[InventoryUI] SkillItemPrefab is null!");
                return;
            }

            GameObject item = Instantiate(skillItemPrefab, skillListContent);
            skillListItems.Add(item);

            SkillItem skillItem = item.GetComponent<SkillItem>();
            if (skillItem != null)
            {
                skillItem.Setup(skillId);
            }
            else
            {
                Debug.LogError("[InventoryUI] SkillItemPrefab missing SkillItem component!");
            }
        }

        private void SelectMonster(MonsterInstance monster)
        {
            selectedMonster = monster;
            ShowMonsterDetails(monster);
        }

        public void ShowMonsterDetails(MonsterInstance monster)
        {
            Debug.Log($"[MonsterInventoryUI] ShowMonsterDetails called for: {monster?.MonsterName}");
            
            if (monsterRightPanelController == null)
            {
                Debug.LogWarning("[MonsterInventoryUI] MonsterRightPanelController is not assigned!");
                return;
            }

            selectedMonster = monster;
            monsterRightPanelController.gameObject.SetActive(true);
            monsterRightPanelController.SetMonster(monster);
            HighlightSelectedMonsterInList(monster);

            if (monster3DPreview != null)
            {
                Debug.Log("[MonsterInventoryUI] Updating 3D preview");
                monster3DPreview.ShowMonster(monster);
            }
            else
            {
                Debug.LogWarning("[MonsterInventoryUI] monster3DPreview is null!");
            }

            if (equippedRunePreview != null)
            {
                Debug.Log("[MonsterInventoryUI] Updating rune preview");
                equippedRunePreview.ShowMonsterRunes(monster);
            }
            else
            {
                Debug.LogWarning("[MonsterInventoryUI] equippedRunePreview is null!");
            }

            if (currentTab == TabType.Awaken && monsterEvolvePanel != null)
            {
                monsterEvolvePanel.SetMonster(monster);
            }
            
            OnMonsterSelected?.Invoke(monster);
        }

        private void SelectFirstMonster()
        {
            var monsters = InventoryManager.Instance.GetAllMonsters();
            
            if (monsters.Count > 0)
            {
                selectedMonster = monsters[0];
                ShowMonsterDetails(selectedMonster);
                HighlightSelectedMonsterInList(selectedMonster);
            }
            else
            {
                selectedMonster = null;
                if (monsterRightPanelController != null)
                {
                    monsterRightPanelController.gameObject.SetActive(false);
                }
            }
        }

        private void HighlightSelectedMonsterInList(MonsterInstance monster)
        {
            if (monster == null) return;

            foreach (var item in monsterListItems)
            {
                if (item == null) continue;

                MonsterItem monsterItem = item.GetComponent<MonsterItem>();
                if (monsterItem != null)
                {
                    bool isSelected = monsterItem.GetMonsterInstance()?.InstanceId == monster.InstanceId;
                    
                    Image background = item.GetComponent<Image>();
                    if (background != null)
                    {
                        background.color = isSelected ? new Color(0.4f, 0.6f, 1f, 1f) : new Color(0.2f, 0.2f, 0.25f, 1f);
                    }
                }
            }
        }

        private void OnMonsterChanged(MonsterInstance monster)
        {
            string previouslySelectedId = selectedMonster?.InstanceId;
            RefreshMonsterList();
            
            if (!string.IsNullOrEmpty(previouslySelectedId))
            {
                var previousMonster = InventoryManager.Instance.GetMonsterByInstanceId(previouslySelectedId);
                if (previousMonster != null)
                {
                    SelectMonster(previousMonster);
                }
                else
                {
                    SelectFirstMonster();
                }
            }
            else
            {
                SelectFirstMonster();
            }
        }

        private void OnMonsterRemoved(string instanceId)
        {
            RefreshMonsterList();
            if (selectedMonster?.InstanceId == instanceId)
            {
                selectedMonster = null;
                if (monsterRightPanelController != null)
                    monsterRightPanelController.gameObject.SetActive(false);
            }
        }

        private void OnSkillCollected(string skillId)
        {
            RefreshSkillList();
        }

        /// <summary>Handles the monster evolved event by refreshing the UI with the evolved monster's data.</summary>
        private void OnMonsterEvolved(MonsterInstance evolvedMonster)
        {
            RefreshMonsterList();

            if (selectedMonster?.InstanceId == evolvedMonster.InstanceId)
            {
                ShowMonsterDetails(evolvedMonster);
            }
        }
    }
}

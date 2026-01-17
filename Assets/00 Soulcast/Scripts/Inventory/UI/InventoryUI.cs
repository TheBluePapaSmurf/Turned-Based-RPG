using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using Soulcast.Combat;
using Soulcast.Combat.Monsters;
using Soulcast.Combat.Data;
using Soulcast.UI;

namespace Soulcast.Inventory.UI
{
    public class InventoryUI : MonoBehaviour
    {
        public static InventoryUI Instance { get; private set; }

        [Header("Currency Display")]
        [SerializeField] private TextMeshProUGUI soulCoinsText;
        [SerializeField] private TextMeshProUGUI crystalsText;

        [Header("Tab Buttons")]
        [SerializeField] private Button monstersTabButton;
        [SerializeField] private Button skillsTabButton;
        [SerializeField] private Button runesTabButton;
        [SerializeField] private Button summonTabButton;
        [SerializeField] private Button materialsTabButton;
        [SerializeField] private Button teamTabButton;

        [Header("Tab Panels")]
        [SerializeField] private GameObject monstersPanel;
        [SerializeField] private GameObject skillsPanel;
        [SerializeField] private GameObject runesPanel;
        [SerializeField] private GameObject summonPanel;
        [SerializeField] private GameObject materialsPanel;
        [SerializeField] private TeamCompositionUI teamPanel;

        [Header("Monster List")]
        [SerializeField] private Transform monsterListContent;
        [SerializeField] private GameObject monsterItemPrefab;

        [Header("Skills List")]
        [SerializeField] private Transform skillListContent;
        [SerializeField] private GameObject skillItemPrefab;

        [Header("Rune List")]
        [SerializeField] private Transform runeListContent;
        [SerializeField] private GameObject runeItemPrefab;
        [SerializeField] private RuneRarityDatabase runeRarityDatabase;

        [Header("Material List")]
        [SerializeField] private Transform materialListContent;
        [SerializeField] private GameObject materialItemPrefab;

        [Header("Monster Details")]
        [SerializeField] private MonsterRightPanelController monsterRightPanelController;
        [SerializeField] private GameObject monsterLeftPanel;
        [SerializeField] private GameObject monsterRuneSlots;

        private List<GameObject> monsterListItems = new List<GameObject>();
        private List<GameObject> skillListItems = new List<GameObject>();
        private List<GameObject> runeListItems = new List<GameObject>();
        private List<GameObject> materialListItems = new List<GameObject>();

        private MonsterInstance selectedMonster;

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
        }

        private void OnEnable()
        {
            InventoryManager.OnCurrencyChanged += UpdateCurrencyDisplay;
            InventoryManager.OnMonsterAdded += OnMonsterChanged;
            InventoryManager.OnMonsterRemoved += OnMonsterRemoved;
            InventoryManager.OnSkillCollected += OnSkillCollected;
            InventoryManager.OnRuneAdded += OnRuneChanged;
            InventoryManager.OnRuneRemoved += OnRuneRemoved;
            InventoryManager.OnMaterialChanged += OnMaterialChanged;
        }

        private void OnDisable()
        {
            InventoryManager.OnCurrencyChanged -= UpdateCurrencyDisplay;
            InventoryManager.OnMonsterAdded -= OnMonsterChanged;
            InventoryManager.OnMonsterRemoved -= OnMonsterRemoved;
            InventoryManager.OnSkillCollected -= OnSkillCollected;
            InventoryManager.OnRuneAdded -= OnRuneChanged;
            InventoryManager.OnRuneRemoved -= OnRuneRemoved;
            InventoryManager.OnMaterialChanged -= OnMaterialChanged;
        }

        private void Start()
        {
            SetupTabButtons();
            RefreshAllLists();
            UpdateCurrencyDisplay(CurrencyType.SoulCoins, InventoryManager.Instance.GetCurrency(CurrencyType.SoulCoins));
            UpdateCurrencyDisplay(CurrencyType.Crystals, InventoryManager.Instance.GetCurrency(CurrencyType.Crystals));
            
            if (monsterRightPanelController == null)
            {
                monsterRightPanelController = GetComponentInChildren<MonsterRightPanelController>(true);
                if (monsterRightPanelController == null)
                {
                    Debug.LogWarning("[InventoryUI] MonsterRightPanelController not found! Make sure it exists in the scene hierarchy.");
                }
            }

            ShowMonstersTab();
        }

        public void OnInventoryOpened()
        {
            ShowMonstersTab();
        }

        private void SetupTabButtons()
        {
            monstersTabButton.onClick.AddListener(ShowMonstersTab);
            skillsTabButton.onClick.AddListener(ShowSkillsTab);
            runesTabButton.onClick.AddListener(ShowRunesTab);
            summonTabButton.onClick.AddListener(ShowSummonTab);
            materialsTabButton.onClick.AddListener(ShowMaterialsTab);
            
            if (teamTabButton != null)
                teamTabButton.onClick.AddListener(ShowTeamTab);
        }

        private void ShowMonstersTab()
        {
            monstersPanel.SetActive(true);
            skillsPanel.SetActive(false);
            runesPanel.SetActive(false);
            summonPanel.SetActive(false);
            materialsPanel.SetActive(false);
            
            if (teamPanel != null)
                teamPanel.gameObject.SetActive(false);
            
            RefreshMonsterList();
            
            if (monsterLeftPanel != null)
            {
                monsterLeftPanel.SetActive(true);
                CanvasGroup leftPanelCanvasGroup = monsterLeftPanel.GetComponent<CanvasGroup>();
                if (leftPanelCanvasGroup != null)
                {
                    leftPanelCanvasGroup.alpha = 1f;
                    leftPanelCanvasGroup.interactable = true;
                    leftPanelCanvasGroup.blocksRaycasts = true;
                }
            }
            
            if (monsterRuneSlots != null)
                monsterRuneSlots.SetActive(false);
            
            SelectFirstMonster();
        }

        private void ShowSkillsTab()
        {
            monstersPanel.SetActive(false);
            skillsPanel.SetActive(true);
            runesPanel.SetActive(false);
            summonPanel.SetActive(false);
            materialsPanel.SetActive(false);
            
            if (teamPanel != null)
                teamPanel.gameObject.SetActive(false);
            
            RefreshSkillList();
            
            if (monsterRightPanelController != null)
                monsterRightPanelController.gameObject.SetActive(false);
        }

        private void ShowRunesTab()
        {
            monstersPanel.SetActive(false);
            skillsPanel.SetActive(false);
            runesPanel.SetActive(true);
            summonPanel.SetActive(false);
            materialsPanel.SetActive(false);
            
            if (teamPanel != null)
                teamPanel.gameObject.SetActive(false);
            
            RefreshRuneList();
            
            if (monsterRightPanelController != null)
                monsterRightPanelController.gameObject.SetActive(false);
        }

        private void ShowSummonTab()
        {
            monstersPanel.SetActive(false);
            skillsPanel.SetActive(false);
            runesPanel.SetActive(false);
            summonPanel.SetActive(true);
            materialsPanel.SetActive(false);
            
            if (teamPanel != null)
                teamPanel.gameObject.SetActive(false);
            
            if (monsterRightPanelController != null)
                monsterRightPanelController.gameObject.SetActive(false);
        }

        private void ShowMaterialsTab()
        {
            monstersPanel.SetActive(false);
            skillsPanel.SetActive(false);
            runesPanel.SetActive(false);
            summonPanel.SetActive(false);
            materialsPanel.SetActive(true);
            
            if (teamPanel != null)
                teamPanel.gameObject.SetActive(false);
            
            RefreshMaterialList();
            
            if (monsterRightPanelController != null)
                monsterRightPanelController.gameObject.SetActive(false);
        }

        private void ShowTeamTab()
        {
            monstersPanel.SetActive(false);
            skillsPanel.SetActive(false);
            runesPanel.SetActive(false);
            summonPanel.SetActive(false);
            materialsPanel.SetActive(false);
            
            if (monsterRightPanelController != null)
                monsterRightPanelController.gameObject.SetActive(false);
            
            if (teamPanel != null)
            {
                teamPanel.gameObject.SetActive(true);
                teamPanel.Show();
            }
        }

        private void UpdateCurrencyDisplay(CurrencyType type, int amount)
        {
            if (type == CurrencyType.SoulCoins && soulCoinsText != null)
            {
                soulCoinsText.text = amount.ToString("N0");
            }
            else if (type == CurrencyType.Crystals && crystalsText != null)
            {
                crystalsText.text = amount.ToString("N0");
            }
        }

        private void RefreshAllLists()
        {
            RefreshMonsterList();
            RefreshSkillList();
            RefreshRuneList();
            RefreshMaterialList();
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

        private void RefreshRuneList()
        {
            foreach (var item in runeListItems)
            {
                Destroy(item);
            }
            runeListItems.Clear();

            var runesWithIds = InventoryManager.Instance.GetAllRunesWithInstanceIds();
            foreach (var kvp in runesWithIds)
            {
                CreateRuneListItem(kvp.Value, kvp.Key);
            }
        }

        private void CreateRuneListItem(RuneData rune, string instanceId)
        {
            if (runeItemPrefab == null)
            {
                Debug.LogWarning("[InventoryUI] RuneItemPrefab is null!");
                return;
            }

            GameObject item = Instantiate(runeItemPrefab, runeListContent);
            runeListItems.Add(item);

            RuneItem runeItem = item.GetComponent<RuneItem>();
            if (runeItem != null)
            {
                runeItem.Setup(rune, instanceId);
            }
            else
            {
                Debug.LogError("[InventoryUI] RuneItemPrefab missing RuneItem component!");
            }
        }

        private void RefreshMaterialList()
        {
            foreach (var item in materialListItems)
            {
                Destroy(item);
            }
            materialListItems.Clear();

            var materials = InventoryManager.Instance.GetAllMaterials();
            foreach (var kvp in materials)
            {
                MaterialData materialData = InventoryManager.Instance.GetMaterialDatabase()?.GetMaterialById(kvp.Key);
                if (materialData != null)
                {
                    CreateMaterialListItem(materialData, kvp.Value);
                }
                else
                {
                    Debug.LogWarning($"[InventoryUI] MaterialData not found for ID: {kvp.Key}");
                }
            }
        }

        private void CreateMaterialListItem(MaterialData materialData, int amount)
        {
            if (materialItemPrefab == null)
            {
                Debug.LogWarning("[InventoryUI] MaterialItemPrefab is null!");
                return;
            }

            GameObject item = Instantiate(materialItemPrefab, materialListContent);
            materialListItems.Add(item);

            MaterialItem materialItem = item.GetComponent<MaterialItem>();
            if (materialItem != null)
            {
                materialItem.Setup(materialData, amount);
            }
            else
            {
                Debug.LogError("[InventoryUI] MaterialItemPrefab missing MaterialItem component!");
            }
        }

        private void SelectMonster(MonsterInstance monster)
        {
            selectedMonster = monster;
            ShowMonsterDetails(monster);
        }

        public void ShowMonsterDetails(MonsterInstance monster)
        {
            if (monsterRightPanelController == null)
            {
                Debug.LogWarning("[InventoryUI] MonsterRightPanelController is not assigned!");
                return;
            }

            selectedMonster = monster;
            monsterRightPanelController.gameObject.SetActive(true);
            monsterRightPanelController.ResetToDefaultState();
            monsterRightPanelController.SetMonster(monster);
            HighlightSelectedMonsterInList(monster);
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
            RefreshMonsterList();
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

        private void OnRuneChanged(string runeInstanceId, int level)
        {
            RefreshRuneList();
        }

        private void OnRuneRemoved(string runeInstanceId)
        {
            RefreshRuneList();
        }

        private void OnMaterialChanged(string materialId, int newAmount)
        {
            RefreshMaterialList();
        }

        private void OnSkillCollected(string skillId)
        {
            RefreshSkillList();
        }
    }
}

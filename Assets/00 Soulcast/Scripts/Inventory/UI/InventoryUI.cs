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
        [SerializeField] private TextMeshProUGUI monsterCapacityText;
        [SerializeField] private string monsterCapacityFormat = GameStrings.UI.MonsterCapacityFormat;
        [SerializeField] private TMP_Dropdown monsterFilterDropdown;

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
        private MonsterFilterType currentMonsterFilter = MonsterFilterType.All;
        private readonly List<MonsterFilterOption> monsterFilterOptions = new List<MonsterFilterOption>();

        private enum MonsterFilterType
        {
            All,
            ElementFire,
            ElementWater,
            ElementEarth,
            ElementWind,
            ElementLight,
            ElementVoid,
            Stars1,
            Stars2,
            Stars3,
            Stars4,
            Stars5,
            Stars6,
            RoleAttacker,
            RoleDefender,
            RoleSupport,
            RoleHealer,
            RoleDebuffer,
            RoleBuffer,
            RoleHybrid,
            RoleHP,
            RoleAssassin,
            Locked,
            Unlocked
        }

        private struct MonsterFilterOption
        {
            public MonsterFilterType FilterType;
            public string Label;

            public MonsterFilterOption(MonsterFilterType filterType, string label)
            {
                FilterType = filterType;
                Label = label;
            }
        }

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

            ResolveMonsterListControls();
            SetupMonsterFilterDropdown();
        }

        private void OnEnable()
        {
            InventoryManager.OnCurrencyChanged += UpdateCurrencyDisplay;
            InventoryManager.OnInventoryLoaded += OnInventoryLoaded;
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
            InventoryManager.OnInventoryLoaded -= OnInventoryLoaded;
            InventoryManager.OnMonsterAdded -= OnMonsterChanged;
            InventoryManager.OnMonsterRemoved -= OnMonsterRemoved;
            InventoryManager.OnSkillCollected -= OnSkillCollected;
            InventoryManager.OnRuneAdded -= OnRuneChanged;
            InventoryManager.OnRuneRemoved -= OnRuneRemoved;
            InventoryManager.OnMaterialChanged -= OnMaterialChanged;
        }

        private void OnDestroy()
        {
            if (monsterFilterDropdown != null)
            {
                monsterFilterDropdown.onValueChanged.RemoveListener(OnMonsterFilterDropdownChanged);
            }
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
            UpdateMonsterCapacityText();

            foreach (var item in monsterListItems)
            {
                Destroy(item);
            }
            monsterListItems.Clear();

            var monsters = GetFilteredMonsters();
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
            var monsters = GetFilteredMonsters();
            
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
                    monsterItem.SetSelected(isSelected);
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
                if (previousMonster != null && MonsterPassesFilter(previousMonster))
                {
                    SelectMonster(previousMonster);
                    return;
                }
            }

            SelectFirstMonster();
        }

        private void OnMonsterRemoved(string instanceId)
        {
            RefreshMonsterList();
            if (selectedMonster?.InstanceId == instanceId)
            {
                selectedMonster = null;
                SelectFirstMonster();

                if (selectedMonster == null && monsterRightPanelController != null)
                    monsterRightPanelController.gameObject.SetActive(false);
            }
            else if (selectedMonster != null && MonsterPassesFilter(selectedMonster))
            {
                HighlightSelectedMonsterInList(selectedMonster);
            }
            else
            {
                SelectFirstMonster();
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

        private void OnInventoryLoaded()
        {
            RefreshMonsterList();

            if (selectedMonster == null || !MonsterPassesFilter(selectedMonster))
            {
                SelectFirstMonster();
            }
            else
            {
                HighlightSelectedMonsterInList(selectedMonster);
            }
        }

        private void SetupMonsterFilterDropdown()
        {
            BuildMonsterFilterOptions();

            if (monsterFilterDropdown == null)
            {
                return;
            }

            monsterFilterDropdown.onValueChanged.RemoveListener(OnMonsterFilterDropdownChanged);
            monsterFilterDropdown.ClearOptions();
            monsterFilterDropdown.AddOptions(GetMonsterFilterLabels());

            int selectedIndex = GetDropdownIndexForFilter(currentMonsterFilter);
            monsterFilterDropdown.SetValueWithoutNotify(selectedIndex);
            monsterFilterDropdown.onValueChanged.AddListener(OnMonsterFilterDropdownChanged);
        }

        private void BuildMonsterFilterOptions()
        {
            monsterFilterOptions.Clear();
            monsterFilterOptions.Add(new MonsterFilterOption(MonsterFilterType.All, "All Monsters"));
            monsterFilterOptions.Add(new MonsterFilterOption(MonsterFilterType.ElementFire, "Fire"));
            monsterFilterOptions.Add(new MonsterFilterOption(MonsterFilterType.ElementWater, "Water"));
            monsterFilterOptions.Add(new MonsterFilterOption(MonsterFilterType.ElementEarth, "Earth"));
            monsterFilterOptions.Add(new MonsterFilterOption(MonsterFilterType.ElementWind, "Wind"));
            monsterFilterOptions.Add(new MonsterFilterOption(MonsterFilterType.ElementLight, "Light"));
            monsterFilterOptions.Add(new MonsterFilterOption(MonsterFilterType.ElementVoid, "Void"));
            monsterFilterOptions.Add(new MonsterFilterOption(MonsterFilterType.Stars1, "1 Star"));
            monsterFilterOptions.Add(new MonsterFilterOption(MonsterFilterType.Stars2, "2 Stars"));
            monsterFilterOptions.Add(new MonsterFilterOption(MonsterFilterType.Stars3, "3 Stars"));
            monsterFilterOptions.Add(new MonsterFilterOption(MonsterFilterType.Stars4, "4 Stars"));
            monsterFilterOptions.Add(new MonsterFilterOption(MonsterFilterType.Stars5, "5 Stars"));
            monsterFilterOptions.Add(new MonsterFilterOption(MonsterFilterType.Stars6, "6 Stars"));
            monsterFilterOptions.Add(new MonsterFilterOption(MonsterFilterType.RoleAttacker, "Role: Attacker"));
            monsterFilterOptions.Add(new MonsterFilterOption(MonsterFilterType.RoleDefender, "Role: Defender"));
            monsterFilterOptions.Add(new MonsterFilterOption(MonsterFilterType.RoleSupport, "Role: Support"));
            monsterFilterOptions.Add(new MonsterFilterOption(MonsterFilterType.RoleHealer, "Role: Healer"));
            monsterFilterOptions.Add(new MonsterFilterOption(MonsterFilterType.RoleDebuffer, "Role: Debuffer"));
            monsterFilterOptions.Add(new MonsterFilterOption(MonsterFilterType.RoleBuffer, "Role: Buffer"));
            monsterFilterOptions.Add(new MonsterFilterOption(MonsterFilterType.RoleHybrid, "Role: Hybrid"));
            monsterFilterOptions.Add(new MonsterFilterOption(MonsterFilterType.RoleHP, "Role: HP"));
            monsterFilterOptions.Add(new MonsterFilterOption(MonsterFilterType.RoleAssassin, "Role: Assassin"));
            monsterFilterOptions.Add(new MonsterFilterOption(MonsterFilterType.Locked, "Locked"));
            monsterFilterOptions.Add(new MonsterFilterOption(MonsterFilterType.Unlocked, "Unlocked"));
        }

        private List<string> GetMonsterFilterLabels()
        {
            var labels = new List<string>();
            foreach (MonsterFilterOption option in monsterFilterOptions)
            {
                labels.Add(option.Label);
            }

            return labels;
        }

        private int GetDropdownIndexForFilter(MonsterFilterType filterType)
        {
            for (int i = 0; i < monsterFilterOptions.Count; i++)
            {
                if (monsterFilterOptions[i].FilterType == filterType)
                {
                    return i;
                }
            }

            return 0;
        }

        private void OnMonsterFilterDropdownChanged(int optionIndex)
        {
            if (optionIndex < 0 || optionIndex >= monsterFilterOptions.Count)
            {
                currentMonsterFilter = MonsterFilterType.All;
            }
            else
            {
                currentMonsterFilter = monsterFilterOptions[optionIndex].FilterType;
            }

            RefreshMonsterList();

            if (selectedMonster != null && MonsterPassesFilter(selectedMonster))
            {
                HighlightSelectedMonsterInList(selectedMonster);
            }
            else
            {
                SelectFirstMonster();
            }
        }

        private List<MonsterInstance> GetFilteredMonsters()
        {
            var allMonsters = InventoryManager.Instance.GetAllMonsters();
            var filteredMonsters = new List<MonsterInstance>();

            foreach (MonsterInstance monster in allMonsters)
            {
                if (MonsterPassesFilter(monster))
                {
                    filteredMonsters.Add(monster);
                }
            }

            return filteredMonsters;
        }

        private bool MonsterPassesFilter(MonsterInstance monster)
        {
            if (monster == null)
            {
                return false;
            }

            return currentMonsterFilter switch
            {
                MonsterFilterType.All => true,
                MonsterFilterType.ElementFire => monster.Element == ElementType.Fire,
                MonsterFilterType.ElementWater => monster.Element == ElementType.Water,
                MonsterFilterType.ElementEarth => monster.Element == ElementType.Earth,
                MonsterFilterType.ElementWind => monster.Element == ElementType.Wind,
                MonsterFilterType.ElementLight => monster.Element == ElementType.Light,
                MonsterFilterType.ElementVoid => monster.Element == ElementType.Dark,
                MonsterFilterType.Stars1 => monster.CurrentStars == 1,
                MonsterFilterType.Stars2 => monster.CurrentStars == 2,
                MonsterFilterType.Stars3 => monster.CurrentStars == 3,
                MonsterFilterType.Stars4 => monster.CurrentStars == 4,
                MonsterFilterType.Stars5 => monster.CurrentStars == 5,
                MonsterFilterType.Stars6 => monster.CurrentStars == 6,
                MonsterFilterType.RoleAttacker => monster.Role == MonsterRole.Attacker,
                MonsterFilterType.RoleDefender => monster.Role == MonsterRole.Defender,
                MonsterFilterType.RoleSupport => monster.Role == MonsterRole.Support,
                MonsterFilterType.RoleHealer => monster.Role == MonsterRole.Healer,
                MonsterFilterType.RoleDebuffer => monster.Role == MonsterRole.Debuffer,
                MonsterFilterType.RoleBuffer => monster.Role == MonsterRole.Buffer,
                MonsterFilterType.RoleHybrid => monster.Role == MonsterRole.Hybrid,
                MonsterFilterType.RoleHP => monster.Role == MonsterRole.HP,
                MonsterFilterType.RoleAssassin => monster.Role == MonsterRole.Assassin,
                MonsterFilterType.Locked => monster.IsLocked,
                MonsterFilterType.Unlocked => !monster.IsLocked,
                _ => true
            };
        }

        private void UpdateMonsterCapacityText()
        {
            if (monsterCapacityText == null)
            {
                return;
            }

            int currentCount = InventoryManager.Instance.GetMonsterInventoryCount();
            int maxCapacity = InventoryManager.Instance.GetMaxMonsterCapacity();
            string format = string.IsNullOrWhiteSpace(monsterCapacityFormat)
                ? GameStrings.UI.MonsterCapacityFormat
                : monsterCapacityFormat;
            monsterCapacityText.text = string.Format(format, currentCount, maxCapacity);
        }

        private void ResolveMonsterListControls()
        {
            if (monsterCapacityText == null)
            {
                Transform capacityTransform = FindChildByName("MonsterCapacityText");
                if (capacityTransform == null)
                {
                    capacityTransform = FindChildByName("CapacityText");
                }

                if (capacityTransform != null)
                {
                    monsterCapacityText = capacityTransform.GetComponent<TextMeshProUGUI>();
                }
            }

            if (monsterFilterDropdown == null)
            {
                TMP_Dropdown[] dropdowns = GetComponentsInChildren<TMP_Dropdown>(true);
                foreach (TMP_Dropdown dropdown in dropdowns)
                {
                    string dropdownName = dropdown.name.ToLowerInvariant();
                    if (dropdownName.Contains("monsterfilter") || dropdownName.Contains("filter"))
                    {
                        monsterFilterDropdown = dropdown;
                        break;
                    }
                }

                if (monsterFilterDropdown == null && dropdowns.Length == 1)
                {
                    monsterFilterDropdown = dropdowns[0];
                }
            }
        }

        private Transform FindChildByName(string childName)
        {
            Transform[] childTransforms = GetComponentsInChildren<Transform>(true);
            foreach (Transform childTransform in childTransforms)
            {
                if (childTransform.name == childName)
                {
                    return childTransform;
                }
            }

            return null;
        }
    }
}

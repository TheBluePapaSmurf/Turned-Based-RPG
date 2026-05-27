using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Serialization;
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

        [Header("Rune Inventory")]
        [SerializeField] private RuneInventoryPanelUI runeInventoryPanel;
        [SerializeField] private bool disableLegacyRunePanel = true;

        [Header("Evolve")]
        [SerializeField] private MonsterEvolvePanel monsterEvolvePanel;

        [Header("Monster List")]
        [SerializeField] private Transform monsterListContent;
        [SerializeField] private GameObject monsterItemPrefab;
        [SerializeField] private TextMeshProUGUI monsterCapacityText;
        [SerializeField] private string monsterCapacityFormat = "{0}/{1}";
        [SerializeField] private TMP_Dropdown monsterFilterDropdown;

        [Header("Skills List")]
        [SerializeField] private Transform skillListContent;
        [SerializeField] private GameObject skillItemPrefab;

        [Header("Monster Details")]
        [SerializeField] private MonsterRightPanelController monsterRightPanelController;
        [SerializeField] private GameObject monsterLeftPanel;
        [SerializeField] private GameObject monsterRuneSlots;
        [SerializeField] private Monster3DPreview monster3DPreview;
        [SerializeField] private EquippedRunePreview equippedRunePreview;

        [Header("Selected Monster Header")]
        [SerializeField] private GameObject selectedMonsterHeaderRoot;
        [SerializeField] private TextMeshProUGUI selectedMonsterNameText;
        [FormerlySerializedAs("selectedMonsterIcon")]
        [SerializeField] private Image selectedMonsterElementIcon;
        [SerializeField] private Transform selectedMonsterStarsContainer;
        [SerializeField] private GameObject selectedMonsterStarPrefab;
        [SerializeField] private TextMeshProUGUI selectedMonsterRoleText;
        [SerializeField] private Image selectedMonsterRoleIcon;
        [SerializeField] private Image selectedMonsterRarityLabelImage;
        [SerializeField] private TextMeshProUGUI selectedMonsterRarityText;
        [SerializeField] private TextMeshProUGUI selectedMonsterLevelText;
        [SerializeField] private Slider selectedMonsterExpSlider;
        [SerializeField] private TextMeshProUGUI selectedMonsterExpText;

        [Header("Selected Monster Rarity Label Images")]
        [SerializeField] private Sprite commonRarityLabelImage;
        [SerializeField] private Sprite rareRarityLabelImage;
        [SerializeField] private Sprite epicRarityLabelImage;
        [SerializeField] private Sprite legendaryRarityLabelImage;
        [SerializeField] private Sprite mythicRarityLabelImage;

        [Header("Selected Monster Rarity Colors")]
        [SerializeField] private Color commonRarityColor = new Color(0.88f, 0.88f, 0.98f);
        [SerializeField] private Color rareRarityColor = new Color(0.3f, 0.64f, 1f);
        [SerializeField] private Color epicRarityColor = new Color(0.62f, 0.28f, 1f);
        [SerializeField] private Color legendaryRarityColor = new Color(1f, 0.84f, 0f);
        [SerializeField] private Color mythicRarityColor = new Color(1f, 0.28f, 0.78f);

        [Header("Selected Monster Role Icons")]
        [SerializeField] private Sprite attackerRoleIcon;
        [SerializeField] private Sprite defenderRoleIcon;
        [SerializeField] private Sprite supportRoleIcon;
        [SerializeField] private Sprite healerRoleIcon;
        [SerializeField] private Sprite debufferRoleIcon;
        [SerializeField] private Sprite bufferRoleIcon;
        [SerializeField] private Sprite hybridRoleIcon;
        [SerializeField] private Sprite hpRoleIcon;
        [SerializeField] private Sprite assassinRoleIcon;

        private List<GameObject> monsterListItems = new List<GameObject>();
        private List<GameObject> skillListItems = new List<GameObject>();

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
            ResolveMonsterListControls();
            ResolveSelectedMonsterHeaderControls();
            ResolveRuneInventoryPanel();
            SetupMonsterFilterDropdown();
        }

        private void OnEnable()
        {
            InventoryManager.OnInventoryLoaded += OnInventoryLoaded;
            InventoryManager.OnMonsterAdded += OnMonsterChanged;
            InventoryManager.OnMonsterRemoved += OnMonsterRemoved;
            InventoryManager.OnSkillCollected += OnSkillCollected;
            InventoryManager.OnMonsterEvolved += OnMonsterEvolved;
        }

        private void OnDisable()
        {
            InventoryManager.OnInventoryLoaded -= OnInventoryLoaded;
            InventoryManager.OnMonsterAdded -= OnMonsterChanged;
            InventoryManager.OnMonsterRemoved -= OnMonsterRemoved;
            InventoryManager.OnSkillCollected -= OnSkillCollected;
            InventoryManager.OnMonsterEvolved -= OnMonsterEvolved;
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
            RefreshAllLists();
            
            if (monsterRightPanelController == null)
            {
                monsterRightPanelController = GetComponentInChildren<MonsterRightPanelController>(true);
                if (monsterRightPanelController == null)
                {
                    Debug.LogWarning("[InventoryUI] MonsterRightPanelController not found! Make sure it exists in the scene hierarchy.");
                }
            }

            ResolveRuneInventoryPanel();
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

            bool isRuneTab = tab == TabType.MonsterRune;
            bool runeInventoryUsesLegacyRoot = RuneInventoryUsesLegacyRoot();

            if (monsterRunePanel != null)
            {
                bool showLegacyRoot = isRuneTab && (runeInventoryUsesLegacyRoot || runeInventoryPanel == null || !disableLegacyRunePanel);
                monsterRunePanel.SetActive(showLegacyRoot);

                if (showLegacyRoot && runeInventoryUsesLegacyRoot && disableLegacyRunePanel)
                {
                    HideLegacyRunePanelChildrenExceptNewPanel();
                }
            }

            if (runeInventoryPanel != null)
            {
                runeInventoryPanel.gameObject.SetActive(isRuneTab);
            }

            UpdateTabHighlights(tab);
            UpdateMonster3DDisplayVisibility(tab);
            
            if (monsterRightPanelController != null && selectedMonster != null)
            {
                monsterRightPanelController.SetMonster(selectedMonster);
            }
            
            if (tab == TabType.MonsterRune && selectedMonster != null)
            {
                if (runeInventoryPanel != null)
                {
                    runeInventoryPanel.SetMonster(selectedMonster);
                }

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

        private void SelectMonster(MonsterInstance monster)
        {
            selectedMonster = monster;
            ShowMonsterDetails(monster);
        }

        public void ShowMonsterDetails(MonsterInstance monster)
        {
            Debug.Log($"[MonsterInventoryUI] ShowMonsterDetails called for: {monster?.MonsterName}");

            selectedMonster = monster;
            UpdateSelectedMonsterHeader(monster);

            if (monsterRightPanelController == null)
            {
                Debug.LogWarning("[MonsterInventoryUI] MonsterRightPanelController is not assigned!");
                return;
            }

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

            if (currentTab == TabType.MonsterRune && runeInventoryPanel != null)
            {
                runeInventoryPanel.SetMonster(monster);
            }
            
            OnMonsterSelected?.Invoke(monster);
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
                UpdateSelectedMonsterHeader(null);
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
                UpdateSelectedMonsterHeader(null);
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

        private void UpdateSelectedMonsterHeader(MonsterInstance monster)
        {
            ResolveSelectedMonsterHeaderControls();

            bool hasMonster = monster != null && monster.MonsterData != null;
            if (selectedMonsterHeaderRoot != null)
            {
                selectedMonsterHeaderRoot.SetActive(hasMonster);
            }

            if (!hasMonster)
            {
                ClearSelectedMonsterHeader();
                return;
            }

            if (selectedMonsterNameText != null)
            {
                selectedMonsterNameText.text = monster.MonsterName;
            }

            UpdateSelectedMonsterElementIcon(monster);

            UpdateSelectedMonsterStars(monster.CurrentStars);
            UpdateSelectedMonsterRole(monster.Role);
            UpdateSelectedMonsterRarity(monster.MonsterData.BaseStars);
            UpdateSelectedMonsterLevelAndExp(monster);
        }

        private void ClearSelectedMonsterHeader()
        {
            if (selectedMonsterNameText != null)
            {
                selectedMonsterNameText.text = string.Empty;
            }

            ClearImage(selectedMonsterElementIcon);

            UpdateSelectedMonsterStars(0);

            if (selectedMonsterRoleText != null)
            {
                selectedMonsterRoleText.text = string.Empty;
            }

            ClearImage(selectedMonsterRoleIcon);
            ClearImage(selectedMonsterRarityLabelImage);

            if (selectedMonsterRarityText != null)
            {
                selectedMonsterRarityText.text = string.Empty;
            }

            if (selectedMonsterLevelText != null)
            {
                selectedMonsterLevelText.text = string.Empty;
            }

            if (selectedMonsterExpSlider != null)
            {
                selectedMonsterExpSlider.minValue = 0;
                selectedMonsterExpSlider.maxValue = 1;
                selectedMonsterExpSlider.value = 0;
            }

            if (selectedMonsterExpText != null)
            {
                selectedMonsterExpText.text = string.Empty;
            }
        }

        private void UpdateSelectedMonsterElementIcon(MonsterInstance monster)
        {
            if (selectedMonsterElementIcon == null)
            {
                return;
            }

            Sprite elementIcon = monster.MonsterData.Element != null ? monster.MonsterData.Element.Icon : null;
            selectedMonsterElementIcon.sprite = elementIcon;
            selectedMonsterElementIcon.enabled = elementIcon != null;
            selectedMonsterElementIcon.preserveAspect = true;
        }

        private void UpdateSelectedMonsterStars(int starCount)
        {
            if (selectedMonsterStarsContainer == null)
            {
                return;
            }

            for (int i = selectedMonsterStarsContainer.childCount - 1; i >= 0; i--)
            {
                Destroy(selectedMonsterStarsContainer.GetChild(i).gameObject);
            }

            if (selectedMonsterStarPrefab == null)
            {
                return;
            }

            int clampedStarCount = Mathf.Clamp(starCount, 0, 6);
            for (int i = 0; i < clampedStarCount; i++)
            {
                GameObject star = Instantiate(selectedMonsterStarPrefab, selectedMonsterStarsContainer);
                star.SetActive(true);
            }
        }

        private void UpdateSelectedMonsterRole(MonsterRole role)
        {
            if (selectedMonsterRoleText != null)
            {
                selectedMonsterRoleText.text = GetRoleText(role);
            }

            if (selectedMonsterRoleIcon == null)
            {
                return;
            }

            Sprite roleIcon = GetRoleIcon(role);
            selectedMonsterRoleIcon.sprite = roleIcon;
            selectedMonsterRoleIcon.enabled = roleIcon != null;
            selectedMonsterRoleIcon.preserveAspect = true;
        }

        private void UpdateSelectedMonsterRarity(int baseStars)
        {
            if (selectedMonsterRarityText != null)
            {
                selectedMonsterRarityText.text = GetRarityText(baseStars);
                selectedMonsterRarityText.color = GetRarityColor(baseStars);
            }

            if (selectedMonsterRarityLabelImage == null)
            {
                return;
            }

            Sprite labelSprite = GetRarityLabelImage(baseStars);
            selectedMonsterRarityLabelImage.sprite = labelSprite;
            selectedMonsterRarityLabelImage.enabled = labelSprite != null;
            selectedMonsterRarityLabelImage.preserveAspect = true;
        }

        private void UpdateSelectedMonsterLevelAndExp(MonsterInstance monster)
        {
            int maxLevel = monster.GetMaxLevel();

            if (selectedMonsterLevelText != null)
            {
                selectedMonsterLevelText.text = $"{monster.CurrentLevel} / {maxLevel}";
            }

            if (selectedMonsterExpSlider != null)
            {
                selectedMonsterExpSlider.minValue = 0;

                if (monster.CurrentLevel >= maxLevel)
                {
                    selectedMonsterExpSlider.maxValue = 1;
                    selectedMonsterExpSlider.value = 1;
                }
                else
                {
                    int expToNext = Mathf.Max(1, monster.GetExperienceRequired());
                    selectedMonsterExpSlider.maxValue = expToNext;
                    selectedMonsterExpSlider.value = Mathf.Clamp(monster.CurrentExperience, 0, expToNext);
                }
            }

            if (selectedMonsterExpText != null)
            {
                if (monster.CurrentLevel >= maxLevel)
                {
                    selectedMonsterExpText.text = "MAX";
                }
                else
                {
                    int expToNext = monster.GetExperienceRequired();
                    selectedMonsterExpText.text = $"{monster.CurrentExperience}/{expToNext}";
                }
            }
        }

        private string GetRoleText(MonsterRole role)
        {
            return role switch
            {
                MonsterRole.Attacker => "Attacker",
                MonsterRole.Defender => "Defender",
                MonsterRole.Support => "Support",
                MonsterRole.Healer => "Healer",
                MonsterRole.Debuffer => "Debuffer",
                MonsterRole.Buffer => "Buffer",
                MonsterRole.Hybrid => "Hybrid",
                MonsterRole.HP => "HP",
                MonsterRole.Assassin => "Assassin",
                _ => "Unknown"
            };
        }

        private Sprite GetRoleIcon(MonsterRole role)
        {
            return role switch
            {
                MonsterRole.Attacker => attackerRoleIcon,
                MonsterRole.Defender => defenderRoleIcon,
                MonsterRole.Support => supportRoleIcon,
                MonsterRole.Healer => healerRoleIcon,
                MonsterRole.Debuffer => debufferRoleIcon,
                MonsterRole.Buffer => bufferRoleIcon,
                MonsterRole.Hybrid => hybridRoleIcon,
                MonsterRole.HP => hpRoleIcon,
                MonsterRole.Assassin => assassinRoleIcon,
                _ => null
            };
        }

        private string GetRarityText(int baseStars)
        {
            return baseStars switch
            {
                1 => "Common",
                2 => "Rare",
                3 => "Epic",
                4 => "Legendary",
                >= 5 => "Mythic",
                _ => "Common"
            };
        }

        private Color GetRarityColor(int baseStars)
        {
            return baseStars switch
            {
                1 => commonRarityColor,
                2 => rareRarityColor,
                3 => epicRarityColor,
                4 => legendaryRarityColor,
                >= 5 => mythicRarityColor,
                _ => commonRarityColor
            };
        }

        private Sprite GetRarityLabelImage(int baseStars)
        {
            return baseStars switch
            {
                1 => commonRarityLabelImage,
                2 => rareRarityLabelImage,
                3 => epicRarityLabelImage,
                4 => legendaryRarityLabelImage,
                >= 5 => mythicRarityLabelImage,
                _ => commonRarityLabelImage
            };
        }

        private void ClearImage(Image image)
        {
            if (image == null)
            {
                return;
            }

            image.sprite = null;
            image.enabled = false;
        }

        private void OnSkillCollected(string skillId)
        {
            RefreshSkillList();
        }

        /// <summary>Handles the monster evolved event by refreshing the UI with the evolved monster's data.</summary>
        private void OnMonsterEvolved(MonsterInstance evolvedMonster)
        {
            RefreshMonsterList();

            if (selectedMonster?.InstanceId == evolvedMonster.InstanceId && MonsterPassesFilter(evolvedMonster))
            {
                ShowMonsterDetails(evolvedMonster);
            }
            else if (selectedMonster == null || !MonsterPassesFilter(selectedMonster))
            {
                SelectFirstMonster();
            }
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
                UpdateSelectedMonsterHeader(selectedMonster);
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
            string format = string.IsNullOrWhiteSpace(monsterCapacityFormat) ? "{0}/{1}" : monsterCapacityFormat;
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

        private void ResolveSelectedMonsterHeaderControls()
        {
            if (selectedMonsterHeaderRoot == null)
            {
                Transform headerTransform = FindChildByName("SelectedMonsterHeader");
                if (headerTransform == null)
                {
                    headerTransform = FindChildByName("PersistentMonsterHeader");
                }

                if (headerTransform != null)
                {
                    selectedMonsterHeaderRoot = headerTransform.gameObject;
                }
            }

            if (selectedMonsterNameText == null)
            {
                selectedMonsterNameText = GetHeaderTextFromNamedChild("SelectedMonsterNameText", "SelectedMonsterName");
            }

            if (selectedMonsterElementIcon == null)
            {
                selectedMonsterElementIcon = GetHeaderImageFromNamedChild("SelectedMonsterElementIcon", "SelectedMonsterElement", "ElementIcon", "SelectedMonsterIcon");
            }

            if (selectedMonsterStarsContainer == null)
            {
                Transform starsTransform = FindHeaderChildByName("SelectedMonsterStarsContainer");
                if (starsTransform == null)
                {
                    starsTransform = FindHeaderChildByName("SelectedMonsterStarContainer");
                }

                if (starsTransform != null)
                {
                    selectedMonsterStarsContainer = starsTransform;
                }
            }

            if (selectedMonsterRoleText == null)
            {
                selectedMonsterRoleText = GetHeaderTextFromNamedChild("SelectedMonsterRoleText", "SelectedMonsterRole");
            }

            if (selectedMonsterRoleIcon == null)
            {
                selectedMonsterRoleIcon = GetHeaderImageFromNamedChild("SelectedMonsterRoleIcon", "RoleIcon");
            }

            if (selectedMonsterRarityLabelImage == null)
            {
                selectedMonsterRarityLabelImage = GetHeaderImageFromNamedChild("SelectedMonsterRarityLabelImage", "RarityLabelImage", "SelectedMonsterRarityLabel", "RarityLabel");
            }

            if (selectedMonsterRarityText == null)
            {
                selectedMonsterRarityText = GetHeaderTextFromNamedChild("SelectedMonsterRarityText", "RarityText", "RarityLabel");
            }

            if (selectedMonsterLevelText == null)
            {
                selectedMonsterLevelText = GetHeaderTextFromNamedChild("SelectedMonsterLevelText", "SelectedMonsterLevel");
            }

            if (selectedMonsterExpSlider == null)
            {
                selectedMonsterExpSlider = GetHeaderSliderFromNamedChild("SelectedMonsterExpSlider", "SelectedMonsterExpBar");
            }

            if (selectedMonsterExpText == null)
            {
                selectedMonsterExpText = GetHeaderTextFromNamedChild("SelectedMonsterExpText", "SelectedMonsterExperienceText");
            }
        }

        private TextMeshProUGUI GetHeaderTextFromNamedChild(params string[] childNames)
        {
            foreach (string childName in childNames)
            {
                Transform childTransform = FindHeaderChildByName(childName);
                if (childTransform != null && childTransform.TryGetComponent(out TextMeshProUGUI text))
                {
                    return text;
                }
            }

            return null;
        }

        private Image GetHeaderImageFromNamedChild(params string[] childNames)
        {
            foreach (string childName in childNames)
            {
                Transform childTransform = FindHeaderChildByName(childName);
                if (childTransform != null && childTransform.TryGetComponent(out Image image))
                {
                    return image;
                }
            }

            return null;
        }

        private Slider GetHeaderSliderFromNamedChild(params string[] childNames)
        {
            foreach (string childName in childNames)
            {
                Transform childTransform = FindHeaderChildByName(childName);
                if (childTransform != null && childTransform.TryGetComponent(out Slider slider))
                {
                    return slider;
                }
            }

            return null;
        }

        private Transform FindHeaderChildByName(string childName)
        {
            if (selectedMonsterHeaderRoot == null)
            {
                return FindChildByName(childName);
            }

            Transform[] childTransforms = selectedMonsterHeaderRoot.GetComponentsInChildren<Transform>(true);
            foreach (Transform childTransform in childTransforms)
            {
                if (childTransform.name == childName)
                {
                    return childTransform;
                }
            }

            return null;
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

        private void ResolveRuneInventoryPanel()
        {
            if (runeInventoryPanel == null)
            {
                runeInventoryPanel = GetComponentInChildren<RuneInventoryPanelUI>(true);
            }

            if (runeInventoryPanel != null)
            {
                return;
            }

            Transform parent = monsterRunePanel != null && monsterRunePanel.transform.parent != null
                ? monsterRunePanel.transform.parent
                : transform;
            GameObject panelObject = new GameObject("New Rune Inventory Panel", typeof(RectTransform), typeof(RuneInventoryPanelUI));
            panelObject.transform.SetParent(parent, false);

            RectTransform rectTransform = panelObject.GetComponent<RectTransform>();
            RectTransform legacyRect = monsterRunePanel != null ? monsterRunePanel.GetComponent<RectTransform>() : null;
            if (legacyRect != null)
            {
                rectTransform.anchorMin = legacyRect.anchorMin;
                rectTransform.anchorMax = legacyRect.anchorMax;
                rectTransform.pivot = legacyRect.pivot;
                rectTransform.anchoredPosition = legacyRect.anchoredPosition;
                rectTransform.sizeDelta = legacyRect.sizeDelta;
            }
            else
            {
                rectTransform.anchorMin = Vector2.zero;
                rectTransform.anchorMax = Vector2.one;
                rectTransform.offsetMin = Vector2.zero;
                rectTransform.offsetMax = Vector2.zero;
            }

            runeInventoryPanel = panelObject.GetComponent<RuneInventoryPanelUI>();
            Debug.LogWarning("[MonsterInventoryUI] RuneInventoryPanelUI was not assigned. A runtime panel was created; assign a prefab/reference in the Inspector for production UI polish.");
        }

        private bool RuneInventoryUsesLegacyRoot()
        {
            if (runeInventoryPanel == null || monsterRunePanel == null)
            {
                return false;
            }

            Transform runeTransform = runeInventoryPanel.transform;
            Transform legacyTransform = monsterRunePanel.transform;
            return runeTransform == legacyTransform || runeTransform.IsChildOf(legacyTransform);
        }

        private void HideLegacyRunePanelChildrenExceptNewPanel()
        {
            if (monsterRunePanel == null || runeInventoryPanel == null || runeInventoryPanel.transform == monsterRunePanel.transform)
            {
                return;
            }

            Transform runeTransform = runeInventoryPanel.transform;
            Transform legacyTransform = monsterRunePanel.transform;

            for (int i = 0; i < legacyTransform.childCount; i++)
            {
                Transform child = legacyTransform.GetChild(i);
                bool keepChildActive = child == runeTransform || runeTransform.IsChildOf(child);
                child.gameObject.SetActive(keepChildActive);
            }
        }
    }
}

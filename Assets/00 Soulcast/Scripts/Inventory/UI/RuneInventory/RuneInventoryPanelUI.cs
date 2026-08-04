using System;
using System.Collections.Generic;
using Soulcast.Audio;
using Soulcast.Combat.Data;
using Soulcast.Combat.Monsters;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Soulcast.Inventory.UI
{
    public class RuneInventoryPanelUI : MonoBehaviour
    {
        private const string SelectRuneLabel = "Select a rune";
        private const string NoMatchingRunesLabel = "No runes match these filters";
        private const string NoRunesLabel = "No runes in inventory";
        private const string MissingInventoryWarning = "[RuneInventoryPanelUI] InventoryManager.Instance is missing; rune inventory cannot be shown.";
        private const int InvalidSlotIndex = -1;

        public event Action<MonsterInstance> OnMonsterSelectionRequested;

        [Header("Panel Sections")]
        [SerializeField] private RuneMonsterSummaryUI monsterSummaryUI;
        [SerializeField] private RuneEquipmentPanelUI equipmentPanel;
        [SerializeField] private RuneSetEffectsUI setEffectsUI;
        [SerializeField] private RuneStatsPreviewUI statsPreviewUI;
        [SerializeField] private RuneInventoryFilterUI filterUI;
        [SerializeField] private RuneSlotTabFilterUI slotFilterUI;
        [SerializeField] private RuneMonsterStripUI monsterStripUI;

        [Header("Inventory")]
        [SerializeField] private Transform runeCardsContainer;
        [SerializeField] private ScrollRect runeScrollRect;
        [SerializeField] private RuneCardUI runeCardPrefab;
        [SerializeField] private TextMeshProUGUI inventoryCountText;
        [SerializeField] private TextMeshProUGUI emptyInventoryText;

        [Header("Actions")]
        [SerializeField] private Button equipButton;
        [SerializeField] private Button unequipButton;
        [SerializeField] private Button disassembleButton;
        [SerializeField] private Button autoEquipButton;
        [SerializeField] private TextMeshProUGUI selectedRuneText;

        private readonly List<RuneCardUI> _spawnedCards = new List<RuneCardUI>();
        private MonsterInstance _currentMonster;
        private RuneData _selectedRune;
        private string _selectedRuneInstanceId;
        private RuneSetType? _currentSetFilter;
        private RuneSlot? _currentSlotFilter;
        private bool _eventsBound;

        private struct RuneEntry
        {
            public string InstanceId;
            public RuneData Rune;
            public MonsterInstance Owner;
            public bool IsEquipped => Owner != null;
        }

        private void Awake()
        {
            ResolveReferences();
            BindEvents();
            ConfigureUnavailableActions();
        }

        private void OnEnable()
        {
            InventoryManager.OnRuneAdded += HandleRuneAdded;
            InventoryManager.OnRuneRemoved += HandleRuneRemoved;
            InventoryManager.OnInventoryLoaded += RefreshAll;
            InventoryManager.OnMonsterAdded += HandleMonsterInventoryChanged;
            InventoryManager.OnMonsterRemoved += HandleMonsterRemoved;
            InventoryManager.OnMonsterEvolved += HandleMonsterInventoryChanged;

            RefreshAll();
        }

        private void OnDisable()
        {
            InventoryManager.OnRuneAdded -= HandleRuneAdded;
            InventoryManager.OnRuneRemoved -= HandleRuneRemoved;
            InventoryManager.OnInventoryLoaded -= RefreshAll;
            InventoryManager.OnMonsterAdded -= HandleMonsterInventoryChanged;
            InventoryManager.OnMonsterRemoved -= HandleMonsterRemoved;
            InventoryManager.OnMonsterEvolved -= HandleMonsterInventoryChanged;
        }

        private void OnDestroy()
        {
            UnbindEvents();
            ClearCards();
        }

        public void SetMonster(MonsterInstance monster)
        {
            _currentMonster = monster;
            _selectedRune = null;
            _selectedRuneInstanceId = string.Empty;
            RefreshAll();
        }

        public void RefreshAll()
        {
            ResolveReferences();

            if (monsterSummaryUI != null)
            {
                monsterSummaryUI.SetMonster(_currentMonster);
            }

            if (equipmentPanel != null)
            {
                equipmentPanel.SetMonster(_currentMonster);
                equipmentPanel.SetSelectedRune(_selectedRune);
            }

            RefreshSetEffects();
            RefreshStatsPreview();
            RefreshInventory();
            RefreshMonsterStrip();
            UpdateSelectedRuneState();
        }

        private void BindEvents()
        {
            if (_eventsBound)
            {
                return;
            }

            if (equipmentPanel != null)
            {
                equipmentPanel.OnSlotSelected += HandleEquipmentSlotSelected;
            }

            if (filterUI != null)
            {
                filterUI.OnFilterChanged += HandleSetFilterChanged;
            }

            if (slotFilterUI != null)
            {
                slotFilterUI.OnSlotFilterChanged += HandleSlotFilterChanged;
            }

            if (monsterStripUI != null)
            {
                monsterStripUI.OnMonsterSelected += HandleMonsterStripSelection;
            }

            if (equipButton != null)
            {
                equipButton.onClick.AddListener(EquipSelectedRune);
            }

            if (unequipButton != null)
            {
                unequipButton.onClick.AddListener(UnequipSelectedRune);
            }

            _eventsBound = true;
        }

        private void UnbindEvents()
        {
            if (!_eventsBound)
            {
                return;
            }

            if (equipmentPanel != null)
            {
                equipmentPanel.OnSlotSelected -= HandleEquipmentSlotSelected;
            }

            if (filterUI != null)
            {
                filterUI.OnFilterChanged -= HandleSetFilterChanged;
            }

            if (slotFilterUI != null)
            {
                slotFilterUI.OnSlotFilterChanged -= HandleSlotFilterChanged;
            }

            if (monsterStripUI != null)
            {
                monsterStripUI.OnMonsterSelected -= HandleMonsterStripSelection;
            }

            if (equipButton != null)
            {
                equipButton.onClick.RemoveListener(EquipSelectedRune);
            }

            if (unequipButton != null)
            {
                unequipButton.onClick.RemoveListener(UnequipSelectedRune);
            }

            _eventsBound = false;
        }

        private void ConfigureUnavailableActions()
        {
            if (disassembleButton != null)
            {
                disassembleButton.interactable = false;
            }

            if (autoEquipButton != null)
            {
                autoEquipButton.interactable = false;
            }
        }

        private void RefreshSetEffects()
        {
            if (setEffectsUI != null)
            {
                setEffectsUI.SetRunes(_currentMonster?.EquippedRunes);
            }
        }

        private void RefreshStatsPreview()
        {
            if (statsPreviewUI != null)
            {
                statsPreviewUI.SetStats(_currentMonster, _selectedRune);
            }
        }

        private void RefreshMonsterStrip()
        {
            if (monsterStripUI != null)
            {
                monsterStripUI.Refresh(_currentMonster);
            }
        }

        private void RefreshInventory()
        {
            ClearCards();

            if (InventoryManager.Instance == null)
            {
                Debug.LogWarning(MissingInventoryWarning);
                UpdateInventoryCount(0, 0);
                SetEmptyInventoryState(true, NoRunesLabel);
                return;
            }

            List<RuneEntry> entries = GetRuneEntries();
            Dictionary<RuneSetType, int> counts = CountSets(entries);
            if (filterUI != null)
            {
                filterUI.BuildFilters(counts);
            }

            List<RuneEntry> filteredEntries = GetFilteredEntries(entries);
            SortEntries(filteredEntries);
            UpdateInventoryCount(InventoryManager.Instance.GetRuneInventoryCount(), InventoryManager.Instance.GetMaxRuneCapacity());
            SetEmptyInventoryState(filteredEntries.Count == 0, entries.Count == 0 ? NoRunesLabel : NoMatchingRunesLabel);

            for (int i = 0; i < filteredEntries.Count; i++)
            {
                CreateRuneCard(filteredEntries[i]);
            }

            if (runeScrollRect != null)
            {
                Canvas.ForceUpdateCanvases();
                runeScrollRect.verticalNormalizedPosition = 1f;
                runeScrollRect.horizontalNormalizedPosition = 0f;
            }
        }

        private List<RuneEntry> GetRuneEntries()
        {
            Dictionary<string, RuneData> runesById = InventoryManager.Instance.GetAllRunesWithInstanceIds();
            List<RuneEntry> entries = new List<RuneEntry>(runesById.Count);

            foreach (KeyValuePair<string, RuneData> pair in runesById)
            {
                MonsterInstance owner = RuneUIFormatting.GetRuneOwner(pair.Value);
                entries.Add(new RuneEntry
                {
                    InstanceId = pair.Key,
                    Rune = pair.Value,
                    Owner = owner
                });
            }

            return entries;
        }

        private List<RuneEntry> GetFilteredEntries(List<RuneEntry> entries)
        {
            List<RuneEntry> filteredEntries = new List<RuneEntry>();

            for (int i = 0; i < entries.Count; i++)
            {
                RuneEntry entry = entries[i];
                if (entry.Rune == null)
                {
                    continue;
                }

                if (_currentSetFilter.HasValue && entry.Rune.SetType != _currentSetFilter.Value)
                {
                    continue;
                }

                if (_currentSlotFilter.HasValue && entry.Rune.Slot != _currentSlotFilter.Value)
                {
                    continue;
                }

                filteredEntries.Add(entry);
            }

            return filteredEntries;
        }

        private void SortEntries(List<RuneEntry> entries)
        {
            entries.Sort((first, second) =>
            {
                int rarityComparison = second.Rune.Rarity.CompareTo(first.Rune.Rarity);
                if (rarityComparison != 0)
                {
                    return rarityComparison;
                }

                int levelComparison = second.Rune.Level.CompareTo(first.Rune.Level);
                if (levelComparison != 0)
                {
                    return levelComparison;
                }

                int slotComparison = first.Rune.Slot.CompareTo(second.Rune.Slot);
                if (slotComparison != 0)
                {
                    return slotComparison;
                }

                int setComparison = first.Rune.SetType.CompareTo(second.Rune.SetType);
                if (setComparison != 0)
                {
                    return setComparison;
                }

                return string.Compare(first.Rune.RuneName, second.Rune.RuneName, StringComparison.Ordinal);
            });
        }

        private Dictionary<RuneSetType, int> CountSets(List<RuneEntry> entries)
        {
            Dictionary<RuneSetType, int> counts = new Dictionary<RuneSetType, int>();
            for (int i = 0; i < entries.Count; i++)
            {
                RuneData rune = entries[i].Rune;
                if (rune == null || rune.SetType == RuneSetType.None)
                {
                    continue;
                }

                if (!counts.ContainsKey(rune.SetType))
                {
                    counts[rune.SetType] = 0;
                }

                counts[rune.SetType]++;
            }

            return counts;
        }

        private void CreateRuneCard(RuneEntry entry)
        {
            if (runeCardsContainer == null || runeCardPrefab == null)
            {
                Debug.LogWarning("[RuneInventoryPanelUI] Rune card template or container is not assigned.");
                return;
            }

            RuneCardUI card = Instantiate(runeCardPrefab, runeCardsContainer);
            card.gameObject.SetActive(true);
            card.Setup(entry.Rune, entry.InstanceId, entry.IsEquipped, entry.Rune == _selectedRune, entry.Owner);
            card.OnClicked += HandleRuneCardClicked;
            _spawnedCards.Add(card);
        }

        private void HandleRuneCardClicked(RuneCardUI card)
        {
            if (card == null)
            {
                return;
            }

            _selectedRune = card.Rune;
            _selectedRuneInstanceId = card.InstanceId;
            UpdateCardSelection();

            if (equipmentPanel != null)
            {
                equipmentPanel.SetSelectedRune(_selectedRune);
            }

            UpdateSelectedRuneState();
        }

        private void HandleEquipmentSlotSelected(int slotNumber, RuneData rune)
        {
            _selectedRune = rune;
            _selectedRuneInstanceId = rune != null
                ? RuneUIFormatting.GetRuneInstanceId(rune, InventoryManager.Instance?.GetAllRunesWithInstanceIds())
                : string.Empty;

            UpdateCardSelection();

            if (equipmentPanel != null)
            {
                equipmentPanel.SetSelectedRune(_selectedRune);
            }

            UpdateSelectedRuneState();
        }

        private void HandleSetFilterChanged(RuneSetType? setType)
        {
            _currentSetFilter = setType;
            RefreshInventory();
        }

        private void HandleSlotFilterChanged(RuneSlot? slot)
        {
            _currentSlotFilter = slot;
            RefreshInventory();
        }

        private void HandleMonsterStripSelection(MonsterInstance monster)
        {
            SetMonster(monster);
            OnMonsterSelectionRequested?.Invoke(monster);
        }

        private void UpdateSelectedRuneState()
        {
            RefreshStatsPreview();

            bool canEquip = CanEquipSelectedRune();
            bool canUnequip = IsSelectedRuneEquippedOnCurrentMonster();

            if (equipButton != null)
            {
                equipButton.interactable = canEquip;
            }

            if (unequipButton != null)
            {
                unequipButton.interactable = canUnequip;
            }

            if (selectedRuneText != null)
            {
                selectedRuneText.text = _selectedRune == null
                    ? SelectRuneLabel
                    : $"{_selectedRune.SetType} {(int)_selectedRune.Slot} {RuneUIFormatting.FormatRuneLevel(_selectedRune.Level)} - {RuneUIFormatting.FormatRuneStat(_selectedRune.MainStat, _selectedRune.MainStatValue)}";
            }
        }

        private bool CanEquipSelectedRune()
        {
            if (_currentMonster == null || _selectedRune == null)
            {
                return false;
            }

            int slotIndex = GetSlotIndex(_selectedRune);
            if (slotIndex == InvalidSlotIndex)
            {
                return false;
            }

            RuneData[] equippedRunes = _currentMonster.EquippedRunes;
            return equippedRunes == null ||
                   slotIndex >= equippedRunes.Length ||
                   equippedRunes[slotIndex] != _selectedRune;
        }

        private bool IsSelectedRuneEquippedOnCurrentMonster()
        {
            if (_currentMonster == null || _selectedRune == null || _currentMonster.EquippedRunes == null)
            {
                return false;
            }

            int slotIndex = GetSlotIndex(_selectedRune);
            return slotIndex != InvalidSlotIndex &&
                   slotIndex < _currentMonster.EquippedRunes.Length &&
                   _currentMonster.EquippedRunes[slotIndex] == _selectedRune;
        }

        private void EquipSelectedRune()
        {
            if (!CanEquipSelectedRune())
            {
                return;
            }

            UnequipRuneFromOtherMonsters(_selectedRune);

            if (_currentMonster.EquipRune(_selectedRune))
            {
                if (UIInventorySound.Instance != null)
                {
                    UIInventorySound.Instance.PlayRuneEquip();
                }

                RefreshAll();
            }
            else
            {
                Debug.LogWarning($"[RuneInventoryPanelUI] Failed to equip rune {_selectedRune.RuneName}.");
            }
        }

        private void UnequipSelectedRune()
        {
            if (!IsSelectedRuneEquippedOnCurrentMonster())
            {
                return;
            }

            RuneSlot slot = _selectedRune.Slot;
            if (_currentMonster.UnequipRune(slot))
            {
                if (UIInventorySound.Instance != null)
                {
                    UIInventorySound.Instance.PlayRuneUnequip();
                }

                _selectedRune = null;
                _selectedRuneInstanceId = string.Empty;
                RefreshAll();
            }
        }

        private void UnequipRuneFromOtherMonsters(RuneData rune)
        {
            if (InventoryManager.Instance == null || rune == null)
            {
                return;
            }

            List<MonsterInstance> monsters = InventoryManager.Instance.GetAllMonsters();
            for (int i = 0; i < monsters.Count; i++)
            {
                MonsterInstance monster = monsters[i];
                if (monster == null || monster == _currentMonster || monster.EquippedRunes == null)
                {
                    continue;
                }

                int slotIndex = GetSlotIndex(rune);
                if (slotIndex != InvalidSlotIndex &&
                    slotIndex < monster.EquippedRunes.Length &&
                    monster.EquippedRunes[slotIndex] == rune)
                {
                    monster.UnequipRune(rune.Slot);
                }
            }
        }

        private int GetSlotIndex(RuneData rune)
        {
            if (rune == null)
            {
                return InvalidSlotIndex;
            }

            int slotIndex = (int)rune.Slot - 1;
            return slotIndex >= 0 && slotIndex < GameConstants.Runes.TotalRuneSlots ? slotIndex : InvalidSlotIndex;
        }

        private void UpdateCardSelection()
        {
            for (int i = 0; i < _spawnedCards.Count; i++)
            {
                RuneCardUI card = _spawnedCards[i];
                if (card != null)
                {
                    card.SetSelected(card.Rune == _selectedRune);
                }
            }
        }

        private void ClearCards()
        {
            for (int i = 0; i < _spawnedCards.Count; i++)
            {
                RuneCardUI card = _spawnedCards[i];
                if (card != null)
                {
                    card.OnClicked -= HandleRuneCardClicked;
                    Destroy(card.gameObject);
                }
            }

            _spawnedCards.Clear();
        }

        private void UpdateInventoryCount(int current, int max)
        {
            if (inventoryCountText != null)
            {
                inventoryCountText.text = string.Format(GameConstants.UI.CountFormat, current, max);
            }
        }

        private void SetEmptyInventoryState(bool isEmpty, string message)
        {
            if (emptyInventoryText != null)
            {
                emptyInventoryText.gameObject.SetActive(isEmpty);
                emptyInventoryText.text = message;
            }
        }

        private void HandleRuneAdded(string runeInstanceId, int level)
        {
            RefreshInventory();
        }

        private void HandleRuneRemoved(string runeInstanceId)
        {
            if (_selectedRuneInstanceId == runeInstanceId)
            {
                _selectedRune = null;
                _selectedRuneInstanceId = string.Empty;
            }

            RefreshAll();
        }

        private void HandleMonsterInventoryChanged(MonsterInstance monster)
        {
            RefreshMonsterStrip();
        }

        private void HandleMonsterRemoved(string monsterInstanceId)
        {
            if (_currentMonster != null && _currentMonster.InstanceId == monsterInstanceId)
            {
                _currentMonster = null;
                _selectedRune = null;
                _selectedRuneInstanceId = string.Empty;
                RefreshAll();
                return;
            }

            RefreshMonsterStrip();
        }

        private void ResolveReferences()
        {
            monsterSummaryUI ??= GetComponentInChildren<RuneMonsterSummaryUI>(true);
            equipmentPanel ??= GetComponentInChildren<RuneEquipmentPanelUI>(true);
            setEffectsUI ??= GetComponentInChildren<RuneSetEffectsUI>(true);
            statsPreviewUI ??= GetComponentInChildren<RuneStatsPreviewUI>(true);
            filterUI ??= GetComponentInChildren<RuneInventoryFilterUI>(true);
            slotFilterUI ??= GetComponentInChildren<RuneSlotTabFilterUI>(true);
            monsterStripUI ??= GetComponentInChildren<RuneMonsterStripUI>(true);
        }
    }
}

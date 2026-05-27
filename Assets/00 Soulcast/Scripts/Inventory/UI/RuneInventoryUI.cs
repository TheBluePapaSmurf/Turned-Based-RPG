using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections.Generic;
using System.Linq;
using Soulcast.Combat.Data;

namespace Soulcast.Inventory.UI
{
    [Obsolete("Replaced by new RuneInventoryPanelUI.")]
    public class RuneInventoryUI : MonoBehaviour
    {
        [Header("Filters")]
        [SerializeField] private RuneSlotFilter slotFilter;
        [SerializeField] private RuneSetTypeFilter setTypeFilter;

        [Header("Rune Grid")]
        [SerializeField] private Transform runeGridContent;
        [SerializeField] private GameObject runeItemPrefab;
        [SerializeField] private ScrollRect runeGridScrollRect;

        [Header("Storage Info")]
        [SerializeField] private TextMeshProUGUI storageCountText;

        private List<GameObject> spawnedRuneItems = new List<GameObject>();
        private RuneSlot? currentSlotFilter = null;
        private RuneSetType? currentSetTypeFilter = null;

        private void Awake()
        {
            InitializeFilters();
        }

        private void OnEnable()
        {
            InventoryManager.OnRuneRemoved += HandleRuneRemoved;
            InventoryManager.OnRuneAdded += HandleRuneAdded;
            
            RefreshRuneDisplay();
        }

        private void OnDisable()
        {
            InventoryManager.OnRuneRemoved -= HandleRuneRemoved;
            InventoryManager.OnRuneAdded -= HandleRuneAdded;
        }

        private void HandleRuneRemoved(string runeInstanceId)
        {
            RefreshRuneDisplay();
        }

        private void HandleRuneAdded(string runeInstanceId, int level)
        {
            RefreshRuneDisplay();
        }

        private void InitializeFilters()
        {
            if (slotFilter != null)
            {
                slotFilter.OnSlotFilterChanged += OnSlotFilterChanged;
            }

            if (setTypeFilter != null)
            {
                Dictionary<RuneSetType, int> initialCounts = CalculateRuneSetCounts();
                setTypeFilter.Initialize(initialCounts);
                setTypeFilter.OnSetTypeFilterChanged += OnSetTypeFilterChanged;
            }
        }

        public void RefreshRuneDisplay()
        {
            UpdateRuneGrid();
            UpdateStorageCount();
            UpdateSetTypeFilterCounts();
        }

        private void UpdateRuneGrid()
        {
            ClearRuneGrid();

            var filteredRunes = GetFilteredRunes();
            SpawnRuneItems(filteredRunes);
        }

        private List<RuneData> GetFilteredRunes()
        {
            if (InventoryManager.Instance == null)
            {
                return new List<RuneData>();
            }

            var allRunesWithIds = InventoryManager.Instance.GetAllRunesWithInstanceIds();
            var filteredList = new List<RuneData>();

            foreach (var kvp in allRunesWithIds)
            {
                RuneData rune = kvp.Value;
                
                // Apply slot filter
                if (currentSlotFilter.HasValue && rune.Slot != currentSlotFilter.Value)
                {
                    continue;
                }

                // Apply set type filter
                if (currentSetTypeFilter.HasValue && rune.SetType != currentSetTypeFilter.Value)
                {
                    continue;
                }

                filteredList.Add(rune);
            }

            // Sort by rarity, level, then slot
            return filteredList.OrderByDescending(r => r.Rarity)
                              .ThenByDescending(r => r.Level)
                              .ThenBy(r => r.Slot)
                              .ToList();
        }

        private void SpawnRuneItems(List<RuneData> runes)
        {
            if (runeItemPrefab == null || runeGridContent == null)
            {
                Debug.LogWarning("[RuneInventoryUI] RuneItemPrefab or runeGridContent is not assigned!");
                return;
            }

            var allRunesWithIds = InventoryManager.Instance?.GetAllRunesWithInstanceIds() 
                                 ?? new Dictionary<string, RuneData>();

            foreach (var rune in runes)
            {
                GameObject runeItemGO = Instantiate(runeItemPrefab, runeGridContent);
                RuneItem runeItem = runeItemGO.GetComponent<RuneItem>();

                if (runeItem != null)
                {
                    string instanceId = GetRuneInstanceId(rune, allRunesWithIds);
                    runeItem.Setup(rune, instanceId);
                }

                spawnedRuneItems.Add(runeItemGO);
            }

            if (runeGridScrollRect != null)
            {
                Canvas.ForceUpdateCanvases();
                runeGridScrollRect.verticalNormalizedPosition = 1f;
            }
        }

        private string GetRuneInstanceId(RuneData rune, Dictionary<string, RuneData> allRunesWithIds)
        {
            foreach (var kvp in allRunesWithIds)
            {
                if (kvp.Value == rune)
                {
                    return kvp.Key;
                }
            }
            return string.Empty;
        }

        private void ClearRuneGrid()
        {
            foreach (var item in spawnedRuneItems)
            {
                if (item != null)
                {
                    Destroy(item);
                }
            }

            spawnedRuneItems.Clear();
        }

        private void UpdateStorageCount()
        {
            if (storageCountText == null) return;

            if (InventoryManager.Instance == null)
            {
                storageCountText.text = "0/210";
                return;
            }

            var allRunes = InventoryManager.Instance.GetAllRunes();
            int totalCount = allRunes.Count;
            int maxCount = 210;

            storageCountText.text = $"{totalCount}/{maxCount}";
        }

        private void UpdateSetTypeFilterCounts()
        {
            if (setTypeFilter == null) return;

            Dictionary<RuneSetType, int> counts = CalculateRuneSetCounts();
            setTypeFilter.UpdateCounts(counts);
        }

        private Dictionary<RuneSetType, int> CalculateRuneSetCounts()
        {
            Dictionary<RuneSetType, int> counts = new Dictionary<RuneSetType, int>();

            if (InventoryManager.Instance == null)
            {
                return counts;
            }

            var allRunes = InventoryManager.Instance.GetAllRunes();

            foreach (var rune in allRunes)
            {
                if (rune != null)
                {
                    if (!counts.ContainsKey(rune.SetType))
                    {
                        counts[rune.SetType] = 0;
                    }
                    counts[rune.SetType]++;
                }
            }

            return counts;
        }

        private void OnSlotFilterChanged(RuneSlot? slot)
        {
            currentSlotFilter = slot;
            UpdateRuneGrid();
        }

        private void OnSetTypeFilterChanged(RuneSetType? setType)
        {
            currentSetTypeFilter = setType;
            UpdateRuneGrid();
        }
    }
}

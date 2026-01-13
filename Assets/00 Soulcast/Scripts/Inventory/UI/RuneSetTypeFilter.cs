using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Soulcast.Combat.Data;
using System;
using System.Collections.Generic;

namespace Soulcast.Inventory.UI
{
    public class RuneSetTypeFilter : MonoBehaviour
    {
        public event Action<RuneSetType?> OnSetTypeFilterChanged;

        [Header("Filter UI")]
        [SerializeField] private Transform filterButtonsContainer;
        [SerializeField] private GameObject filterButtonPrefab;
        [SerializeField] private ScrollRect scrollRect;

        [Header("Colors")]
        [SerializeField] private Color selectedColor = new Color(0.2f, 0.5f, 1f, 1f);
        [SerializeField] private Color normalColor = new Color(0.3f, 0.3f, 0.3f, 1f);

        private RuneSetType? currentFilter = null;
        private Dictionary<RuneSetType, RuneSetFilterButton> filterButtons = new Dictionary<RuneSetType, RuneSetFilterButton>();
        private Dictionary<RuneSetType, int> runeCounts = new Dictionary<RuneSetType, int>();

        public void Initialize(Dictionary<RuneSetType, int> counts)
        {
            runeCounts = counts ?? new Dictionary<RuneSetType, int>();
            CreateFilterButtons();
        }

        private void CreateFilterButtons()
        {
            if (filterButtonsContainer == null) return;

            ClearExistingButtons();

            foreach (RuneSetType setType in Enum.GetValues(typeof(RuneSetType)))
            {
                if (setType == RuneSetType.None) continue;

                int count = runeCounts.ContainsKey(setType) ? runeCounts[setType] : 0;
                
                if (count <= 0) continue;

                GameObject buttonObj = CreateFilterButton(setType);
                if (buttonObj != null)
                {
                    buttonObj.transform.SetParent(filterButtonsContainer, false);
                }
            }
        }

        private GameObject CreateFilterButton(RuneSetType setType)
        {
            if (filterButtonPrefab == null)
            {
                Debug.LogError("[RuneSetTypeFilter] filterButtonPrefab is not assigned!");
                return null;
            }

            GameObject buttonObj = Instantiate(filterButtonPrefab, filterButtonsContainer);
            
            RuneSetFilterButton filterButton = buttonObj.GetComponent<RuneSetFilterButton>();
            if (filterButton == null)
            {
                Debug.LogError("[RuneSetTypeFilter] RuneSetFilterButton component missing on prefab!");
                Destroy(buttonObj);
                return null;
            }

            int count = runeCounts.ContainsKey(setType) ? runeCounts[setType] : 0;
            filterButton.Setup(setType, count);

            Button btn = buttonObj.GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.AddListener(() => SetFilter(setType));
            }

            filterButtons[setType] = filterButton;

            return buttonObj;
        }

        private void ClearExistingButtons()
        {
            filterButtons.Clear();

            if (filterButtonsContainer != null)
            {
                for (int i = filterButtonsContainer.childCount - 1; i >= 0; i--)
                {
                    Destroy(filterButtonsContainer.GetChild(i).gameObject);
                }
            }
        }

        private void AddFilterButton(RuneSetType setType)
        {
            GameObject buttonObj = CreateFilterButton(setType);
            if (buttonObj != null)
            {
                buttonObj.transform.SetParent(filterButtonsContainer, false);
            }
        }

        private void RemoveFilterButton(RuneSetType setType)
        {
            if (!filterButtons.ContainsKey(setType)) return;

            RuneSetFilterButton filterButton = filterButtons[setType];
            if (filterButton != null && filterButton.gameObject != null)
            {
                Destroy(filterButton.gameObject);
            }

            filterButtons.Remove(setType);

            if (currentFilter.HasValue && currentFilter.Value == setType)
            {
                ResetFilter();
            }
        }

        public void UpdateCounts(Dictionary<RuneSetType, int> counts)
        {
            runeCounts = counts ?? new Dictionary<RuneSetType, int>();

            List<RuneSetType> setTypesToRemove = new List<RuneSetType>();
            foreach (var kvp in filterButtons)
            {
                int newCount = runeCounts.ContainsKey(kvp.Key) ? runeCounts[kvp.Key] : 0;
                
                if (newCount <= 0)
                {
                    setTypesToRemove.Add(kvp.Key);
                }
                else
                {
                    UpdateFilterButtonCount(kvp.Key);
                }
            }

            foreach (RuneSetType setType in setTypesToRemove)
            {
                RemoveFilterButton(setType);
            }

            foreach (var kvp in runeCounts)
            {
                if (kvp.Value > 0 && !filterButtons.ContainsKey(kvp.Key) && kvp.Key != RuneSetType.None)
                {
                    AddFilterButton(kvp.Key);
                }
            }
        }

        private void UpdateFilterButtonCount(RuneSetType setType)
        {
            if (!filterButtons.ContainsKey(setType)) return;

            int count = runeCounts.ContainsKey(setType) ? runeCounts[setType] : 0;
            RuneSetFilterButton filterButton = filterButtons[setType];

            if (filterButton != null)
            {
                filterButton.UpdateCount(count);
            }
        }

        public void SetFilter(RuneSetType? setType)
        {
            if (currentFilter.HasValue && setType.HasValue && currentFilter.Value == setType.Value)
            {
                ResetFilter();
            }
            else
            {
                currentFilter = setType;
                UpdateButtonHighlights();
                OnSetTypeFilterChanged?.Invoke(currentFilter);
            }
        }

        public RuneSetType? GetCurrentFilter() => currentFilter;

        public void ResetFilter()
        {
            SetFilter(null);
        }

        private void UpdateButtonHighlights()
        {
            foreach (var kvp in filterButtons)
            {
                bool isSelected = currentFilter.HasValue && currentFilter.Value == kvp.Key;
                if (kvp.Value != null)
                {
                    kvp.Value.SetHighlight(isSelected, selectedColor, normalColor);
                }
            }
        }
    }
}

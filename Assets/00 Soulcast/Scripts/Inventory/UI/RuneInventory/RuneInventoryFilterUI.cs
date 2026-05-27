using System;
using System.Collections.Generic;
using Soulcast.Combat.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Soulcast.Inventory.UI
{
    public class RuneInventoryFilterUI : MonoBehaviour
    {
        public event Action<RuneSetType?> OnFilterChanged;

        [Header("Filter Buttons")]
        [SerializeField] private Transform buttonContainer;
        [SerializeField] private Button filterButtonPrefab;
        [SerializeField] private Color normalColor = new Color(0.08f, 0.07f, 0.1f, 0.96f);
        [SerializeField] private Color selectedColor = new Color(0.42f, 0.25f, 0.02f, 0.98f);
        [SerializeField] private Color textColor = new Color(1f, 0.82f, 0.55f);

        private readonly List<Button> spawnedButtons = new List<Button>();
        private RuneSetType? selectedFilter;

        private void Awake()
        {
            EnsureReferences();
        }

        public void BuildFilters(Dictionary<RuneSetType, int> counts)
        {
            EnsureReferences();
            ClearButtons();

            AddFilterButton("All Runes", null, GetTotalCount(counts));
            foreach (RuneSetType setType in Enum.GetValues(typeof(RuneSetType)))
            {
                if (setType == RuneSetType.None)
                {
                    continue;
                }

                counts ??= new Dictionary<RuneSetType, int>();
                counts.TryGetValue(setType, out int count);
                AddFilterButton(setType.ToString(), setType, count);
            }

            UpdateButtonStates();
        }

        private void AddFilterButton(string label, RuneSetType? filter, int count)
        {
            Button button = filterButtonPrefab != null
                ? Instantiate(filterButtonPrefab, buttonContainer)
                : RuneUIFactory.CreateButton(buttonContainer, $"{label} Filter", normalColor);

            button.gameObject.SetActive(true);
            TextMeshProUGUI text = button.GetComponentInChildren<TextMeshProUGUI>(true);
            if (text == null)
            {
                text = RuneUIFactory.CreateText(button.transform, "Label", 14, textColor, TextAlignmentOptions.Center);
            }

            text.text = count > 0 ? $"{label}\n{count}" : label;
            text.color = textColor;

            RuneSetType? capturedFilter = filter;
            button.onClick.AddListener(() =>
            {
                selectedFilter = capturedFilter;
                UpdateButtonStates();
                OnFilterChanged?.Invoke(selectedFilter);
            });

            RuneUIFactory.AddLayoutElement(button.gameObject, 110f, 56f);
            spawnedButtons.Add(button);
        }

        private int GetTotalCount(Dictionary<RuneSetType, int> counts)
        {
            if (counts == null)
            {
                return 0;
            }

            int total = 0;
            foreach (int count in counts.Values)
            {
                total += count;
            }

            return total;
        }

        private void UpdateButtonStates()
        {
            foreach (Button button in spawnedButtons)
            {
                if (button == null)
                {
                    continue;
                }

                Image image = button.GetComponent<Image>();
                if (image == null)
                {
                    continue;
                }

                bool isSelected = button.transform.GetSiblingIndex() == GetSelectedIndex();
                image.color = isSelected ? selectedColor : normalColor;
            }
        }

        private int GetSelectedIndex()
        {
            if (!selectedFilter.HasValue)
            {
                return 0;
            }

            int index = 1;
            foreach (RuneSetType setType in Enum.GetValues(typeof(RuneSetType)))
            {
                if (setType == RuneSetType.None)
                {
                    continue;
                }

                if (setType == selectedFilter.Value)
                {
                    return index;
                }

                index++;
            }

            return 0;
        }

        private void ClearButtons()
        {
            foreach (Button button in spawnedButtons)
            {
                if (button != null)
                {
                    button.onClick.RemoveAllListeners();
                    Destroy(button.gameObject);
                }
            }

            spawnedButtons.Clear();
        }

        private void EnsureReferences()
        {
            if (buttonContainer == null)
            {
                buttonContainer = transform;
            }

            HorizontalLayoutGroup layout = buttonContainer.GetComponent<HorizontalLayoutGroup>();
            if (layout == null)
            {
                layout = buttonContainer.gameObject.AddComponent<HorizontalLayoutGroup>();
                layout.spacing = 6f;
                layout.childControlHeight = true;
                layout.childControlWidth = false;
                layout.childForceExpandWidth = false;
            }
        }
    }
}

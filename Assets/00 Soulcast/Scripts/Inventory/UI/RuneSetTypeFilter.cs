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
        private Dictionary<RuneSetType, FilterButtonUI> filterButtons = new Dictionary<RuneSetType, FilterButtonUI>();
        private Dictionary<RuneSetType, int> runeCounts = new Dictionary<RuneSetType, int>();

        private class FilterButtonUI
        {
            public Button button;
            public TextMeshProUGUI label;
            public TextMeshProUGUI count;
            public Image background;
        }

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
                GameObject buttonObj = new GameObject(setType.ToString() + "Button");
                RectTransform rt = buttonObj.AddComponent<RectTransform>();
                rt.sizeDelta = new Vector2(0, 50);

                Image bg = buttonObj.AddComponent<Image>();
                bg.color = normalColor;

                Button btn = buttonObj.AddComponent<Button>();

                GameObject textObj = new GameObject("Text");
                textObj.transform.SetParent(buttonObj.transform, false);
                RectTransform textRt = textObj.AddComponent<RectTransform>();
                textRt.anchorMin = Vector2.zero;
                textRt.anchorMax = Vector2.one;
                textRt.sizeDelta = Vector2.zero;

                TextMeshProUGUI label = textObj.AddComponent<TextMeshProUGUI>();
                label.text = GetSetTypeName(setType);
                label.alignment = TextAlignmentOptions.Left;
                label.margin = new Vector4(10, 0, 40, 0);
                label.fontSize = 16;

                GameObject countObj = new GameObject("Count");
                countObj.transform.SetParent(buttonObj.transform, false);
                RectTransform countRt = countObj.AddComponent<RectTransform>();
                countRt.anchorMin = new Vector2(1, 0);
                countRt.anchorMax = new Vector2(1, 1);
                countRt.pivot = new Vector2(1, 0.5f);
                countRt.sizeDelta = new Vector2(40, 0);
                countRt.anchoredPosition = new Vector2(-5, 0);

                TextMeshProUGUI countText = countObj.AddComponent<TextMeshProUGUI>();
                countText.alignment = TextAlignmentOptions.Right;
                countText.fontSize = 14;
                countText.color = new Color(0.7f, 0.7f, 0.7f, 1f);

                FilterButtonUI filterUI = new FilterButtonUI
                {
                    button = btn,
                    label = label,
                    count = countText,
                    background = bg
                };

                filterButtons[setType] = filterUI;
                btn.onClick.AddListener(() => SetFilter(setType));

                UpdateFilterButtonCount(setType);

                return buttonObj;
            }

            return null;
        }

        private void ClearExistingButtons()
        {
            filterButtons.Clear();

            if (filterButtonsContainer != null)
            {
                for (int i = filterButtonsContainer.childCount - 1; i >= 0; i--)
                {
                    DestroyImmediate(filterButtonsContainer.GetChild(i).gameObject);
                }
            }
        }

        public void UpdateCounts(Dictionary<RuneSetType, int> counts)
        {
            runeCounts = counts ?? new Dictionary<RuneSetType, int>();

            foreach (RuneSetType setType in filterButtons.Keys)
            {
                UpdateFilterButtonCount(setType);
            }
        }

        private void UpdateFilterButtonCount(RuneSetType setType)
        {
            if (!filterButtons.ContainsKey(setType)) return;

            int count = runeCounts.ContainsKey(setType) ? runeCounts[setType] : 0;
            FilterButtonUI filterUI = filterButtons[setType];

            if (filterUI.count != null)
            {
                filterUI.count.text = count.ToString();
            }
        }

        public void SetFilter(RuneSetType? setType)
        {
            currentFilter = setType;
            UpdateButtonHighlights();
            OnSetTypeFilterChanged?.Invoke(currentFilter);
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
                if (kvp.Value.background != null)
                {
                    kvp.Value.background.color = isSelected ? selectedColor : normalColor;
                }
            }
        }

        private string GetSetTypeName(RuneSetType setType)
        {
            return setType switch
            {
                RuneSetType.Guard => "Guard",
                RuneSetType.Blade => "Blade",
                RuneSetType.Rage => "Rage",
                RuneSetType.Fatal => "Fatal",
                RuneSetType.Swift => "Swift",
                RuneSetType.Focus => "Focus",
                RuneSetType.Endure => "Endure",
                RuneSetType.Energy => "Energy",
                RuneSetType.Vampire => "Vampire",
                RuneSetType.Violent => "Violent",
                RuneSetType.Nemesis => "Nemesis",
                RuneSetType.Will => "Will",
                RuneSetType.Shield => "Shield",
                RuneSetType.Revenge => "Revenge",
                RuneSetType.Despair => "Despair",
                RuneSetType.Destroy => "Destroy",
                RuneSetType.Fight => "Fight",
                RuneSetType.Determination => "Determination",
                RuneSetType.Enhance => "Enhance",
                RuneSetType.Accuracy => "Accuracy",
                RuneSetType.Tolerance => "Tolerance",
                _ => setType.ToString()
            };
        }
    }
}

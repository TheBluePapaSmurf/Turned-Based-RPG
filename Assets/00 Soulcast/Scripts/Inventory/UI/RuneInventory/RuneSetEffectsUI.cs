using System.Collections.Generic;
using Soulcast.Combat;
using Soulcast.Combat.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Soulcast.Inventory.UI
{
    public class RuneSetEffectsUI : MonoBehaviour
    {
        [Header("Rows")]
        [SerializeField] private Transform rowsContainer;
        [SerializeField] private TextMeshProUGUI rowTextPrefab;
        [SerializeField] private TextMeshProUGUI emptyStateText;
        [SerializeField] private bool showPartialSets;

        [Header("Colors")]
        [SerializeField] private Color activeColor = new Color(0.63f, 1f, 0.22f);
        [SerializeField] private Color partialColor = new Color(0.78f, 0.72f, 0.62f);
        [SerializeField] private Color emptyColor = new Color(0.78f, 0.72f, 0.62f);

        private readonly List<GameObject> spawnedRows = new List<GameObject>();

        private void Awake()
        {
            EnsureReferences();
        }

        public void SetRunes(RuneData[] runes)
        {
            ClearRows();
            Dictionary<RuneSetType, int> counts = CountSets(runes);
            bool hasVisibleRows = false;

            foreach (KeyValuePair<RuneSetType, int> pair in counts)
            {
                int requirement = RuneSetRules.GetSetRequirement(pair.Key);
                if (requirement <= 0)
                {
                    continue;
                }

                int completedSets = pair.Value / requirement;
                if (completedSets > 0)
                {
                    string suffix = completedSets > 1 ? $" x{completedSets}" : string.Empty;
                    AddRow($"{requirement} Set {pair.Key}{suffix}", RuneSetBonus.GetSetBonusDescription(pair.Key), activeColor);
                    hasVisibleRows = true;
                }
                else if (showPartialSets)
                {
                    AddRow($"{pair.Key} {pair.Value}/{requirement}", "Partial", partialColor);
                    hasVisibleRows = true;
                }
            }

            if (emptyStateText != null)
            {
                emptyStateText.gameObject.SetActive(!hasVisibleRows);
                emptyStateText.text = "No active set effects";
                emptyStateText.color = emptyColor;
            }
        }

        private Dictionary<RuneSetType, int> CountSets(RuneData[] runes)
        {
            Dictionary<RuneSetType, int> counts = new Dictionary<RuneSetType, int>();
            if (runes == null)
            {
                return counts;
            }

            foreach (RuneData rune in runes)
            {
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

        private void AddRow(string label, string bonus, Color color)
        {
            TextMeshProUGUI row = rowTextPrefab != null
                ? Instantiate(rowTextPrefab, rowsContainer)
                : RuneUIFactory.CreateText(rowsContainer, "Set Effect Row", 18, color, TextAlignmentOptions.Left);

            row.gameObject.SetActive(true);
            row.color = color;
            row.text = $"{label}    {bonus}";
            spawnedRows.Add(row.gameObject);
        }

        private void ClearRows()
        {
            foreach (GameObject row in spawnedRows)
            {
                if (row != null)
                {
                    Destroy(row);
                }
            }

            spawnedRows.Clear();
        }

        private void EnsureReferences()
        {
            if (rowsContainer == null)
            {
                rowsContainer = transform;
            }

            VerticalLayoutGroup layout = rowsContainer.GetComponent<VerticalLayoutGroup>();
            if (layout == null)
            {
                layout = rowsContainer.gameObject.AddComponent<VerticalLayoutGroup>();
                layout.spacing = 6f;
                layout.childControlWidth = true;
                layout.childControlHeight = true;
                layout.childForceExpandHeight = false;
            }

            if (emptyStateText == null)
            {
                emptyStateText = RuneUIFactory.CreateText(rowsContainer, "Empty Set Effects", 18, emptyColor, TextAlignmentOptions.Center);
            }
        }
    }
}

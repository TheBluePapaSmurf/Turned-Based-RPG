using System.Collections.Generic;
using Soulcast.Combat;
using Soulcast.Combat.Data;
using TMPro;
using UnityEngine;

namespace Soulcast.Inventory.UI
{
    public class RuneSetEffectsUI : MonoBehaviour
    {
        private const string EmptyStateLabel = "No active set effects";

        [Header("Rows")]
        [SerializeField] private Transform rowsContainer;
        [SerializeField] private TextMeshProUGUI rowTextPrefab;
        [SerializeField] private TextMeshProUGUI emptyStateText;
        [SerializeField] private bool showPartialSets;

        [Header("Colors")]
        [SerializeField] private Color activeColor = new Color(0.64f, 0.92f, 1f);
        [SerializeField] private Color partialColor = new Color(0.78f, 0.72f, 0.62f);
        [SerializeField] private Color emptyColor = new Color(0.78f, 0.72f, 0.62f);

        private readonly List<GameObject> _spawnedRows = new List<GameObject>();

        public void SetRunes(RuneData[] runes)
        {
            ClearRows();

            if (rowsContainer == null)
            {
                SetEmptyState(true);
                return;
            }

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
                    AddRow($"{pair.Key}{suffix}", RuneSetBonus.GetSetBonusDescription(pair.Key), activeColor);
                    hasVisibleRows = true;
                }
                else if (showPartialSets)
                {
                    AddRow($"{pair.Key} {pair.Value}/{requirement}", "Partial", partialColor);
                    hasVisibleRows = true;
                }
            }

            SetEmptyState(!hasVisibleRows);
        }

        private Dictionary<RuneSetType, int> CountSets(RuneData[] runes)
        {
            Dictionary<RuneSetType, int> counts = new Dictionary<RuneSetType, int>();
            if (runes == null)
            {
                return counts;
            }

            for (int i = 0; i < runes.Length; i++)
            {
                RuneData rune = runes[i];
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
                : RuneUIFactory.CreateText(rowsContainer, "Set Effect Row", 16, color, TextAlignmentOptions.Left);

            row.gameObject.SetActive(true);
            row.color = color;
            row.text = $"{label}: {bonus}";
            _spawnedRows.Add(row.gameObject);
        }

        private void ClearRows()
        {
            for (int i = 0; i < _spawnedRows.Count; i++)
            {
                if (_spawnedRows[i] != null)
                {
                    Destroy(_spawnedRows[i]);
                }
            }

            _spawnedRows.Clear();
        }

        private void SetEmptyState(bool visible)
        {
            if (emptyStateText != null)
            {
                emptyStateText.gameObject.SetActive(visible);
                emptyStateText.text = EmptyStateLabel;
                emptyStateText.color = emptyColor;
            }
        }
    }
}

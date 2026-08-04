using System;
using System.Collections.Generic;
using Soulcast.Combat;
using Soulcast.Combat.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Soulcast.Inventory.UI
{
    public class RuneInventoryFilterUI : MonoBehaviour
    {
        private const string AllRunesLabel = "All";
        private const string AllRunesDescription = "All rune sets";

        public event Action<RuneSetType?> OnFilterChanged;

        [Header("Filter Rows")]
        [SerializeField] private Transform rowContainer;
        [SerializeField] private RuneSetFilterRowUI filterRowPrefab;
        [SerializeField] private RuneIconDatabase iconDatabase;

        [Header("Fallback Text")]
        [SerializeField] private TextMeshProUGUI emptyText;

        private readonly List<RuneSetFilterRowUI> _spawnedRows = new List<RuneSetFilterRowUI>();
        private RuneSetType? _selectedFilter;

        public RuneSetType? CurrentFilter => _selectedFilter;

        public void BuildFilters(Dictionary<RuneSetType, int> counts)
        {
            ClearRows();

            if (rowContainer == null || filterRowPrefab == null)
            {
                SetEmptyState(true);
                Debug.LogWarning("[RuneInventoryFilterUI] Filter row container or row prefab is not assigned.");
                return;
            }

            SetEmptyState(false);
            Dictionary<RuneSetType, int> safeCounts = counts ?? new Dictionary<RuneSetType, int>();
            AddFilterRow(null, GetTotalCount(safeCounts));

            foreach (RuneSetType setType in Enum.GetValues(typeof(RuneSetType)))
            {
                if (setType == RuneSetType.None)
                {
                    continue;
                }

                safeCounts.TryGetValue(setType, out int count);
                AddFilterRow(setType, count);
            }

            UpdateRowStates();
        }

        public void SetFilter(RuneSetType? setType)
        {
            _selectedFilter = setType;
            UpdateRowStates();
            OnFilterChanged?.Invoke(_selectedFilter);
        }

        private void AddFilterRow(RuneSetType? setType, int count)
        {
            RuneSetFilterRowUI row = Instantiate(filterRowPrefab, rowContainer);
            row.gameObject.SetActive(true);
            row.OnClicked += HandleRowClicked;

            Sprite icon = setType.HasValue && iconDatabase != null
                ? iconDatabase.GetIconForSet(setType.Value)
                : null;
            string bonus = setType.HasValue ? GetSetBonusDescription(setType.Value) : AllRunesDescription;
            row.Setup(setType, count, icon, bonus, FiltersMatch(_selectedFilter, setType));

            _spawnedRows.Add(row);
        }

        private void HandleRowClicked(RuneSetType? setType)
        {
            SetFilter(setType);
        }

        private void UpdateRowStates()
        {
            for (int i = 0; i < _spawnedRows.Count; i++)
            {
                RuneSetFilterRowUI row = _spawnedRows[i];
                if (row == null)
                {
                    continue;
                }

                RuneSetType? rowFilter = i == 0 ? null : GetSetTypeForRowIndex(i);
                row.SetSelected(FiltersMatch(_selectedFilter, rowFilter));
            }
        }

        private RuneSetType? GetSetTypeForRowIndex(int rowIndex)
        {
            int currentIndex = 1;
            foreach (RuneSetType setType in Enum.GetValues(typeof(RuneSetType)))
            {
                if (setType == RuneSetType.None)
                {
                    continue;
                }

                if (currentIndex == rowIndex)
                {
                    return setType;
                }

                currentIndex++;
            }

            return null;
        }

        private bool FiltersMatch(RuneSetType? first, RuneSetType? second)
        {
            return (!first.HasValue && !second.HasValue) ||
                   (first.HasValue && second.HasValue && first.Value == second.Value);
        }

        private int GetTotalCount(Dictionary<RuneSetType, int> counts)
        {
            int total = 0;
            foreach (int count in counts.Values)
            {
                total += count;
            }

            return total;
        }

        private string GetSetBonusDescription(RuneSetType setType)
        {
            RuneSetBonusData bonusData = RuneSetBonus.GetSetBonus(setType);
            int requirement = RuneSetRules.GetSetRequirement(setType);

            string value = setType switch
            {
                RuneSetType.Energy => FormatPercentBonus("HP", bonusData.effectValue),
                RuneSetType.Guard => FormatPercentBonus("DEF", bonusData.effectValue),
                RuneSetType.Swift => FormatPercentBonus("SPD", bonusData.effectValue),
                RuneSetType.Blade => FormatFlatBonus("CRI Rate", bonusData.statBonus.criticalRate),
                RuneSetType.Rage => FormatFlatBonus("CRI DMG", bonusData.statBonus.criticalDamage),
                RuneSetType.Focus => FormatFlatBonus("Accuracy", bonusData.statBonus.accuracy),
                RuneSetType.Endure => FormatFlatBonus("Resistance", bonusData.statBonus.resistance),
                RuneSetType.Fatal => FormatPercentBonus("ATK", bonusData.effectValue),
                RuneSetType.Vampire => $"{bonusData.effectValue}% Lifesteal",
                RuneSetType.Violent => $"{bonusData.effectValue}% Extra Turn",
                RuneSetType.Nemesis => $"{bonusData.effectValue}% ATB when hit",
                RuneSetType.Will => "Immunity 1 turn",
                RuneSetType.Shield => $"{bonusData.effectValue}% HP Shield",
                RuneSetType.Revenge => $"{bonusData.effectValue}% Counter",
                RuneSetType.Despair => $"{bonusData.effectValue}% Stun",
                RuneSetType.Destroy => $"{bonusData.effectValue}% Max HP DMG",
                RuneSetType.Fight => FormatPercentBonus("ATK", bonusData.effectValue),
                RuneSetType.Determination => FormatPercentBonus("DEF", bonusData.effectValue),
                RuneSetType.Enhance => FormatPercentBonus("HP", bonusData.effectValue),
                RuneSetType.Accuracy => FormatFlatBonus("Accuracy", bonusData.statBonus.accuracy),
                RuneSetType.Tolerance => FormatFlatBonus("Resistance", bonusData.statBonus.resistance),
                _ => AllRunesLabel
            };

            return $"Set of {requirement}: {value}";
        }

        private string FormatPercentBonus(string label, float value)
        {
            return $"{label} +{value}%";
        }

        private string FormatFlatBonus(string label, int value)
        {
            return $"{label} +{value}%";
        }

        private void ClearRows()
        {
            for (int i = 0; i < _spawnedRows.Count; i++)
            {
                RuneSetFilterRowUI row = _spawnedRows[i];
                if (row != null)
                {
                    row.OnClicked -= HandleRowClicked;
                    Destroy(row.gameObject);
                }
            }

            _spawnedRows.Clear();
        }

        private void SetEmptyState(bool visible)
        {
            if (emptyText != null)
            {
                emptyText.gameObject.SetActive(visible);
            }
        }
    }
}

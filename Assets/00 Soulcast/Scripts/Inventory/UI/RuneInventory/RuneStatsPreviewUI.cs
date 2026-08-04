using System.Collections.Generic;
using Soulcast.Combat;
using Soulcast.Combat.Data;
using Soulcast.Combat.Monsters;
using Soulcast.Combat.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Soulcast.Inventory.UI
{
    public class RuneStatsPreviewUI : MonoBehaviour
    {
        private const string EmptyStateLabel = "No monster selected";
        private const string PreviewSeparator = " -> ";

        [Header("Rows")]
        [SerializeField] private Transform rowsContainer;
        [SerializeField] private TextMeshProUGUI emptyStateText;
        [SerializeField] private Color labelColor = new Color(0.88f, 0.96f, 1f);
        [SerializeField] private Color valueColor = Color.white;
        [SerializeField] private Color improvedColor = new Color(0.55f, 0.95f, 1f);
        [SerializeField] private Color reducedColor = new Color(1f, 0.62f, 0.62f);

        private readonly List<GameObject> _spawnedRows = new List<GameObject>();

        public void SetStats(MonsterInstance monster, RuneData previewRune)
        {
            ClearRows();

            if (monster == null || monster.MonsterData == null || rowsContainer == null)
            {
                SetEmptyState(true);
                return;
            }

            SetEmptyState(false);

            BaseStats baseStats = monster.GetBaseStatsWithoutRunes();
            BaseStats currentStats = CalculateStats(monster, monster.EquippedRunes);
            BaseStats previewStats = previewRune != null
                ? CalculateStats(monster, BuildPreviewRunes(monster, previewRune))
                : currentStats;

            AddStatRow("HP", baseStats.healthPoints, currentStats.healthPoints, previewStats.healthPoints, false);
            AddStatRow("ATK", baseStats.attack, currentStats.attack, previewStats.attack, false);
            AddStatRow("DEF", baseStats.defense, currentStats.defense, previewStats.defense, false);
            AddStatRow("SPD", baseStats.speed, currentStats.speed, previewStats.speed, false);
            AddStatRow("CRI Rate", baseStats.criticalRate, currentStats.criticalRate, previewStats.criticalRate, true);
            AddStatRow("CRI DMG", baseStats.criticalDamage, currentStats.criticalDamage, previewStats.criticalDamage, true);
            AddStatRow("ACC", baseStats.accuracy, currentStats.accuracy, previewStats.accuracy, true);
            AddStatRow("RES", baseStats.resistance, currentStats.resistance, previewStats.resistance, true);
        }

        private BaseStats CalculateStats(MonsterInstance monster, RuneData[] runes)
        {
            return StatsCalculator.CalculateFinalStats(
                monster.MonsterData,
                monster.CurrentLevel,
                monster.CurrentStars,
                runes,
                monster.IsEnemy,
                monster.ChapterId,
                evolutionStage: monster.CurrentEvolutionStage);
        }

        private RuneData[] BuildPreviewRunes(MonsterInstance monster, RuneData previewRune)
        {
            RuneData[] previewRunes = new RuneData[GameConstants.Runes.TotalRuneSlots];
            if (monster.EquippedRunes != null)
            {
                for (int i = 0; i < Mathf.Min(previewRunes.Length, monster.EquippedRunes.Length); i++)
                {
                    previewRunes[i] = monster.EquippedRunes[i];
                }
            }

            int slotIndex = (int)previewRune.Slot - 1;
            if (slotIndex >= 0 && slotIndex < previewRunes.Length)
            {
                previewRunes[slotIndex] = previewRune;
            }

            return previewRunes;
        }

        private void AddStatRow(string label, int baseValue, int currentValue, int previewValue, bool percent)
        {
            GameObject row = new GameObject($"{label} Row", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            row.transform.SetParent(rowsContainer, false);

            HorizontalLayoutGroup layout = row.GetComponent<HorizontalLayoutGroup>();
            layout.spacing = 8f;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;

            TextMeshProUGUI labelText = RuneUIFactory.CreateText(row.transform, "Label", 16, labelColor, TextAlignmentOptions.Left);
            TextMeshProUGUI valueText = RuneUIFactory.CreateText(row.transform, "Value", 16, valueColor, TextAlignmentOptions.Right);

            RuneUIFactory.AddLayoutElement(labelText.gameObject, 88f, 24f);
            RuneUIFactory.AddLayoutElement(valueText.gameObject, 210f, 24f, 1);

            labelText.fontStyle = FontStyles.Bold;
            labelText.text = label;
            valueText.text = FormatCurrentAndPreview(baseValue, currentValue, previewValue, percent);
            valueText.color = GetPreviewColor(currentValue, previewValue);
            valueText.textWrappingMode = TextWrappingModes.NoWrap;

            _spawnedRows.Add(row);
        }

        private string FormatCurrentAndPreview(int baseValue, int currentValue, int previewValue, bool percent)
        {
            int bonus = currentValue - baseValue;
            string currentText = bonus > 0
                ? $"{FormatValue(currentValue, percent)} (+{FormatValue(bonus, percent)})"
                : FormatValue(currentValue, percent);

            if (previewValue == currentValue)
            {
                return currentText;
            }

            return currentText + PreviewSeparator + FormatValue(previewValue, percent);
        }

        private string FormatValue(int value, bool percent)
        {
            return percent ? $"{value}%" : value.ToString("N0");
        }

        private Color GetPreviewColor(int currentValue, int previewValue)
        {
            if (previewValue > currentValue)
            {
                return improvedColor;
            }

            if (previewValue < currentValue)
            {
                return reducedColor;
            }

            return valueColor;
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
            }
        }
    }
}

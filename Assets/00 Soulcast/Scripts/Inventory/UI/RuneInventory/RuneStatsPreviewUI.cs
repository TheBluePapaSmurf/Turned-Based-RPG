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
        [Header("Rows")]
        [SerializeField] private Transform rowsContainer;
        [SerializeField] private Color labelColor = new Color(1f, 0.78f, 0.45f);
        [SerializeField] private Color valueColor = Color.white;
        [SerializeField] private Color improvedColor = new Color(0.56f, 1f, 0.2f);

        private readonly List<GameObject> spawnedRows = new List<GameObject>();

        private void Awake()
        {
            EnsureReferences();
        }

        public void SetStats(MonsterInstance monster, RuneData previewRune)
        {
            ClearRows();
            AddHeaderRow();

            if (monster == null || monster.MonsterData == null)
            {
                return;
            }

            BaseStats baseStats = monster.GetBaseStatsWithoutRunes();
            BaseStats currentStats = CalculateStats(monster, monster.EquippedRunes);
            BaseStats afterStats = previewRune != null
                ? CalculateStats(monster, BuildPreviewRunes(monster, previewRune))
                : currentStats;

            AddStatRow("HP", baseStats.healthPoints, currentStats.healthPoints, afterStats.healthPoints, false);
            AddStatRow("ATK", baseStats.attack, currentStats.attack, afterStats.attack, false);
            AddStatRow("DEF", baseStats.defense, currentStats.defense, afterStats.defense, false);
            AddStatRow("SPD", baseStats.speed, currentStats.speed, afterStats.speed, false);
            AddStatRow("Critical Rate", baseStats.criticalRate, currentStats.criticalRate, afterStats.criticalRate, true);
            AddStatRow("Critical Damage", baseStats.criticalDamage, currentStats.criticalDamage, afterStats.criticalDamage, true);
            AddStatRow("Accuracy", baseStats.accuracy, currentStats.accuracy, afterStats.accuracy, true);
            AddStatRow("Resistance", baseStats.resistance, currentStats.resistance, afterStats.resistance, true);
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
            RuneData[] previewRunes = new RuneData[6];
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

        private void AddHeaderRow()
        {
            CreateRow("Stat", "Base", "Current", "After", valueColor);
        }

        private void AddStatRow(string label, int baseValue, int currentValue, int afterValue, bool percent)
        {
            string baseText = FormatValue(baseValue, percent);
            string currentText = FormatValue(currentValue, percent);
            string afterText = FormatValue(afterValue, percent);

            if (afterValue > currentValue)
            {
                afterText = $"{afterText} +";
            }

            CreateRow(label, baseText, currentText, afterText, afterValue > currentValue ? improvedColor : valueColor);
        }

        private string FormatValue(int value, bool percent)
        {
            return percent ? $"{value}%" : value.ToString("N0");
        }

        private void CreateRow(string label, string baseValue, string currentValue, string afterValue, Color afterColor)
        {
            GameObject row = new GameObject($"{label} Row", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            row.transform.SetParent(rowsContainer, false);

            HorizontalLayoutGroup layout = row.GetComponent<HorizontalLayoutGroup>();
            layout.spacing = 8f;
            layout.childControlHeight = true;
            layout.childControlWidth = true;
            layout.childForceExpandWidth = false;

            TextMeshProUGUI labelText = CreateCell(row.transform, label, labelColor, 130f, TextAlignmentOptions.Left);
            TextMeshProUGUI baseText = CreateCell(row.transform, baseValue, valueColor, 95f, TextAlignmentOptions.Right);
            TextMeshProUGUI currentText = CreateCell(row.transform, currentValue, valueColor, 95f, TextAlignmentOptions.Right);
            TextMeshProUGUI afterText = CreateCell(row.transform, afterValue, afterColor, 95f, TextAlignmentOptions.Right);

            labelText.fontStyle = label == "Stat" ? FontStyles.Bold : FontStyles.Normal;
            baseText.fontStyle = label == "Stat" ? FontStyles.Bold : FontStyles.Normal;
            currentText.fontStyle = label == "Stat" ? FontStyles.Bold : FontStyles.Normal;
            afterText.fontStyle = label == "Stat" ? FontStyles.Bold : FontStyles.Normal;

            spawnedRows.Add(row);
        }

        private TextMeshProUGUI CreateCell(Transform parent, string value, Color color, float width, TextAlignmentOptions alignment)
        {
            TextMeshProUGUI cell = RuneUIFactory.CreateText(parent, "Cell", 15, color, alignment);
            RuneUIFactory.AddLayoutElement(cell.gameObject, width, 24f);
            cell.text = value;
            cell.textWrappingMode = TextWrappingModes.NoWrap;
            return cell;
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
                layout.spacing = 4f;
                layout.childControlWidth = true;
                layout.childControlHeight = true;
                layout.childForceExpandHeight = false;
            }
        }
    }
}

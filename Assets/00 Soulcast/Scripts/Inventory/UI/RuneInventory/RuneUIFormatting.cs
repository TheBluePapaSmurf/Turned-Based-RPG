using System.Collections.Generic;
using System.Text;
using Soulcast.Combat.Data;
using Soulcast.Combat.Monsters;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Soulcast.Inventory.UI
{
    internal static class RuneUIFormatting
    {
        public static string FormatRuneLevel(int level)
        {
            return level > 0 ? $"+{level}" : string.Empty;
        }

        public static string FormatRarityStars(RuneRarity rarity)
        {
            int starCount = rarity switch
            {
                RuneRarity.Common => 1,
                RuneRarity.Rare => 2,
                RuneRarity.Heroic => 3,
                RuneRarity.Legendary => 4,
                RuneRarity.Ancient => 5,
                _ => 1
            };

            return new string('*', starCount);
        }

        public static string FormatRuneStat(RuneStat stat, int value)
        {
            return $"{GetStatLabel(stat)} +{value}{(IsPercentStat(stat) ? "%" : string.Empty)}";
        }

        public static string GetStatLabel(RuneStat stat)
        {
            return stat switch
            {
                RuneStat.HealthPointsFlat or RuneStat.HealthPointsPercent => "HP",
                RuneStat.AttackFlat or RuneStat.AttackPercent => "ATK",
                RuneStat.DefenseFlat or RuneStat.DefensePercent => "DEF",
                RuneStat.SpeedFlat => "SPD",
                RuneStat.CriticalRate => "CRI Rate",
                RuneStat.CriticalDamage => "CRI DMG",
                RuneStat.Accuracy => "Accuracy",
                RuneStat.Resistance => "Resistance",
                _ => stat.ToString()
            };
        }

        public static bool IsPercentStat(RuneStat stat)
        {
            return stat == RuneStat.HealthPointsPercent ||
                   stat == RuneStat.AttackPercent ||
                   stat == RuneStat.DefensePercent ||
                   stat == RuneStat.CriticalRate ||
                   stat == RuneStat.CriticalDamage ||
                   stat == RuneStat.Accuracy ||
                   stat == RuneStat.Resistance;
        }

        public static string FormatSubStats(RuneData rune)
        {
            if (rune == null || rune.SubStats == null || rune.SubStats.Length == 0)
            {
                return string.Empty;
            }

            StringBuilder builder = new StringBuilder();
            foreach (RuneSubStat subStat in rune.SubStats)
            {
                if (subStat == null || subStat.value <= 0)
                {
                    continue;
                }

                if (builder.Length > 0)
                {
                    builder.AppendLine();
                }

                builder.Append(FormatRuneStat(subStat.stat, subStat.value));
            }

            return builder.ToString();
        }

        public static string GetRuneInstanceId(RuneData rune, Dictionary<string, RuneData> runesById)
        {
            if (rune == null || runesById == null)
            {
                return string.Empty;
            }

            foreach (KeyValuePair<string, RuneData> pair in runesById)
            {
                if (pair.Value == rune)
                {
                    return pair.Key;
                }
            }

            return string.Empty;
        }

        public static bool IsRuneEquipped(RuneData rune)
        {
            return GetRuneOwner(rune) != null;
        }

        public static MonsterInstance GetRuneOwner(RuneData rune)
        {
            if (rune == null || InventoryManager.Instance == null)
            {
                return null;
            }

            List<MonsterInstance> monsters = InventoryManager.Instance.GetAllMonsters();
            foreach (MonsterInstance monster in monsters)
            {
                if (monster?.EquippedRunes == null)
                {
                    continue;
                }

                foreach (RuneData equippedRune in monster.EquippedRunes)
                {
                    if (equippedRune == rune)
                    {
                        return monster;
                    }
                }
            }

            return null;
        }

        public static Color RarityColor(RuneRarity rarity)
        {
            return rarity switch
            {
                RuneRarity.Common => new Color(0.82f, 0.82f, 0.82f),
                RuneRarity.Rare => new Color(0.38f, 0.68f, 1f),
                RuneRarity.Heroic => new Color(0.9f, 0.32f, 1f),
                RuneRarity.Legendary => new Color(1f, 0.72f, 0.12f),
                RuneRarity.Ancient => new Color(0.35f, 1f, 0.72f),
                _ => Color.white
            };
        }
    }

    internal static class RuneUIFactory
    {
        public static TextMeshProUGUI CreateText(Transform parent, string name, int size, Color color, TextAlignmentOptions alignment)
        {
            GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            textObject.transform.SetParent(parent, false);

            TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>();
            text.fontSize = size;
            text.color = color;
            text.alignment = alignment;
            text.textWrappingMode = TextWrappingModes.Normal;
            text.raycastTarget = false;

            return text;
        }

        public static Button CreateButton(Transform parent, string name, Color normalColor)
        {
            GameObject buttonObject = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(parent, false);

            Image image = buttonObject.GetComponent<Image>();
            image.color = normalColor;

            Button button = buttonObject.GetComponent<Button>();
            ColorBlock colors = button.colors;
            colors.normalColor = normalColor;
            colors.highlightedColor = normalColor * 1.2f;
            colors.pressedColor = normalColor * 0.8f;
            colors.selectedColor = normalColor * 1.2f;
            button.colors = colors;

            return button;
        }

        public static void AddLayoutElement(GameObject gameObject, float preferredWidth = -1f, float preferredHeight = -1f, int flexibleWidth = 0, int flexibleHeight = 0)
        {
            LayoutElement layoutElement = gameObject.GetComponent<LayoutElement>();
            if (layoutElement == null)
            {
                layoutElement = gameObject.AddComponent<LayoutElement>();
            }

            layoutElement.preferredWidth = preferredWidth;
            layoutElement.preferredHeight = preferredHeight;
            layoutElement.flexibleWidth = flexibleWidth;
            layoutElement.flexibleHeight = flexibleHeight;
        }
    }
}

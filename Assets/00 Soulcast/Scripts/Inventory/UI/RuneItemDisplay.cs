using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Soulcast.Combat.Data;
using System;

namespace Soulcast.Inventory.UI
{
    public class RuneItemDisplay : MonoBehaviour
    {
        public event Action<RuneData, string> OnRuneClicked;

        [Header("Visual Components")]
        [SerializeField] private Image background;
        [SerializeField] private Image runeIcon;
        [SerializeField] private Image setTypeIcon;
        [SerializeField] private GameObject[] starIndicators;

        [Header("Text Elements")]
        [SerializeField] private TextMeshProUGUI mainStatText;
        [SerializeField] private TextMeshProUGUI slotNumberText;

        [Header("Status")]
        [SerializeField] private GameObject equippedBadge;
        [SerializeField] private Button button;

        private RuneData runeData;
        private string runeInstanceId;
        private bool isEquipped;

        private void Awake()
        {
            if (button != null)
            {
                button.onClick.AddListener(OnClick);
            }
        }

        public void Setup(RuneData rune, string instanceId, bool equipped)
        {
            runeData = rune;
            runeInstanceId = instanceId;
            isEquipped = equipped;

            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            if (runeData == null) return;

            if (runeIcon != null && runeData.Icon != null)
            {
                runeIcon.sprite = runeData.Icon;
                runeIcon.enabled = true;
            }

            UpdateStars(runeData.Rarity);
            UpdateMainStat(runeData.MainStat, runeData.MainStatValue);
            UpdateSlotNumber(runeData.Slot);
            UpdateSetTypeIcon(runeData.SetType);

            if (equippedBadge != null)
            {
                equippedBadge.SetActive(isEquipped);
            }
        }

        private void UpdateStars(RuneRarity rarity)
        {
            if (starIndicators == null || starIndicators.Length == 0) return;

            int starCount = GetStarCountForRarity(rarity);

            for (int i = 0; i < starIndicators.Length; i++)
            {
                if (starIndicators[i] != null)
                {
                    starIndicators[i].SetActive(i < starCount);
                }
            }
        }

        private int GetStarCountForRarity(RuneRarity rarity)
        {
            return rarity switch
            {
                RuneRarity.Common => 1,
                RuneRarity.Rare => 2,
                RuneRarity.Heroic => 3,
                RuneRarity.Legendary => 4,
                RuneRarity.Ancient => 5,
                _ => 1
            };
        }

        private void UpdateMainStat(RuneStat stat, int value)
        {
            if (mainStatText == null) return;

            string statSymbol = GetStatSymbol(stat);
            bool isPercent = IsPercentStat(stat);

            mainStatText.text = $"{statSymbol} +{value}{(isPercent ? "%" : "")}";
        }

        private string GetStatSymbol(RuneStat stat)
        {
            return stat switch
            {
                RuneStat.AttackFlat or RuneStat.AttackPercent => "ATK",
                RuneStat.DefenseFlat or RuneStat.DefensePercent => "DEF",
                RuneStat.HealthPointsFlat or RuneStat.HealthPointsPercent => "HP",
                RuneStat.SpeedFlat => "SPD",
                RuneStat.CriticalRate => "C.Rate",
                RuneStat.CriticalDamage => "C.Dmg",
                RuneStat.Accuracy => "ACC",
                RuneStat.Resistance => "RES",
                _ => "???"
            };
        }

        private bool IsPercentStat(RuneStat stat)
        {
            return stat == RuneStat.AttackPercent ||
                   stat == RuneStat.DefensePercent ||
                   stat == RuneStat.HealthPointsPercent ||
                   stat == RuneStat.CriticalRate ||
                   stat == RuneStat.CriticalDamage ||
                   stat == RuneStat.Accuracy ||
                   stat == RuneStat.Resistance;
        }

        private void UpdateSlotNumber(RuneSlot slot)
        {
            if (slotNumberText == null) return;

            slotNumberText.text = ((int)slot).ToString();
        }

        private void UpdateSetTypeIcon(RuneSetType setType)
        {
            if (setTypeIcon == null) return;

            setTypeIcon.enabled = false;
        }

        private void OnClick()
        {
            OnRuneClicked?.Invoke(runeData, runeInstanceId);
        }

        public RuneData GetRuneData() => runeData;
        public string GetInstanceId() => runeInstanceId;
        public bool IsEquipped() => isEquipped;
    }
}

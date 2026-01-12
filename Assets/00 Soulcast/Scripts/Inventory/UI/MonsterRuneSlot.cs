using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System;
using Soulcast.Combat.Data;

namespace Soulcast.Inventory.UI
{
    public class MonsterRuneSlot : MonoBehaviour, IPointerClickHandler
    {
        public event Action OnSlotClicked;

        [Header("UI References")]
        [SerializeField] private Image runeIcon;
        [SerializeField] private Image slotBackground;
        [SerializeField] private TextMeshProUGUI slotNumberText;
        [SerializeField] private TextMeshProUGUI mainStatText;
        [SerializeField] private GameObject emptyState;
        [SerializeField] private GameObject equippedState;

        [Header("Colors")]
        [SerializeField] private Color emptyColor = new Color(0.5f, 0.5f, 0.5f, 0.5f);
        [SerializeField] private Color equippedColor = Color.white;

        private RuneData currentRune;
        private int slotNumber;

        public void SetRune(RuneData rune, int slot)
        {
            currentRune = rune;
            slotNumber = slot;

            if (slotNumberText != null)
                slotNumberText.text = slot.ToString();

            if (rune == null)
            {
                ShowEmptyState();
            }
            else
            {
                ShowEquippedRune(rune);
            }
        }

        private void ShowEmptyState()
        {
            if (emptyState != null)
                emptyState.SetActive(true);

            if (equippedState != null)
                equippedState.SetActive(false);

            if (slotBackground != null)
                slotBackground.color = emptyColor;

            if (runeIcon != null)
                runeIcon.enabled = false;

            if (mainStatText != null)
                mainStatText.text = "";
        }

        private void ShowEquippedRune(RuneData rune)
        {
            if (emptyState != null)
                emptyState.SetActive(false);

            if (equippedState != null)
                equippedState.SetActive(true);

            if (slotBackground != null)
                slotBackground.color = equippedColor;

            if (runeIcon != null)
            {
                runeIcon.enabled = true;
                runeIcon.sprite = GetRuneIcon(rune.SetType);
            }

            if (mainStatText != null)
            {
                string mainStatType = GetStatAbbreviation(rune.MainStat);
                string mainStatValue = FormatStatValue(rune.MainStat, rune.MainStatValue);
                mainStatText.text = $"{mainStatType}\n{mainStatValue}";
            }
        }

        private Sprite GetRuneIcon(RuneSetType set)
        {
            return null;
        }

        private string GetStatAbbreviation(RuneStat statType)
        {
            return statType switch
            {
                RuneStat.HealthPointsFlat => "HP",
                RuneStat.HealthPointsPercent => "HP%",
                RuneStat.AttackFlat => "ATK",
                RuneStat.AttackPercent => "ATK%",
                RuneStat.DefenseFlat => "DEF",
                RuneStat.DefensePercent => "DEF%",
                RuneStat.SpeedFlat => "SPD",
                RuneStat.CriticalRate => "CRI Rate",
                RuneStat.CriticalDamage => "CRI Dmg",
                RuneStat.Resistance => "RES",
                RuneStat.Accuracy => "ACC",
                _ => statType.ToString()
            };
        }

        private string FormatStatValue(RuneStat stat, int value)
        {
            bool isPercent = stat == RuneStat.HealthPointsPercent ||
                           stat == RuneStat.AttackPercent ||
                           stat == RuneStat.DefensePercent ||
                           stat == RuneStat.CriticalRate ||
                           stat == RuneStat.CriticalDamage ||
                           stat == RuneStat.Resistance ||
                           stat == RuneStat.Accuracy;

            if (isPercent)
            {
                return $"+{value}%";
            }
            else
            {
                return $"+{value}";
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            OnSlotClicked?.Invoke();
        }
    }
}

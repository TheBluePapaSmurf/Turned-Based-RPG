using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Soulcast.Combat.Data;
using Soulcast.Combat;

namespace Soulcast.Inventory.UI
{
    public class RuneSetFilterButton : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Image setIcon;
        [SerializeField] private TextMeshProUGUI setNameText;
        [SerializeField] private TextMeshProUGUI setBonusText;
        [SerializeField] private TextMeshProUGUI runeCountText;
        [SerializeField] private Image background;

        [Header("Set Icon Sprites")]
        [SerializeField] private Sprite accuracyIcon;
        [SerializeField] private Sprite bladeIcon;
        [SerializeField] private Sprite destroyIcon;
        [SerializeField] private Sprite despairIcon;
        [SerializeField] private Sprite determinationIcon;
        [SerializeField] private Sprite endureIcon;
        [SerializeField] private Sprite energyIcon;
        [SerializeField] private Sprite enhanceIcon;
        [SerializeField] private Sprite fatalIcon;
        [SerializeField] private Sprite fightIcon;
        [SerializeField] private Sprite focusIcon;
        [SerializeField] private Sprite guardIcon;
        [SerializeField] private Sprite nemesisIcon;
        [SerializeField] private Sprite rageIcon;
        [SerializeField] private Sprite revengeIcon;
        [SerializeField] private Sprite shieldIcon;
        [SerializeField] private Sprite swiftIcon;
        [SerializeField] private Sprite toleranceIcon;
        [SerializeField] private Sprite vampireIcon;
        [SerializeField] private Sprite violentIcon;
        [SerializeField] private Sprite willIcon;

        private RuneSetType currentSetType;
        private int currentCount;

        public void Setup(RuneSetType setType, int count)
        {
            currentSetType = setType;
            currentCount = count;
            UpdateDisplay();
        }

        public void UpdateCount(int count)
        {
            currentCount = count;
            if (runeCountText != null)
            {
                runeCountText.text = count.ToString();
            }
        }

        public void SetHighlight(bool isHighlighted, Color highlightColor, Color normalColor)
        {
            if (background != null)
            {
                background.color = isHighlighted ? highlightColor : normalColor;
            }
        }

        private void UpdateDisplay()
        {
            if (setIcon != null)
            {
                setIcon.sprite = GetSetIcon(currentSetType);
            }

            if (setNameText != null)
            {
                setNameText.text = GetSetTypeName(currentSetType);
            }

            if (setBonusText != null)
            {
                setBonusText.text = GetSetBonusDescription(currentSetType);
            }

            if (runeCountText != null)
            {
                runeCountText.text = currentCount.ToString();
            }
        }

        private Sprite GetSetIcon(RuneSetType setType)
        {
            return setType switch
            {
                RuneSetType.Guard => guardIcon,
                RuneSetType.Blade => bladeIcon,
                RuneSetType.Rage => rageIcon,
                RuneSetType.Fatal => fatalIcon,
                RuneSetType.Swift => swiftIcon,
                RuneSetType.Focus => focusIcon,
                RuneSetType.Endure => endureIcon,
                RuneSetType.Energy => energyIcon,
                RuneSetType.Vampire => vampireIcon,
                RuneSetType.Violent => violentIcon,
                RuneSetType.Nemesis => nemesisIcon,
                RuneSetType.Will => willIcon,
                RuneSetType.Shield => shieldIcon,
                RuneSetType.Revenge => revengeIcon,
                RuneSetType.Despair => despairIcon,
                RuneSetType.Destroy => destroyIcon,
                RuneSetType.Fight => fightIcon,
                RuneSetType.Determination => determinationIcon,
                RuneSetType.Enhance => enhanceIcon,
                RuneSetType.Accuracy => accuracyIcon,
                RuneSetType.Tolerance => toleranceIcon,
                _ => null
            };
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

        private string GetSetBonusDescription(RuneSetType setType)
        {
            RuneSetBonusData bonusData = RuneSetBonus.GetSetBonus(setType);
            
            return setType switch
            {
                RuneSetType.Energy => $"+{bonusData.effectValue * 100}% HP",
                RuneSetType.Guard => $"+{bonusData.effectValue * 100}% DEF",
                RuneSetType.Swift => $"+{bonusData.effectValue * 100}% SPD",
                RuneSetType.Blade => $"+{bonusData.statBonus.criticalRate}% Crit Rate",
                RuneSetType.Rage => $"+{bonusData.statBonus.criticalDamage}% Crit DMG",
                RuneSetType.Focus => $"+{bonusData.statBonus.accuracy}% Accuracy",
                RuneSetType.Endure => $"+{bonusData.statBonus.resistance}% Resistance",
                RuneSetType.Fatal => $"+{bonusData.effectValue * 100}% ATK",
                RuneSetType.Vampire => $"{bonusData.effectValue * 100}% Lifesteal",
                RuneSetType.Violent => $"{bonusData.effectValue * 100}% Extra Turn",
                RuneSetType.Nemesis => $"+{bonusData.effectValue * 100}% ATB when hit",
                RuneSetType.Will => "Immunity 1 turn",
                RuneSetType.Shield => $"{bonusData.effectValue * 100}% HP Shield",
                RuneSetType.Revenge => $"{bonusData.effectValue * 100}% Counter",
                RuneSetType.Despair => $"{bonusData.effectValue * 100}% Stun",
                RuneSetType.Destroy => $"{bonusData.effectValue * 100}% Max HP DMG",
                RuneSetType.Fight => $"+{bonusData.effectValue * 100}% ATK",
                RuneSetType.Determination => $"+{bonusData.effectValue * 100}% DEF",
                RuneSetType.Enhance => $"+{bonusData.effectValue * 100}% HP",
                RuneSetType.Accuracy => $"+{bonusData.statBonus.accuracy}% Accuracy",
                RuneSetType.Tolerance => $"+{bonusData.statBonus.resistance}% Resistance",
                _ => "Unknown"
            };
        }
    }
}

using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Soulcast.Combat;
using Soulcast.Combat.Monsters;
using Soulcast.Combat.Data;

namespace Soulcast.Inventory.UI
{
    public class MonsterInfoPanel : MonoBehaviour
    {
        [Header("Monster Identity")]
        [SerializeField] private TextMeshProUGUI monsterNameText;
        [SerializeField] private TextMeshProUGUI roleText;
        [SerializeField] private Image elementIcon;

        [Header("Level & Experience")]
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private Slider expSlider;
        [SerializeField] private TextMeshProUGUI expText;

        [Header("Energy")]
        [SerializeField] private TextMeshProUGUI maxEnergyText;

        [Header("Base Stats")]
        [SerializeField] private TextMeshProUGUI hpText;
        [SerializeField] private TextMeshProUGUI attackText;
        [SerializeField] private TextMeshProUGUI defenseText;
        [SerializeField] private TextMeshProUGUI speedText;

        [Header("Advanced Stats")]
        [SerializeField] private TextMeshProUGUI criRateText;
        [SerializeField] private TextMeshProUGUI criDmgText;
        [SerializeField] private TextMeshProUGUI resistanceText;
        [SerializeField] private TextMeshProUGUI accuracyText;

        [Header("Bonus Stats")]
        [SerializeField] private TextMeshProUGUI bonusStatsText;

        public void UpdateMonsterInfo(MonsterInstance monster)
        {
            if (monster == null)
            {
                ClearInfo();
                return;
            }

            UpdateIdentity(monster);
            UpdateLevelAndExp(monster);
            UpdateEnergy(monster);
            UpdateBaseStats(monster);
            UpdateAdvancedStats(monster);
            UpdateBonusStats(monster);
        }

        private void UpdateIdentity(MonsterInstance monster)
        {
            if (monsterNameText != null)
                monsterNameText.text = monster.MonsterName;

            if (roleText != null)
                roleText.text = GetRoleText(monster.Role);

            if (elementIcon != null && monster.MonsterData.Element != null)
                elementIcon.sprite = monster.MonsterData.Element.Icon;
        }

        private void UpdateLevelAndExp(MonsterInstance monster)
        {
            int maxLevel = monster.GetMaxLevel();
            
            if (levelText != null)
                levelText.text = $"{monster.CurrentLevel} / {maxLevel}";

            if (expSlider != null)
            {
                int expToNext = monster.GetExperienceRequired();
                expSlider.maxValue = expToNext;
                expSlider.value = monster.CurrentExperience;
            }

            if (expText != null)
            {
                if (monster.CurrentLevel >= maxLevel)
                {
                    expText.text = "MAX";
                }
                else
                {
                    int currentXp = monster.CurrentExperience;
                    int xpToNextLevel = monster.GetExperienceRequired();
                    expText.text = $"{currentXp}/{xpToNextLevel}";
                }
            }
        }

        private void UpdateEnergy(MonsterInstance monster)
        {
            if (maxEnergyText != null)
                maxEnergyText.text = monster.MonsterData.MaxEnergy.ToString();
        }

        private void UpdateBaseStats(MonsterInstance monster)
        {
            var finalStats = monster.Stats.FinalStats;
            var baseStats = monster.GetBaseStatsWithoutRunes();
            
            if (hpText != null)
            {
                int baseHP = baseStats.healthPoints;
                int bonusHP = finalStats.healthPoints - baseHP;
                hpText.text = FormatBaseStat("HP", baseHP, bonusHP);
            }

            if (attackText != null)
            {
                int baseAtk = baseStats.attack;
                int bonusAtk = finalStats.attack - baseAtk;
                attackText.text = FormatBaseStat("ATK", baseAtk, bonusAtk);
            }

            if (defenseText != null)
            {
                int baseDef = baseStats.defense;
                int bonusDef = finalStats.defense - baseDef;
                defenseText.text = FormatBaseStat("DEF", baseDef, bonusDef);
            }

            if (speedText != null)
            {
                int baseSpd = baseStats.speed;
                int bonusSpd = finalStats.speed - baseSpd;
                speedText.text = FormatBaseStat("SPD", baseSpd, bonusSpd);
            }
        }

        private string FormatBaseStat(string statName, int baseStat, int bonusStat)
        {
            if (bonusStat > 0)
            {
                return $"{statName}: {baseStat} <color=#00FF00>+{bonusStat}</color>";
            }
            else
            {
                return $"{statName}: {baseStat}";
            }
        }

        private void UpdateAdvancedStats(MonsterInstance monster)
        {
            var stats = monster.Stats.FinalStats;

            if (criRateText != null)
            {
                int criRate = stats.criticalRate;
                bool isCapped = criRate >= 100;
                string color = isCapped ? "#FF6B2B" : "white";
                criRateText.text = $"<color={color}>CRI Rate: {criRate}%</color>";
            }

            if (criDmgText != null)
            {
                int criDmg = stats.criticalDamage;
                criDmgText.text = $"CRI Dmg: {criDmg}%";
            }

            if (resistanceText != null)
            {
                int res = stats.resistance;
                resistanceText.text = $"Resistance: {res}%";
            }

            if (accuracyText != null)
            {
                int acc = stats.accuracy;
                accuracyText.text = $"Accuracy: {acc}%";
            }
        }

        private void UpdateBonusStats(MonsterInstance monster)
        {
            if (bonusStatsText == null) return;

            bonusStatsText.text = "Bonus stats from runes";
        }

        private string GetRoleText(MonsterRole role)
        {
            return role switch
            {
                MonsterRole.Attacker => "Attacker",
                MonsterRole.Defender => "Defender",
                MonsterRole.Support => "Support",
                MonsterRole.Healer => "Healer",
                MonsterRole.Debuffer => "Debuffer",
                MonsterRole.Buffer => "Buffer",
                MonsterRole.Hybrid => "Hybrid",
                _ => "Unknown"
            };
        }

        private void ClearInfo()
        {
            if (monsterNameText != null) monsterNameText.text = "";
            if (roleText != null) roleText.text = "";
            if (levelText != null) levelText.text = "";
            if (expText != null) expText.text = "";
            if (maxEnergyText != null) maxEnergyText.text = "";
            if (hpText != null) hpText.text = "";
            if (attackText != null) attackText.text = "";
            if (defenseText != null) defenseText.text = "";
            if (speedText != null) speedText.text = "";
            if (criRateText != null) criRateText.text = "";
            if (criDmgText != null) criDmgText.text = "";
            if (resistanceText != null) resistanceText.text = "";
            if (accuracyText != null) accuracyText.text = "";
            if (bonusStatsText != null) bonusStatsText.text = "";
        }
    }
}

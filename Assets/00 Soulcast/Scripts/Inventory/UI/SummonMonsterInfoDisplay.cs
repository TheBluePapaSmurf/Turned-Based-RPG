using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Soulcast.Combat.Data;
using Soulcast.Combat;
using Soulcast.Combat.Monsters;
using System.Collections.Generic;

namespace Soulcast.Inventory.UI
{
    public class SummonMonsterInfoDisplay : MonoBehaviour
    {
        [Header("Labels")]
        [SerializeField] private TextMeshProUGUI monsterNameText;
        [SerializeField] private TextMeshProUGUI maxLevelText;
        [SerializeField] private TextMeshProUGUI roleText;

        [Header("Element")]
        [SerializeField] private Image elementIcon;

        [Header("Star Container")]
        [SerializeField] private Transform starContainer;
        [SerializeField] private GameObject starPrefab;

        [Header("Base Stats")]
        [SerializeField] private TextMeshProUGUI hpText;
        [SerializeField] private TextMeshProUGUI attackText;
        [SerializeField] private TextMeshProUGUI defenseText;
        [SerializeField] private TextMeshProUGUI speedText;

        [Header("Skills")]
        [SerializeField] private Transform skillPanel;
        [SerializeField] private List<Image> skillIcons = new List<Image>();

        [Header("Colors")]
        [SerializeField] private Color normalRoleColor = new Color(0.8f, 0.8f, 0.8f);
        [SerializeField] private Color attackRoleColor = new Color(1f, 0.3f, 0.3f);
        [SerializeField] private Color defenseRoleColor = new Color(0.3f, 0.5f, 1f);
        [SerializeField] private Color supportRoleColor = new Color(0.3f, 1f, 0.3f);

        public void DisplayMonsterInfo(MonsterData monsterData, MonsterInstance monsterInstance)
        {
            if (monsterData == null)
            {
                Debug.LogError("[SummonMonsterInfoDisplay] MonsterData is null!");
                return;
            }

            DisplayName(monsterData);
            DisplayStars(monsterData.BaseStars);
            DisplayElement(monsterData);
            DisplayMaxLevel(monsterData.BaseStars);
            DisplayRole(monsterData);
            DisplayBaseStats(monsterData);
            DisplaySkills(monsterData);
        }

        private void DisplayName(MonsterData monsterData)
        {
            if (monsterNameText != null)
            {
                monsterNameText.text = monsterData.MonsterName;
            }
        }

        private void DisplayStars(int stars)
        {
            if (starContainer == null)
            {
                Debug.LogError("[SummonMonsterInfoDisplay] Star container is NULL!");
                return;
            }
            
            if (starPrefab == null)
            {
                Debug.LogError("[SummonMonsterInfoDisplay] Star prefab is NULL!");
                return;
            }

            ClearStars();

            for (int i = 0; i < stars; i++)
            {
                GameObject star = Instantiate(starPrefab, starContainer);
                star.SetActive(true);
            }
        }

        private void ClearStars()
        {
            if (starContainer == null) return;

            foreach (Transform child in starContainer)
            {
                Destroy(child.gameObject);
            }
        }

        private void DisplayElement(MonsterData monsterData)
        {
            if (elementIcon != null && monsterData.Element != null)
            {
                elementIcon.sprite = monsterData.Element.Icon;
                elementIcon.color = Color.white;
                elementIcon.gameObject.SetActive(true);
            }
        }

        private void DisplayMaxLevel(int stars)
        {
            if (maxLevelText != null)
            {
                int maxLevel = GameConstants.Leveling.GetMaxLevel(stars);
                maxLevelText.text = $"Max Lv. {maxLevel}";
            }
        }

        private void DisplayRole(MonsterData monsterData)
        {
            if (roleText != null)
            {
                roleText.text = monsterData.Role.ToString();
                roleText.color = GetRoleColor(monsterData.Role);
            }
        }

        private Color GetRoleColor(MonsterRole role)
        {
            switch (role)
            {
                case MonsterRole.Attacker:
                case MonsterRole.Assassin:
                    return attackRoleColor;
                case MonsterRole.Defender:
                case MonsterRole.HP:
                    return defenseRoleColor;
                case MonsterRole.Support:
                case MonsterRole.Healer:
                case MonsterRole.Buffer:
                    return supportRoleColor;
                default:
                    return normalRoleColor;
            }
        }

        private void DisplayBaseStats(MonsterData monsterData)
        {
            if (monsterData == null)
            {
                Debug.LogError("[SummonMonsterInfoDisplay] MonsterData is NULL in DisplayBaseStats!");
                return;
            }

            BaseStats stats = monsterData.BaseStats;

            if (hpText != null)
            {
                hpText.text = $"HP: {stats.healthPoints}";
            }

            if (attackText != null)
            {
                attackText.text = $"ATK: {stats.attack}";
            }

            if (defenseText != null)
            {
                defenseText.text = $"DEF: {stats.defense}";
            }

            if (speedText != null)
            {
                speedText.text = $"SPD: {stats.speed}";
            }
        }

        private void DisplaySkills(MonsterData monsterData)
        {
            List<SkillData> skills = monsterData.GetAllSkills();

            for (int i = 0; i < skillIcons.Count; i++)
            {
                if (i < skills.Count && skills[i] != null)
                {
                    skillIcons[i].sprite = skills[i].Icon;
                    skillIcons[i].gameObject.SetActive(true);

                    Image parentImage = skillIcons[i].transform.parent?.GetComponent<Image>();
                    if (parentImage != null)
                    {
                        parentImage.gameObject.SetActive(true);
                    }
                }
                else
                {
                    skillIcons[i].gameObject.SetActive(false);
                    
                    Image parentImage = skillIcons[i].transform.parent?.GetComponent<Image>();
                    if (parentImage != null)
                    {
                        parentImage.gameObject.SetActive(false);
                    }
                }
            }
        }

        private void OnValidate()
        {
            if (skillPanel != null && skillIcons.Count == 0)
            {
                for (int i = 1; i <= 4; i++)
                {
                    Transform skillSlot = skillPanel.Find($"Skill {i}");
                    if (skillSlot != null)
                    {
                        Image icon = skillSlot.Find("Icon")?.GetComponent<Image>();
                        if (icon != null)
                        {
                            skillIcons.Add(icon);
                        }
                    }
                }
            }
        }
    }
}

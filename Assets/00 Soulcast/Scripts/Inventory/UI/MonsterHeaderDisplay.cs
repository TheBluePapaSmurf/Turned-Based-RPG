using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Soulcast.Combat.Monsters;
using Soulcast.Combat.Data;

namespace Soulcast.Inventory.UI
{
    public class MonsterHeaderDisplay : MonoBehaviour
    {
        [Header("Monster Info")]
        [SerializeField] private Image monsterIcon;
        [SerializeField] private TextMeshProUGUI monsterNameText;
        [SerializeField] private Image elementIcon;

        [Header("Level Info")]
        [SerializeField] private TextMeshProUGUI levelText;

        [Header("Star Display")]
        [SerializeField] private Transform starsContainer;
        [SerializeField] private GameObject starPrefab;

        [Header("XP Bar")]
        [SerializeField] private Slider xpSlider;
        [SerializeField] private TextMeshProUGUI xpText;
        [SerializeField] private Image xpFillImage;

        [Header("Colors")]
        [SerializeField] private Color xpBarColor = new Color(0.2f, 0.8f, 0.3f);

        private MonsterInstance currentMonster;

        private void Awake()
        {
            if (xpFillImage != null)
            {
                xpFillImage.color = xpBarColor;
            }
        }

        public void UpdateDisplay(MonsterInstance monster)
        {
            currentMonster = monster;

            if (monster == null)
            {
                ClearDisplay();
                return;
            }

            UpdateMonsterInfo(monster);
            UpdateLevelInfo(monster);
            UpdateStars(monster.CurrentStars);
            UpdateXPBar(monster);
        }

        private void UpdateMonsterInfo(MonsterInstance monster)
        {
            if (monsterNameText != null)
            {
                monsterNameText.text = monster.MonsterData.MonsterName;
            }

            if (monsterIcon != null && monster.Icon != null)
            {
                monsterIcon.sprite = monster.Icon;
                monsterIcon.enabled = true;
            }

            if (elementIcon != null && monster.MonsterData.Element != null)
            {
                elementIcon.sprite = monster.MonsterData.Element.Icon;
                elementIcon.enabled = true;
            }
        }

        private void UpdateLevelInfo(MonsterInstance monster)
        {
            if (levelText != null)
            {
                int maxLevel = monster.GetMaxLevel();
                levelText.text = $"Lv.{monster.CurrentLevel}/{maxLevel}";
            }
        }

        private void UpdateStars(int starCount)
        {
            if (starsContainer == null || starPrefab == null)
            {
                return;
            }

            foreach (Transform child in starsContainer)
            {
                Destroy(child.gameObject);
            }

            for (int i = 0; i < starCount; i++)
            {
                Instantiate(starPrefab, starsContainer);
            }
        }

        private void UpdateXPBar(MonsterInstance monster)
        {
            if (xpSlider == null)
            {
                return;
            }

            int currentXP = monster.CurrentExperience;
            int requiredXP = monster.GetExperienceRequired();

            if (monster.CanLevelUp() && requiredXP > 0)
            {
                float xpPercentage = (float)currentXP / requiredXP;
                xpSlider.value = xpPercentage;

                if (xpText != null)
                {
                    xpText.text = $"{currentXP}/{requiredXP}";
                }
            }
            else
            {
                xpSlider.value = 1f;
                
                if (xpText != null)
                {
                    xpText.text = "MAX";
                }
            }
        }

        private void ClearDisplay()
        {
            if (monsterNameText != null)
            {
                monsterNameText.text = "No Monster Selected";
            }

            if (monsterIcon != null)
            {
                monsterIcon.enabled = false;
            }

            if (elementIcon != null)
            {
                elementIcon.enabled = false;
            }

            if (levelText != null)
            {
                levelText.text = "Lv.0/0";
            }

            if (starsContainer != null)
            {
                foreach (Transform child in starsContainer)
                {
                    Destroy(child.gameObject);
                }
            }

            if (xpSlider != null)
            {
                xpSlider.value = 0f;
            }

            if (xpText != null)
            {
                xpText.text = "0/0";
            }
        }

        public MonsterInstance GetCurrentMonster()
        {
            return currentMonster;
        }
    }
}

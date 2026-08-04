using Soulcast.Combat.Monsters;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Soulcast.Inventory.UI
{
    public class RuneMonsterSummaryUI : MonoBehaviour
    {
        private const string EmptyMonsterName = "No Monster Selected";
        private const string LevelFormat = "Lv.{0}/{1}";
        private const string MaxLabel = "MAX";

        [Header("Monster")]
        [SerializeField] private Image portraitImage;
        [SerializeField] private Image elementIconImage;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI roleText;
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private Slider experienceSlider;
        [SerializeField] private TextMeshProUGUI experienceText;

        [Header("Stars")]
        [SerializeField] private Transform starsContainer;
        [SerializeField] private GameObject starPrefab;

        private MonsterInstance _currentMonster;

        public void SetMonster(MonsterInstance monster)
        {
            _currentMonster = monster;

            if (_currentMonster == null || _currentMonster.MonsterData == null)
            {
                Clear();
                return;
            }

            UpdateMonsterInfo();
            UpdateStars();
            UpdateExperience();
        }

        private void UpdateMonsterInfo()
        {
            if (portraitImage != null)
            {
                portraitImage.sprite = _currentMonster.Icon;
                portraitImage.enabled = _currentMonster.Icon != null;
                portraitImage.preserveAspect = true;
            }

            if (elementIconImage != null)
            {
                Sprite elementIcon = _currentMonster.MonsterData.Element != null
                    ? _currentMonster.MonsterData.Element.Icon
                    : null;
                elementIconImage.sprite = elementIcon;
                elementIconImage.enabled = elementIcon != null;
                elementIconImage.preserveAspect = true;
            }

            if (nameText != null)
            {
                nameText.text = _currentMonster.MonsterName;
            }

            if (roleText != null)
            {
                roleText.text = _currentMonster.Role.ToString();
            }

            if (levelText != null)
            {
                levelText.text = string.Format(LevelFormat, _currentMonster.CurrentLevel, _currentMonster.GetMaxLevel());
            }
        }

        private void UpdateStars()
        {
            if (starsContainer == null)
            {
                return;
            }

            for (int i = starsContainer.childCount - 1; i >= 0; i--)
            {
                Destroy(starsContainer.GetChild(i).gameObject);
            }

            if (starPrefab == null)
            {
                return;
            }

            int starCount = Mathf.Clamp(_currentMonster.CurrentStars, 0, GameConstants.Stars.MaxStars);
            for (int i = 0; i < starCount; i++)
            {
                GameObject starObject = Instantiate(starPrefab, starsContainer);
                starObject.SetActive(true);
            }
        }

        private void UpdateExperience()
        {
            if (experienceSlider == null)
            {
                return;
            }

            int maxLevel = _currentMonster.GetMaxLevel();
            if (_currentMonster.CurrentLevel >= maxLevel)
            {
                experienceSlider.minValue = 0f;
                experienceSlider.maxValue = 1f;
                experienceSlider.value = 1f;
                SetExperienceText(MaxLabel);
                return;
            }

            int requiredExperience = Mathf.Max(1, _currentMonster.GetExperienceRequired());
            experienceSlider.minValue = 0f;
            experienceSlider.maxValue = requiredExperience;
            experienceSlider.value = Mathf.Clamp(_currentMonster.CurrentExperience, 0, requiredExperience);
            SetExperienceText($"{_currentMonster.CurrentExperience}/{requiredExperience}");
        }

        private void SetExperienceText(string value)
        {
            if (experienceText != null)
            {
                experienceText.text = value;
            }
        }

        private void Clear()
        {
            if (portraitImage != null)
            {
                portraitImage.sprite = null;
                portraitImage.enabled = false;
            }

            if (elementIconImage != null)
            {
                elementIconImage.sprite = null;
                elementIconImage.enabled = false;
            }

            if (nameText != null)
            {
                nameText.text = EmptyMonsterName;
            }

            if (roleText != null)
            {
                roleText.text = string.Empty;
            }

            if (levelText != null)
            {
                levelText.text = string.Empty;
            }

            if (starsContainer != null)
            {
                for (int i = starsContainer.childCount - 1; i >= 0; i--)
                {
                    Destroy(starsContainer.GetChild(i).gameObject);
                }
            }

            if (experienceSlider != null)
            {
                experienceSlider.minValue = 0f;
                experienceSlider.maxValue = 1f;
                experienceSlider.value = 0f;
            }

            SetExperienceText(string.Empty);
        }
    }
}

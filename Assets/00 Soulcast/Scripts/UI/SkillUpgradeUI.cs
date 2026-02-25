using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Soulcast.Combat.Data;
using Soulcast.Combat.Systems;
using Soulcast.Combat.Utilities;
using Soulcast.Inventory;

namespace Soulcast.UI
{
    public class SkillUpgradeUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private SkillData skillToUpgrade;

        [Header("UI Elements")]
        [SerializeField] private TextMeshProUGUI skillNameText;
        [SerializeField] private TextMeshProUGUI skillLevelText;
        [SerializeField] private TextMeshProUGUI skillDescriptionText;
        [SerializeField] private TextMeshProUGUI upgradeCostText;
        [SerializeField] private TextMeshProUGUI fragmentCountText;
        [SerializeField] private TextMeshProUGUI upgradePreviewText;
        [SerializeField] private Button upgradeButton;
        [SerializeField] private Image skillIcon;
        [SerializeField] private Slider levelProgressSlider;

        [Header("Optional")]
        [SerializeField] private GameObject maxLevelIndicator;
        [SerializeField] private GameObject insufficientFragmentsIndicator;

        private void OnEnable()
        {
            if (SkillUpgradeManager.Instance != null)
            {
                SkillUpgradeManager.OnSkillUpgraded += OnSkillUpgraded;
                SkillUpgradeManager.OnSkillUpgradeFailed += OnSkillUpgradeFailed;
            }

            if (InventoryManager.Instance != null)
            {
                InventoryManager.OnSoulFragmentsChanged += OnSoulFragmentsChanged;
            }

            RefreshUI();
        }

        private void OnDisable()
        {
            if (SkillUpgradeManager.Instance != null)
            {
                SkillUpgradeManager.OnSkillUpgraded -= OnSkillUpgraded;
                SkillUpgradeManager.OnSkillUpgradeFailed -= OnSkillUpgradeFailed;
            }

            if (InventoryManager.Instance != null)
            {
                InventoryManager.OnSoulFragmentsChanged -= OnSoulFragmentsChanged;
            }
        }

        public void SetSkill(SkillData skill)
        {
            skillToUpgrade = skill;
            RefreshUI();
        }

        public void OnUpgradeButtonClicked()
        {
            if (skillToUpgrade == null)
            {
                Debug.LogWarning("[SkillUpgradeUI] Geen skill geselecteerd om te upgraden.");
                return;
            }

            SkillUpgradeManager.Instance.UpgradeSkill(skillToUpgrade);
        }

        private void RefreshUI()
        {
            if (skillToUpgrade == null)
            {
                ClearUI();
                return;
            }

            SkillUpgradeInfo info = SkillUpgradeManager.Instance.GetUpgradeInfo(skillToUpgrade);

            if (skillNameText != null)
                skillNameText.text = skillToUpgrade.SkillName;

            if (skillLevelText != null)
                skillLevelText.text = $"Level {info.currentLevel}/{info.maxLevel}";

            if (skillDescriptionText != null)
                skillDescriptionText.text = SkillLevelUtility.GetSkillStatsDescription(skillToUpgrade);

            if (upgradeCostText != null)
            {
                if (info.currentLevel >= info.maxLevel)
                {
                    upgradeCostText.text = "MAX LEVEL";
                }
                else
                {
                    upgradeCostText.text = $"Cost: {info.upgradeCost} fragments";
                }
            }

            if (fragmentCountText != null)
            {
                fragmentCountText.text = $"{info.ownerMonsterName} Fragments: {info.availableFragments}";
            }

            if (upgradePreviewText != null)
                upgradePreviewText.text = SkillLevelUtility.GetUpgradePreviewDescription(skillToUpgrade);

            if (skillIcon != null && skillToUpgrade.Icon != null)
                skillIcon.sprite = skillToUpgrade.Icon;

            if (levelProgressSlider != null)
            {
                levelProgressSlider.maxValue = info.maxLevel;
                levelProgressSlider.value = info.currentLevel;
            }

            if (upgradeButton != null)
            {
                upgradeButton.interactable = info.canUpgrade;
            }

            if (maxLevelIndicator != null)
            {
                maxLevelIndicator.SetActive(info.currentLevel >= info.maxLevel);
            }

            if (insufficientFragmentsIndicator != null)
            {
                bool notEnough = info.availableFragments < info.upgradeCost && info.currentLevel < info.maxLevel;
                insufficientFragmentsIndicator.SetActive(notEnough);
            }
        }

        private void ClearUI()
        {
            if (skillNameText != null)
                skillNameText.text = "Geen skill geselecteerd";

            if (skillLevelText != null)
                skillLevelText.text = "";

            if (skillDescriptionText != null)
                skillDescriptionText.text = "";

            if (upgradeCostText != null)
                upgradeCostText.text = "";

            if (fragmentCountText != null)
                fragmentCountText.text = "";

            if (upgradePreviewText != null)
                upgradePreviewText.text = "";

            if (upgradeButton != null)
                upgradeButton.interactable = false;

            if (maxLevelIndicator != null)
                maxLevelIndicator.SetActive(false);

            if (insufficientFragmentsIndicator != null)
                insufficientFragmentsIndicator.SetActive(false);
        }

        private void OnSkillUpgraded(SkillData skill, int newLevel)
        {
            if (skill == skillToUpgrade)
            {
                Debug.Log($"[SkillUpgradeUI] {skill.SkillName} upgraded naar level {newLevel}!");
                RefreshUI();
            }
        }

        private void OnSkillUpgradeFailed(SkillData skill, string reason)
        {
            if (skill == skillToUpgrade)
            {
                Debug.LogWarning($"[SkillUpgradeUI] Upgrade mislukt: {reason}");
            }
        }

        private void OnSoulFragmentsChanged(string monsterId, int newAmount)
        {
            if (skillToUpgrade != null && skillToUpgrade.OwnerMonsterId == monsterId)
            {
                RefreshUI();
            }
        }
    }
}

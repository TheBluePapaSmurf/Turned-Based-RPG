using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Soulcast.Combat;
using Soulcast.Combat.Data;

namespace Soulcast.Inventory.UI
{
    /// <summary>
    /// Popup panel displaying full monster details: element, name, stars, role,
    /// all base stats, skills, 3D model view, and evolution form toggling.
    /// </summary>
    public class MonsterPreviewUI : MonoBehaviour
    {
        [Header("Panel")]
        [SerializeField] private GameObject mainPanel;

        [Header("Monster Identity")]
        [SerializeField] private Image elementIcon;
        [SerializeField] private TextMeshProUGUI monsterNameText;
        [SerializeField] private Transform starsContainer;
        [SerializeField] private GameObject starPrefab;
        [SerializeField] private TextMeshProUGUI roleText;

        [Header("Stats")]
        [SerializeField] private TextMeshProUGUI hpText;
        [SerializeField] private TextMeshProUGUI attackText;
        [SerializeField] private TextMeshProUGUI defenseText;
        [SerializeField] private TextMeshProUGUI speedText;
        [SerializeField] private TextMeshProUGUI critRateText;
        [SerializeField] private TextMeshProUGUI critDamageText;
        [SerializeField] private TextMeshProUGUI accuracyText;
        [SerializeField] private TextMeshProUGUI resistanceText;

        [Header("Skills")]
        [SerializeField] private Transform skillsContainer;
        [SerializeField] private GameObject skillRowPrefab;

        [Header("Skill Tooltip")]
        [SerializeField] private GameObject skillTooltipPanel;
        [SerializeField] private TextMeshProUGUI tooltipSkillName;
        [SerializeField] private TextMeshProUGUI tooltipSkillDescription;

        [Header("3D Preview")]
        [SerializeField] private Monster3DPreview monsterPreview;

        [Header("Evolution")]
        [SerializeField] private Button evolutionButton;
        [SerializeField] private Image evolutionButtonIcon;
        [SerializeField] private TextMeshProUGUI evolutionButtonLabel;
        [SerializeField] private TextMeshProUGUI formTitleText;

        [Header("Close")]
        [SerializeField] private Button closeButton;

        private MonsterData currentMonsterData;
        private int currentViewStage = 0;
        private readonly List<GameObject> spawnedSkillRows = new List<GameObject>();
        private readonly List<GameObject> spawnedStars = new List<GameObject>();

        private void Awake()
        {
            if (closeButton != null)
                closeButton.onClick.AddListener(Hide);

            if (evolutionButton != null)
                evolutionButton.onClick.AddListener(OnEvolutionButtonClicked);

            if (skillTooltipPanel != null)
                skillTooltipPanel.SetActive(false);

            if (mainPanel != null)
                mainPanel.SetActive(false);
        }

        /// <summary>Opens the preview panel for the given MonsterData at its base form.</summary>
        public void Show(MonsterData monsterData)
        {
            if (monsterData == null) return;

            currentMonsterData = monsterData;
            currentViewStage = 0;

            // Activate the root object first
            gameObject.SetActive(true);

            if (mainPanel != null)
                mainPanel.SetActive(true);

            Populate(monsterData, 0);
        }

        /// <summary>Closes the preview panel and clears the 3D model.</summary>
        public void Hide()
        {
            if (skillTooltipPanel != null)
                skillTooltipPanel.SetActive(false);

            if (mainPanel != null)
                mainPanel.SetActive(false);

            if (monsterPreview != null)
                monsterPreview.ClearPreview();

            currentMonsterData = null;
        }

        public void ShowSkillTooltip(SkillData skill)
        {
            if (skill == null || skillTooltipPanel == null) return;

            if (tooltipSkillName != null)
                tooltipSkillName.text = skill.SkillName;
            
            if (tooltipSkillDescription != null)
                tooltipSkillDescription.text = skill.Description;

            skillTooltipPanel.SetActive(true);
        }

        public void HideSkillTooltip()
        {
            if (skillTooltipPanel != null)
                skillTooltipPanel.SetActive(false);
        }

        /// <summary>Cycles the view to the next evolution stage (or back to base).</summary>
        private void OnEvolutionButtonClicked()
        {
            if (currentMonsterData == null) return;

            int maxStage = currentMonsterData.CanEvolve ? currentMonsterData.MaxEvolutionStages : 0;
            currentViewStage = currentViewStage < maxStage ? currentViewStage + 1 : 0;

            Populate(currentMonsterData, currentViewStage);
        }

        /// <summary>Repopulates all UI sections for the given data at the requested evolution stage.</summary>
        private void Populate(MonsterData data, int evolutionStage)
        {
            PopulateIdentity(data, evolutionStage);
            PopulateStats(data, evolutionStage);
            PopulateSkills(data, evolutionStage);
            PopulateEvolutionButton(data, evolutionStage);

            if (monsterPreview != null)
                monsterPreview.ShowMonsterDataAtStage(data, evolutionStage);
        }

        /// <summary>Sets element icon, name, stars and role.</summary>
        private void PopulateIdentity(MonsterData data, int evolutionStage)
        {
            EvolutionFormData form = data.GetEvolutionForm(evolutionStage);

            string displayName = evolutionStage > 0 && form != null && !string.IsNullOrEmpty(form.EvolutionName)
                ? form.EvolutionName
                : data.MonsterName;

            if (monsterNameText != null)
                monsterNameText.text = displayName;

            if (elementIcon != null && data.Element?.Icon != null)
                elementIcon.sprite = data.Element.Icon;

            if (roleText != null)
                roleText.text = data.Role.ToString();

            PopulateStars(data.BaseStars);
        }

        /// <summary>Instantiates star prefabs to show the monster's base star rating.</summary>
        private void PopulateStars(int starCount)
        {
            foreach (var star in spawnedStars)
                if (star != null) Destroy(star);
            spawnedStars.Clear();

            if (starsContainer == null || starPrefab == null) return;

            for (int i = 0; i < starCount; i++)
            {
                GameObject star = Instantiate(starPrefab, starsContainer);
                spawnedStars.Add(star);
            }
        }

        /// <summary>Fills stat labels with base stats plus cumulative evolution boosts for the current stage.</summary>
        private void PopulateStats(MonsterData data, int evolutionStage)
        {
            BaseStats stats = data.BaseStats;

            if (evolutionStage > 0)
            {
                BaseStats evolutionBoosts = data.GetCumulativeEvolutionBoosts(evolutionStage);
                stats = stats + evolutionBoosts;
            }

            if (hpText != null) hpText.text = stats.healthPoints.ToString();
            if (attackText != null) attackText.text = stats.attack.ToString();
            if (defenseText != null) defenseText.text = stats.defense.ToString();
            if (speedText != null) speedText.text = stats.speed.ToString();
            if (critRateText != null) critRateText.text = $"{stats.criticalRate}%";
            if (critDamageText != null) critDamageText.text = $"{stats.criticalDamage}%";
            if (accuracyText != null) accuracyText.text = $"{stats.accuracy}%";
            if (resistanceText != null) resistanceText.text = $"{stats.resistance}%";
        }

        /// <summary>Spawns a skill row for every skill on the monster, marking locked skills.</summary>
        private void PopulateSkills(MonsterData data, int evolutionStage)
        {
            foreach (var row in spawnedSkillRows)
                if (row != null) Destroy(row);
            spawnedSkillRows.Clear();

            if (skillsContainer == null || skillRowPrefab == null) return;

            TrySpawnSkillRow(data, data.PassiveSkill, SkillType.Passive, evolutionStage);
            TrySpawnSkillRow(data, data.BasicSkill, SkillType.Basic, evolutionStage);
            TrySpawnSkillRow(data, data.NormalSkill, SkillType.Normal, evolutionStage);
            TrySpawnSkillRow(data, data.SpecialSkill, SkillType.Special, evolutionStage);
        }

        /// <summary>Spawns one skill row if the skill is not null, marking it locked when below the required stage.</summary>
        private void TrySpawnSkillRow(MonsterData data, SkillData skillData, SkillType skillType, int evolutionStage)
        {
            if (skillData == null) return;

            int requiredStage = data.GetRequiredEvolutionStageForSkill(skillType);
            
            // If the current evolution stage is lower than required, don't show the skill at all
            if (evolutionStage < requiredStage) return;

            GameObject rowObj = Instantiate(skillRowPrefab, skillsContainer);
            spawnedSkillRows.Add(rowObj);

            MonsterPreviewSkillRow row = rowObj.GetComponent<MonsterPreviewSkillRow>();
            if (row != null)
                row.Setup(skillData, this, false, requiredStage);
        }

        /// <summary>Updates the evolution button label and form title based on the current view stage.</summary>
        private void PopulateEvolutionButton(MonsterData data, int evolutionStage)
        {
            bool hasEvolution = data.CanEvolve && data.MaxEvolutionStages > 0;

            if (evolutionButton != null)
                evolutionButton.gameObject.SetActive(hasEvolution);

            if (!hasEvolution) return;

            int nextStage = evolutionStage < data.MaxEvolutionStages ? evolutionStage + 1 : 0;

            if (evolutionButtonIcon != null)
            {
                evolutionButtonIcon.sprite = data.GetPortraitForStage(nextStage);
            }

            if (evolutionButtonLabel != null)
            {
                if (evolutionStage == 0)
                    evolutionButtonLabel.text = "View Evolution";
                else if (evolutionStage >= data.MaxEvolutionStages)
                    evolutionButtonLabel.text = "View Base Form";
                else
                    evolutionButtonLabel.text = $"View Evolution {evolutionStage + 1}";
            }

            if (formTitleText != null)
            {
                EvolutionFormData form = data.GetEvolutionForm(evolutionStage);
                string formName = evolutionStage == 0
                    ? $"{data.MonsterName} (Base)"
                    : (form != null && !string.IsNullOrEmpty(form.EvolutionName) ? form.EvolutionName : $"{data.MonsterName} Evo {evolutionStage}");

                formTitleText.text = formName;
            }
        }

        private void OnDestroy()
        {
            if (closeButton != null)
                closeButton.onClick.RemoveAllListeners();

            if (evolutionButton != null)
                evolutionButton.onClick.RemoveAllListeners();
        }
    }
}

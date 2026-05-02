using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Globalization;
using Soulcast.Combat;
using Soulcast.Combat.Monsters;
using Soulcast.Combat.Data;
using Soulcast.Combat.Systems;

namespace Soulcast.Inventory.UI
{
    public class MonsterEvolvePanel : MonoBehaviour
    {
        [Header("Portraits")]
        [Tooltip("Always visible — shows the base or current form portrait")]
        [SerializeField] private Image currentFormPortrait;

        [Tooltip("Visible only if the monster has at least 1 evolution form")]
        [SerializeField] private Image evolvedFormPortraitV1;

        [Tooltip("Visible only if the monster has 2 evolution forms")]
        [SerializeField] private Image evolvedFormPortraitV2;

        [Header("Labels")]
        [SerializeField] private TextMeshProUGUI currentFormNameLabel;
        [SerializeField] private TextMeshProUGUI evolvedFormNameLabel;
        [SerializeField] private TextMeshProUGUI evolutionStatusLabel;

        [Header("Evolve Button")]
        [SerializeField] private Button evolveButton;
        [SerializeField] private TextMeshProUGUI evolveButtonText;

        [Header("Stat Preview")]
        [SerializeField] private TextMeshProUGUI statBoostPreviewLabel;

        [Header("Evolution Preview")]
        [SerializeField] private GameObject evolutionPreviewRoot;
        [SerializeField] private bool previewStatsAtMaxLevel = true;
        [SerializeField] private int maxLevelIncreasePerEvolution = 10;

        [Header("Evolution Preview - Current Stats")]
        [SerializeField] private TextMeshProUGUI currentMaxLevelText;
        [SerializeField] private TextMeshProUGUI currentHpText;
        [SerializeField] private TextMeshProUGUI currentAttackText;
        [SerializeField] private TextMeshProUGUI currentDefenseText;
        [SerializeField] private TextMeshProUGUI currentSpeedText;
        [SerializeField] private TextMeshProUGUI currentCritRateText;
        [SerializeField] private TextMeshProUGUI currentCritDamageText;

        [Header("Evolution Preview - Evolved Stats")]
        [SerializeField] private TextMeshProUGUI evolvedMaxLevelText;
        [SerializeField] private TextMeshProUGUI evolvedHpText;
        [SerializeField] private TextMeshProUGUI evolvedAttackText;
        [SerializeField] private TextMeshProUGUI evolvedDefenseText;
        [SerializeField] private TextMeshProUGUI evolvedSpeedText;
        [SerializeField] private TextMeshProUGUI evolvedCritRateText;
        [SerializeField] private TextMeshProUGUI evolvedCritDamageText;

        [Header("Arrow")]
        [SerializeField] private GameObject arrowIndicator;

        [Header("Cannot Evolve State")]
        [SerializeField] private GameObject cannotEvolveOverlay;

        private MonsterInstance currentMonster;

        private void Awake()
        {
            if (evolveButton != null)
                evolveButton.onClick.AddListener(OnEvolveButtonClicked);
        }

        /// <summary>Sets the monster to display in the evolve panel and refreshes the UI.</summary>
        public void SetMonster(MonsterInstance monster)
        {
            currentMonster = monster;
            RefreshPanel();
        }

        /// <summary>Refreshes all UI elements based on the current monster's evolution state.</summary>
        private void RefreshPanel()
        {
            if (currentMonster == null)
            {
                SetPanelEmpty();
                return;
            }

            MonsterData monsterData = currentMonster.MonsterData;
            int maxStages = monsterData.MaxEvolutionStages;
            bool canEvolve = currentMonster.CanEvolve();
            int currentStage = currentMonster.CurrentEvolutionStage;
            int nextStage = currentMonster.GetNextEvolutionStage();

            UpdateCurrentFormPortrait(monsterData);
            UpdateEvolutionPortraits(monsterData, maxStages);
            UpdateLabels(monsterData, currentStage, nextStage, canEvolve);
            UpdateStatBoostPreview(monsterData, nextStage, canEvolve);
            UpdateEvolveButton(canEvolve);
            UpdateVisualIndicators(canEvolve);
        }

        /// <summary>Displays the base form portrait. Always stays visible and unchanged.</summary>
        private void UpdateCurrentFormPortrait(MonsterData monsterData)
        {
            if (currentFormPortrait == null)
                return;

            // Stage 0 is the base form
            Sprite portrait = monsterData.GetPortraitForStage(0);
            currentFormPortrait.sprite = portrait;
            currentFormPortrait.gameObject.SetActive(true);
        }

        /// <summary>
        /// Sets portrait visibility based on maxEvolutionStages:
        /// 0 stages  -> V1 and V2 inactive
        /// 1 stage   -> V1 active, V2 inactive
        /// 2 stages  -> V1 and V2 active
        /// </summary>
        private void UpdateEvolutionPortraits(MonsterData monsterData, int maxStages)
        {
            bool showV1 = maxStages >= 1;
            bool showV2 = maxStages >= 2;

            if (evolvedFormPortraitV1 != null)
            {
                evolvedFormPortraitV1.gameObject.SetActive(showV1);

                if (showV1)
                {
                    Sprite portraitV1 = monsterData.GetPortraitForStage(1);
                    evolvedFormPortraitV1.sprite = portraitV1;
                }
            }

            if (evolvedFormPortraitV2 != null)
            {
                evolvedFormPortraitV2.gameObject.SetActive(showV2);

                if (showV2)
                {
                    Sprite portraitV2 = monsterData.GetPortraitForStage(2);
                    evolvedFormPortraitV2.sprite = portraitV2;
                }
            }
        }

        /// <summary>Updates all text labels with current and evolved form names and status.</summary>
        private void UpdateLabels(MonsterData monsterData, int currentStage, int nextStage, bool canEvolve)
        {
            if (currentFormNameLabel != null)
                currentFormNameLabel.text = GetFormDisplayName(monsterData, currentStage);

            if (evolvedFormNameLabel != null)
            {
                if (canEvolve && nextStage > 0)
                    evolvedFormNameLabel.text = GetFormDisplayName(monsterData, nextStage);
                else
                    evolvedFormNameLabel.text = "---";
            }

            if (evolutionStatusLabel != null)
            {
                if (!monsterData.CanEvolve)
                    evolutionStatusLabel.text = "This monster cannot evolve.";
                else if (!canEvolve)
                    evolutionStatusLabel.text = "Max evolution reached!";
                else
                    evolutionStatusLabel.text = $"Evolution Stage {currentStage} -> {nextStage}";
            }
        }

        /// <summary>Shows a preview of the stat boosts the next evolution will provide.</summary>
        private void UpdateStatBoostPreview(MonsterData monsterData, int nextStage, bool canEvolve)
        {
            if (!canEvolve || nextStage <= 0)
            {
                ClearEvolutionPreview();
                return;
            }

            EvolutionFormData nextForm = monsterData.GetEvolutionForm(nextStage);
            if (nextForm == null)
            {
                ClearEvolutionPreview();
                return;
            }

            if (evolutionPreviewRoot != null)
                evolutionPreviewRoot.SetActive(true);

            int currentStage = currentMonster.CurrentEvolutionStage;
            int currentMaxLevel = GetPreviewMaxLevel(currentMonster.CurrentStars, currentStage);
            int evolvedMaxLevel = GetPreviewMaxLevel(currentMonster.CurrentStars, nextStage);
            int currentPreviewLevel = previewStatsAtMaxLevel ? currentMaxLevel : currentMonster.CurrentLevel;
            int evolvedPreviewLevel = previewStatsAtMaxLevel ? evolvedMaxLevel : Mathf.Min(currentMonster.CurrentLevel, evolvedMaxLevel);

            BaseStats currentStats = StatsCalculator.CalculateFinalStats(
                monsterData,
                currentPreviewLevel,
                currentMonster.CurrentStars,
                currentMonster.EquippedRunes,
                evolutionStage: currentStage);

            BaseStats evolvedStats = StatsCalculator.CalculateFinalStats(
                monsterData,
                evolvedPreviewLevel,
                currentMonster.CurrentStars,
                currentMonster.EquippedRunes,
                evolutionStage: nextStage);

            UpdateEvolutionPreviewText(currentMaxLevel, evolvedMaxLevel, currentStats, evolvedStats);
        }

        private int GetPreviewMaxLevel(int stars, int evolutionStage)
        {
            int baseMaxLevel = GameConstants.Leveling.GetMaxLevel(stars);
            int evolutionBonus = Mathf.Max(0, evolutionStage) * Mathf.Max(0, maxLevelIncreasePerEvolution);
            return baseMaxLevel + evolutionBonus;
        }

        private void UpdateEvolutionPreviewText(int currentMaxLevel, int evolvedMaxLevel, BaseStats currentStats, BaseStats evolvedStats)
        {
            SetPreviewText(currentMaxLevelText, currentMaxLevel.ToString(CultureInfo.InvariantCulture));
            SetPreviewText(evolvedMaxLevelText, evolvedMaxLevel.ToString(CultureInfo.InvariantCulture));
            SetPreviewText(currentHpText, FormatNumber(currentStats.healthPoints));
            SetPreviewText(evolvedHpText, FormatNumber(evolvedStats.healthPoints));
            SetPreviewText(currentAttackText, FormatNumber(currentStats.attack));
            SetPreviewText(evolvedAttackText, FormatNumber(evolvedStats.attack));
            SetPreviewText(currentDefenseText, FormatNumber(currentStats.defense));
            SetPreviewText(evolvedDefenseText, FormatNumber(evolvedStats.defense));
            SetPreviewText(currentSpeedText, FormatNumber(currentStats.speed));
            SetPreviewText(evolvedSpeedText, FormatNumber(evolvedStats.speed));
            SetPreviewText(currentCritRateText, FormatPercent(currentStats.criticalRate));
            SetPreviewText(evolvedCritRateText, FormatPercent(evolvedStats.criticalRate));
            SetPreviewText(currentCritDamageText, FormatPercent(currentStats.criticalDamage));
            SetPreviewText(evolvedCritDamageText, FormatPercent(evolvedStats.criticalDamage));

            if (statBoostPreviewLabel != null)
            {
                statBoostPreviewLabel.text =
                    $"Max Level {currentMaxLevel} -> {evolvedMaxLevel}\n" +
                    $"HP {FormatNumber(currentStats.healthPoints)} -> {FormatNumber(evolvedStats.healthPoints)}\n" +
                    $"ATK {FormatNumber(currentStats.attack)} -> {FormatNumber(evolvedStats.attack)}\n" +
                    $"DEF {FormatNumber(currentStats.defense)} -> {FormatNumber(evolvedStats.defense)}\n" +
                    $"SPD {FormatNumber(currentStats.speed)} -> {FormatNumber(evolvedStats.speed)}\n" +
                    $"CRIT Rate {FormatPercent(currentStats.criticalRate)} -> {FormatPercent(evolvedStats.criticalRate)}\n" +
                    $"CRIT DMG {FormatPercent(currentStats.criticalDamage)} -> {FormatPercent(evolvedStats.criticalDamage)}";
            }
        }

        private void SetPreviewText(TextMeshProUGUI text, string value)
        {
            if (text == null)
                return;

            text.text = value;
        }

        private string FormatNumber(int value)
        {
            return value.ToString("N0", CultureInfo.InvariantCulture);
        }

        private string FormatPercent(int value)
        {
            return $"{value.ToString(CultureInfo.InvariantCulture)}%";
        }

        private void ClearEvolutionPreview()
        {
            if (evolutionPreviewRoot != null)
                evolutionPreviewRoot.SetActive(false);

            ClearPreviewText(currentMaxLevelText);
            ClearPreviewText(evolvedMaxLevelText);
            ClearPreviewText(currentHpText);
            ClearPreviewText(evolvedHpText);
            ClearPreviewText(currentAttackText);
            ClearPreviewText(evolvedAttackText);
            ClearPreviewText(currentDefenseText);
            ClearPreviewText(evolvedDefenseText);
            ClearPreviewText(currentSpeedText);
            ClearPreviewText(evolvedSpeedText);
            ClearPreviewText(currentCritRateText);
            ClearPreviewText(evolvedCritRateText);
            ClearPreviewText(currentCritDamageText);
            ClearPreviewText(evolvedCritDamageText);

            if (statBoostPreviewLabel != null)
                statBoostPreviewLabel.text = string.Empty;
        }

        private void ClearPreviewText(TextMeshProUGUI text)
        {
            if (text != null)
                text.text = string.Empty;
        }

        /// <summary>Enables or disables the evolve button based on whether evolution is possible.</summary>
        private void UpdateEvolveButton(bool canEvolve)
        {
            if (evolveButton != null)
                evolveButton.interactable = canEvolve;

            if (evolveButtonText != null)
                evolveButtonText.text = canEvolve ? "Evolve Monster" : "Cannot Evolve";
        }

        /// <summary>Toggles visual indicators like the arrow and cannot-evolve overlay.</summary>
        private void UpdateVisualIndicators(bool canEvolve)
        {
            if (arrowIndicator != null)
                arrowIndicator.SetActive(canEvolve);

            if (cannotEvolveOverlay != null)
                cannotEvolveOverlay.SetActive(!canEvolve && currentMonster != null);
        }

        /// <summary>Returns a display name for the given evolution stage.</summary>
        private string GetFormDisplayName(MonsterData monsterData, int stage)
        {
            if (stage <= 0)
                return monsterData.MonsterName;

            EvolutionFormData form = monsterData.GetEvolutionForm(stage);
            if (form != null && !string.IsNullOrEmpty(form.EvolutionName))
                return form.EvolutionName;

            return $"{monsterData.MonsterName} (Stage {stage})";
        }

        /// <summary>Handles the evolve button click, evolving the monster and refreshing the UI.</summary>
        private void OnEvolveButtonClicked()
        {
            if (currentMonster == null || !currentMonster.CanEvolve())
                return;

            bool evolutionSucceeded = InventoryManager.Instance.EvolveMonster(currentMonster.InstanceId);

            if (evolutionSucceeded)
            {
                Debug.Log($"[MonsterEvolvePanel] {currentMonster.MonsterName} evolved to stage {currentMonster.CurrentEvolutionStage}.");
                RefreshPanel();
            }
        }

        /// <summary>Clears all panel elements when no monster is selected.</summary>
        private void SetPanelEmpty()
        {
            if (currentFormPortrait != null) currentFormPortrait.gameObject.SetActive(false);
            if (evolvedFormPortraitV1 != null) evolvedFormPortraitV1.gameObject.SetActive(false);
            if (evolvedFormPortraitV2 != null) evolvedFormPortraitV2.gameObject.SetActive(false);
            if (currentFormNameLabel != null) currentFormNameLabel.text = string.Empty;
            if (evolvedFormNameLabel != null) evolvedFormNameLabel.text = string.Empty;
            if (evolutionStatusLabel != null) evolutionStatusLabel.text = string.Empty;
            ClearEvolutionPreview();
            if (evolveButton != null) evolveButton.interactable = false;
            if (evolveButtonText != null) evolveButtonText.text = "No Monster Selected";
            if (arrowIndicator != null) arrowIndicator.SetActive(false);
            if (cannotEvolveOverlay != null) cannotEvolveOverlay.SetActive(false);
        }

        private void OnDestroy()
        {
            if (evolveButton != null)
                evolveButton.onClick.RemoveListener(OnEvolveButtonClicked);
        }
    }
}

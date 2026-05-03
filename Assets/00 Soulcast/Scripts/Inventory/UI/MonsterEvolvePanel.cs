using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine.Events;
using Soulcast.Combat;
using Soulcast.Combat.Monsters;
using Soulcast.Combat.Data;
using Soulcast.Combat.Systems;

namespace Soulcast.Inventory.UI
{
    public class MonsterEvolvePanel : MonoBehaviour
    {
        [Header("Evolution Portrait Buttons")]
        [Tooltip("Optional parent used when missing Evo portrait buttons need to be created at runtime.")]
        [SerializeField] private Transform evolutionPortraitContainer;

        [Tooltip("Five optional buttons for Evo 1 through Evo 5. If left empty, the panel uses existing portrait images as templates.")]
        [SerializeField] private Button[] evolutionPortraitButtons = new Button[MonsterEvolutionConfig.MaxEvolutionLevel];

        [Tooltip("Optional portrait images for Evo 1 through Evo 5. If left empty, images are read from the buttons.")]
        [SerializeField] private Image[] evolutionPortraitImages = new Image[MonsterEvolutionConfig.MaxEvolutionLevel];

        [SerializeField] private Color selectedPortraitTint = Color.white;
        [SerializeField] private Color availablePortraitTint = new Color(1f, 1f, 1f, 0.85f);
        [SerializeField] private Color reachedPortraitTint = new Color(0.65f, 0.85f, 1f, 0.7f);

        [Header("Evolution Portrait Stars")]
        [Tooltip("Optional star containers for Evo 1 through Evo 5. Missing containers are created under the portrait buttons.")]
        [SerializeField] private Transform[] evolutionStarContainers = new Transform[MonsterEvolutionConfig.MaxEvolutionLevel];

        [Tooltip("Optional star prefab. The existing StarPrefab works here.")]
        [SerializeField] private GameObject evolutionStarPrefab;

        [SerializeField] private Sprite filledStarSprite;
        [SerializeField] private Sprite emptyStarSprite;

        [Header("Evolve Button")]
        [SerializeField] private Button evolveButton;
        [SerializeField] private TextMeshProUGUI evolveButtonText;

        [Header("Evolution Preview")]
        [SerializeField] private GameObject evolutionPreviewRoot;
        [SerializeField] private Monster3DPreview evolvedModelPreview;
        [SerializeField] private bool showBaseModelWhenNoEvolutionModel = true;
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

        [Header("Requirements")]
        [SerializeField] private Transform requirementsContainer;
        [SerializeField] private MaterialRow materialRowPrefab;
        [SerializeField] private GameObject materialRowTemplate;
        [SerializeField] private Sprite soulCoinsIcon;
        [SerializeField] private Sprite soulFragmentsIcon;
        [SerializeField] private string soulCoinsRequirementName = "Soul Coins";
        [SerializeField] private string soulFragmentsRequirementName = "Soul Fragments";

        private MonsterInstance currentMonster;
        private int selectedPreviewStage = 1;
        private const float RequirementRowSpacing = 8f;
        private const int MaxDisplayedStars = 6;
        private readonly List<GameObject> spawnedRequirementRows = new List<GameObject>();
        private readonly List<Button> runtimePortraitButtons = new List<Button>();
        private readonly List<Image> runtimePortraitImages = new List<Image>();
        private readonly List<Transform> runtimeStarContainers = new List<Transform>();
        private readonly List<List<Image>> runtimeStarImages = new List<List<Image>>();
        private readonly List<(Button button, UnityAction action)> portraitButtonListeners = new List<(Button button, UnityAction action)>();

        private void Awake()
        {
            if (evolveButton != null)
                evolveButton.onClick.AddListener(OnEvolveButtonClicked);

            ResolveRequirementsReferences();
            SetupPortraitButtons();
        }

        /// <summary>Sets the monster to display in the evolve panel and refreshes the UI.</summary>
        public void SetMonster(MonsterInstance monster)
        {
            currentMonster = monster;
            selectedPreviewStage = GetDefaultPreviewStage();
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
            int currentStage = currentMonster.CurrentEvolutionStage;

            EnsureValidSelectedPreviewStage(currentStage, maxStages);

            bool canEvolve = currentMonster.CanEvolve();
            bool hasSelectedEvolutionResources = HasEvolutionResources(selectedPreviewStage);
            bool selectedStageIsNextEvolution = selectedPreviewStage == currentStage + 1;

            UpdateEvolutionPortraits(monsterData, maxStages, currentStage);
            UpdateStatBoostPreview(monsterData, selectedPreviewStage);
            UpdateRequirementsPanel(monsterData, selectedPreviewStage);
            UpdateEvolveButton(canEvolve, hasSelectedEvolutionResources, selectedStageIsNextEvolution, currentStage, selectedPreviewStage);
        }

        /// <summary>Updates the Evo 1-5 portrait buttons used for preview selection.</summary>
        private void UpdateEvolutionPortraits(MonsterData monsterData, int maxStages, int currentStage)
        {
            SetupPortraitButtons();

            for (int i = 0; i < runtimePortraitButtons.Count; i++)
            {
                int stage = i + 1;
                bool isVisible = stage <= maxStages;
                Button button = runtimePortraitButtons[i];
                Image image = i < runtimePortraitImages.Count ? runtimePortraitImages[i] : null;

                if (button != null)
                    button.gameObject.SetActive(isVisible);

                if (i < runtimeStarContainers.Count && runtimeStarContainers[i] != null)
                    runtimeStarContainers[i].gameObject.SetActive(isVisible);

                if (!isVisible || image == null)
                    continue;

                image.sprite = monsterData.GetPortraitForStage(stage);
                image.color = stage == selectedPreviewStage
                    ? selectedPortraitTint
                    : stage <= currentStage ? reachedPortraitTint : availablePortraitTint;

                UpdateEvolutionPortraitStars(i, monsterData.GetCurrentStarCount(stage));
            }
        }

        /// <summary>Shows a preview from the current evolution level to the selected target evolution level.</summary>
        private void UpdateStatBoostPreview(MonsterData monsterData, int targetStage)
        {
            if (targetStage <= 0)
            {
                ClearEvolutionPreview();
                return;
            }

            if (evolutionPreviewRoot != null)
                evolutionPreviewRoot.SetActive(true);

            int currentStage = currentMonster.CurrentEvolutionStage;
            int comparisonTargetStage = Mathf.Max(currentStage, targetStage);
            int currentStarCount = monsterData.GetCurrentStarCount(currentStage);
            int evolvedStarCount = monsterData.GetCurrentStarCount(comparisonTargetStage);
            int currentMaxLevel = GetPreviewMaxLevel(currentStarCount, currentStage);
            int evolvedMaxLevel = GetPreviewMaxLevel(evolvedStarCount, comparisonTargetStage);
            int currentPreviewLevel = previewStatsAtMaxLevel ? currentMaxLevel : currentMonster.CurrentLevel;
            int evolvedPreviewLevel = previewStatsAtMaxLevel ? evolvedMaxLevel : Mathf.Min(currentMonster.CurrentLevel, evolvedMaxLevel);

            BaseStats currentStats = StatsCalculator.CalculateFinalStats(
                monsterData,
                currentPreviewLevel,
                currentStarCount,
                currentMonster.EquippedRunes,
                evolutionStage: currentStage);

            BaseStats evolvedStats = StatsCalculator.CalculateFinalStats(
                monsterData,
                evolvedPreviewLevel,
                evolvedStarCount,
                currentMonster.EquippedRunes,
                evolutionStage: comparisonTargetStage);

            EvolutionCost cost = monsterData.GetEvolutionCostToLevel(currentStage, comparisonTargetStage);
            UpdateEvolutionPreviewText(currentMaxLevel, evolvedMaxLevel, currentStage, comparisonTargetStage, currentStats, evolvedStats, cost);
            UpdatePreviewModel(monsterData, targetStage);
        }

        private int GetPreviewMaxLevel(int stars, int evolutionStage)
        {
            int baseMaxLevel = GameConstants.Leveling.GetMaxLevel(stars);
            int evolutionBonus = Mathf.Max(0, evolutionStage) * Mathf.Max(0, maxLevelIncreasePerEvolution);
            return baseMaxLevel + evolutionBonus;
        }

        private void UpdateEvolutionPreviewText(
            int currentMaxLevel,
            int evolvedMaxLevel,
            int currentStage,
            int evolvedStage,
            BaseStats currentStats,
            BaseStats evolvedStats,
            EvolutionCost cost)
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
        }

        private void ClearPreviewText(TextMeshProUGUI text)
        {
            if (text != null)
                text.text = string.Empty;
        }

        /// <summary>Enables or disables the evolve button. Evolution remains one step even when previewing a later target.</summary>
        private void UpdateEvolveButton(bool canEvolve, bool hasEvolutionResources, bool selectedStageIsNextEvolution, int currentStage, int targetStage)
        {
            bool canClick = canEvolve && hasEvolutionResources && selectedStageIsNextEvolution;

            if (evolveButton != null)
                evolveButton.interactable = canClick;

            if (evolveButtonText == null)
                return;

            if (targetStage <= currentStage)
                evolveButtonText.text = "Already Evolved";
            else if (!selectedStageIsNextEvolution)
                evolveButtonText.text = $"Preview Evo {targetStage}";
            else
                evolveButtonText.text = canClick ? "Evolve Monster" : "Cannot Evolve";
        }

        private bool HasEvolutionResources(int targetStage)
        {
            if (currentMonster == null || InventoryManager.Instance == null || targetStage <= currentMonster.CurrentEvolutionStage)
                return targetStage <= (currentMonster?.CurrentEvolutionStage ?? 0);

            return InventoryManager.Instance.HasEvolutionResources(currentMonster, targetStage);
        }

        private void UpdatePreviewModel(MonsterData monsterData, int targetStage)
        {
            if (evolvedModelPreview == null)
                return;

            EvolutionFormData targetForm = monsterData.GetEvolutionForm(targetStage);
            bool hasEvolutionModel = targetForm != null && targetForm.HasModelOverride;

            if (showBaseModelWhenNoEvolutionModel || hasEvolutionModel)
                evolvedModelPreview.ShowMonsterDataAtStage(monsterData, targetStage);
            else
                evolvedModelPreview.ClearPreview();
        }

        private void UpdateRequirementsPanel(MonsterData monsterData, int targetStage)
        {
            ClearRequirementRows();
            ResolveRequirementsReferences();

            if (requirementsContainer == null || currentMonster == null || targetStage <= currentMonster.CurrentEvolutionStage)
                return;

            EvolutionCost cost = monsterData.GetEvolutionCostToLevel(currentMonster.CurrentEvolutionStage, targetStage);
            int availableCoins = InventoryManager.Instance != null
                ? InventoryManager.Instance.GetCurrency(CurrencyType.SoulCoins)
                : 0;
            int availableFragments = InventoryManager.Instance != null
                ? InventoryManager.Instance.GetSoulFragments(currentMonster.MonsterId)
                : 0;

            if (cost.SoulCoins > 0)
                SpawnRequirementRow(soulCoinsIcon, soulCoinsRequirementName, availableCoins, cost.SoulCoins);

            if (cost.SoulFragments > 0)
            {
                Sprite fragmentIcon = soulFragmentsIcon != null ? soulFragmentsIcon : monsterData.Portrait;
                SpawnRequirementRow(fragmentIcon, soulFragmentsRequirementName, availableFragments, cost.SoulFragments);
            }
        }

        private void SpawnRequirementRow(Sprite icon, string materialName, int currentAmount, int requiredAmount)
        {
            if (requirementsContainer == null)
                return;

            MaterialRow row = null;
            GameObject rowObject = null;

            if (materialRowPrefab != null)
            {
                row = Instantiate(materialRowPrefab, requirementsContainer);
                rowObject = row.gameObject;
            }
            else if (materialRowTemplate != null)
            {
                rowObject = Instantiate(materialRowTemplate, requirementsContainer);
                rowObject.name = materialRowTemplate.name;
                rowObject.SetActive(true);
                row = rowObject.GetComponent<MaterialRow>();
                if (row == null)
                    row = rowObject.AddComponent<MaterialRow>();
            }
            else
            {
                row = CreateFallbackRequirementRow(requirementsContainer);
                rowObject = row.gameObject;
            }

            ApplyRequirementRowLayout(rowObject, spawnedRequirementRows.Count);
            row.Setup(icon, materialName, currentAmount, requiredAmount);
            spawnedRequirementRows.Add(rowObject);
        }

        private void ApplyRequirementRowLayout(GameObject rowObject, int rowIndex)
        {
            if (rowObject == null || requirementsContainer == null)
                return;

            LayoutGroup containerLayout = requirementsContainer.GetComponent<LayoutGroup>();
            if (containerLayout != null && containerLayout.enabled)
                return;

            RectTransform rowRect = rowObject.GetComponent<RectTransform>();
            if (rowRect == null)
                return;

            RectTransform templateRect = materialRowTemplate != null
                ? materialRowTemplate.GetComponent<RectTransform>()
                : null;

            if (templateRect != null)
            {
                float rowHeight = templateRect.rect.height > 0f ? templateRect.rect.height : templateRect.sizeDelta.y;
                rowRect.anchorMin = templateRect.anchorMin;
                rowRect.anchorMax = templateRect.anchorMax;
                rowRect.pivot = templateRect.pivot;
                rowRect.sizeDelta = templateRect.sizeDelta;
                rowRect.anchoredPosition = templateRect.anchoredPosition + new Vector2(0f, -rowIndex * (rowHeight + RequirementRowSpacing));
                return;
            }

            float fallbackHeight = rowRect.rect.height > 0f ? rowRect.rect.height : Mathf.Max(48f, rowRect.sizeDelta.y);
            rowRect.anchorMin = new Vector2(0f, 1f);
            rowRect.anchorMax = new Vector2(1f, 1f);
            rowRect.pivot = new Vector2(0.5f, 1f);
            rowRect.sizeDelta = new Vector2(0f, fallbackHeight);
            rowRect.anchoredPosition = new Vector2(0f, -rowIndex * (fallbackHeight + RequirementRowSpacing));
        }

        private MaterialRow CreateFallbackRequirementRow(Transform parent)
        {
            GameObject rowObject = new GameObject("MaterialRow", typeof(RectTransform));
            rowObject.transform.SetParent(parent, false);

            RectTransform rowRect = rowObject.GetComponent<RectTransform>();
            rowRect.sizeDelta = new Vector2(0f, 48f);

            HorizontalLayoutGroup layout = rowObject.AddComponent<HorizontalLayoutGroup>();
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.spacing = 12f;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            Image icon = CreateRequirementImage(rowObject.transform, "MaterialIcon", new Vector2(42f, 42f));
            TextMeshProUGUI nameText = CreateRequirementText(rowObject.transform, "MaterialName", "Material", 18f, TextAlignmentOptions.Left, new Vector2(180f, 36f));
            TextMeshProUGUI countText = CreateRequirementText(rowObject.transform, "MaterialCount", "0 / 0", 18f, TextAlignmentOptions.Right, new Vector2(140f, 36f));
            TextMeshProUGUI checkText = CreateRequirementText(rowObject.transform, "Checkmark", "\u2713", 24f, TextAlignmentOptions.Center, new Vector2(34f, 34f));
            checkText.color = new Color(0.45f, 0.85f, 0.2f, 1f);

            MaterialRow row = rowObject.AddComponent<MaterialRow>();
            return row;
        }

        private Image CreateRequirementImage(Transform parent, string objectName, Vector2 size)
        {
            GameObject imageObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            imageObject.transform.SetParent(parent, false);

            RectTransform rect = imageObject.GetComponent<RectTransform>();
            rect.sizeDelta = size;

            Image image = imageObject.GetComponent<Image>();
            image.preserveAspect = true;
            image.color = Color.white;
            return image;
        }

        private TextMeshProUGUI CreateRequirementText(Transform parent, string objectName, string text, float fontSize, TextAlignmentOptions alignment, Vector2 size)
        {
            GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            textObject.transform.SetParent(parent, false);

            RectTransform rect = textObject.GetComponent<RectTransform>();
            rect.sizeDelta = size;

            TextMeshProUGUI tmp = textObject.GetComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.alignment = alignment;
            tmp.color = Color.white;
            tmp.raycastTarget = false;
            return tmp;
        }

        private void ResolveRequirementsReferences()
        {
            if (requirementsContainer == null)
            {
                Transform found = FindDeepChild(transform, "RequirementsContainer") ?? FindDeepChild(transform, "RequirementsPanel");
                requirementsContainer = found;
            }

            if (materialRowTemplate == null && requirementsContainer != null)
            {
                Transform foundTemplate = FindDeepChild(requirementsContainer, "MaterialRow");
                if (foundTemplate != null)
                {
                    materialRowTemplate = foundTemplate.gameObject;
                    materialRowTemplate.SetActive(false);
                }
            }
        }

        private void ClearRequirementRows()
        {
            for (int i = spawnedRequirementRows.Count - 1; i >= 0; i--)
            {
                if (spawnedRequirementRows[i] != null)
                    Destroy(spawnedRequirementRows[i]);
            }

            spawnedRequirementRows.Clear();
        }

        private int GetDefaultPreviewStage()
        {
            if (currentMonster == null)
                return 1;

            return Mathf.Clamp(
                currentMonster.CurrentEvolutionStage + 1,
                1,
                currentMonster.MonsterData.MaxEvolutionStages);
        }

        private void EnsureValidSelectedPreviewStage(int currentStage, int maxStages)
        {
            selectedPreviewStage = Mathf.Clamp(selectedPreviewStage, 1, maxStages);

            if (selectedPreviewStage <= currentStage && currentStage < maxStages)
                selectedPreviewStage = currentStage + 1;
        }

        private void SelectPreviewStage(int stage)
        {
            selectedPreviewStage = Mathf.Clamp(stage, 1, MonsterEvolutionConfig.MaxEvolutionLevel);
            RefreshPanel();
        }

        private void SetupPortraitButtons()
        {
            ClearPortraitButtonListeners();
            runtimePortraitButtons.Clear();
            runtimePortraitImages.Clear();
            runtimeStarContainers.Clear();
            runtimeStarImages.Clear();

            for (int i = 0; i < MonsterEvolutionConfig.MaxEvolutionLevel; i++)
            {
                Button button = GetOrCreatePortraitButton(i);
                if (button == null)
                    continue;

                Image image = GetPortraitImage(i, button);
                runtimePortraitButtons.Add(button);
                runtimePortraitImages.Add(image);

                Transform starContainer = GetOrCreateStarContainer(i, button, image);
                runtimeStarContainers.Add(starContainer);
                runtimeStarImages.Add(GetOrCreateStarImages(starContainer));

                int stage = i + 1;
                UnityAction action = () => SelectPreviewStage(stage);
                button.onClick.AddListener(action);
                portraitButtonListeners.Add((button, action));
            }
        }

        private Button GetOrCreatePortraitButton(int index)
        {
            if (evolutionPortraitButtons != null &&
                index < evolutionPortraitButtons.Length &&
                evolutionPortraitButtons[index] != null)
            {
                return evolutionPortraitButtons[index];
            }
            return null;
        }

        private void CachePortraitReference(int index, Button button, Image image)
        {
            if (evolutionPortraitButtons != null && index < evolutionPortraitButtons.Length)
                evolutionPortraitButtons[index] = button;

            if (evolutionPortraitImages != null && index < evolutionPortraitImages.Length)
                evolutionPortraitImages[index] = image;
        }

        private Image GetPortraitImage(int index, Button button)
        {
            if (evolutionPortraitImages != null &&
                index < evolutionPortraitImages.Length &&
                evolutionPortraitImages[index] != null)
            {
                return evolutionPortraitImages[index];
            }

            return button != null ? button.GetComponent<Image>() : null;
        }

        private Transform GetOrCreateStarContainer(int index, Button button, Image portraitImage)
        {
            if (evolutionStarContainers != null &&
                index < evolutionStarContainers.Length &&
                evolutionStarContainers[index] != null)
            {
                return evolutionStarContainers[index];
            }

            Transform parent = button != null
                ? button.transform
                : portraitImage != null ? portraitImage.transform : null;

            if (parent == null)
                return null;

            Transform existing = FindExistingStarContainer(parent, index);
            if (existing != null)
            {
                existing.name = $"Evo{index + 1}StarContainer";
                CacheStarContainerReference(index, existing);
                return existing;
            }

            GameObject containerObject = new GameObject($"Evo{index + 1}StarContainer", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            containerObject.transform.SetParent(parent, false);

            RectTransform containerRect = containerObject.GetComponent<RectTransform>();
            containerRect.anchorMin = new Vector2(0.5f, 0f);
            containerRect.anchorMax = new Vector2(0.5f, 0f);
            containerRect.pivot = new Vector2(0.5f, 1f);

            HorizontalLayoutGroup layout = containerObject.GetComponent<HorizontalLayoutGroup>();
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            CacheStarContainerReference(index, containerObject.transform);
            return containerObject.transform;
        }

        private Transform FindExistingStarContainer(Transform parent, int index)
        {
            Transform exact =
                parent.Find("StarContainer") ??
                parent.Find("StarsContainer") ??
                parent.Find($"Evo{index + 1}StarContainer");

            if (exact != null)
                return exact;

            foreach (Transform child in parent)
            {
                if (child.name.Contains("StarContainer") || child.name.Contains("StarsContainer"))
                    return child;
            }

            return null;
        }

        private void CacheStarContainerReference(int index, Transform starContainer)
        {
            if (evolutionStarContainers != null && index < evolutionStarContainers.Length)
                evolutionStarContainers[index] = starContainer;
        }

        private List<Image> GetOrCreateStarImages(Transform starContainer)
        {
            List<Image> stars = new List<Image>();
            if (starContainer == null)
                return stars;

            for (int i = 0; i < starContainer.childCount; i++)
            {
                Image starImage = starContainer.GetChild(i).GetComponent<Image>();
                if (starImage != null)
                    stars.Add(starImage);
            }

            while (stars.Count < MaxDisplayedStars)
            {
                stars.Add(CreateStarImage(starContainer, stars.Count));
            }

            for (int i = 0; i < stars.Count; i++)
            {
                if (stars[i] == null)
                    continue;

                stars[i].gameObject.SetActive(i < MaxDisplayedStars);
                PrepareStarImage(stars[i], i);
            }

            return stars;
        }

        private Image CreateStarImage(Transform parent, int index)
        {
            GameObject starObject;
            if (evolutionStarPrefab != null)
            {
                starObject = Instantiate(evolutionStarPrefab, parent);
            }
            else
            {
                starObject = new GameObject($"Star_{index + 1}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                starObject.transform.SetParent(parent, false);
            }

            starObject.name = $"Star_{index + 1}";
            Image starImage = starObject.GetComponent<Image>();
            if (starImage == null)
                starImage = starObject.GetComponentInChildren<Image>(true);
            if (starImage == null)
                starImage = starObject.AddComponent<Image>();

            return starImage;
        }

        private void PrepareStarImage(Image starImage, int index)
        {
            starImage.name = $"Star_{index + 1}";
            starImage.raycastTarget = false;
            starImage.preserveAspect = true;
        }

        private void UpdateEvolutionPortraitStars(int portraitIndex, int filledStars)
        {
            if (portraitIndex < 0 || portraitIndex >= runtimeStarImages.Count)
                return;

            filledStars = Mathf.Clamp(filledStars, 0, MaxDisplayedStars);
            List<Image> stars = runtimeStarImages[portraitIndex];

            for (int i = 0; i < stars.Count && i < MaxDisplayedStars; i++)
            {
                Image starImage = stars[i];
                if (starImage == null)
                    continue;

                bool isFilled = i < filledStars;
                starImage.sprite = GetStarSprite(starImage, isFilled);
                starImage.gameObject.SetActive(true);
            }
        }

        private Sprite GetStarSprite(Image starImage, bool isFilled)
        {
            if (isFilled)
                return filledStarSprite != null ? filledStarSprite : starImage.sprite;

            if (emptyStarSprite != null)
                return emptyStarSprite;

            return filledStarSprite != null ? filledStarSprite : starImage.sprite;
        }

        private void ClearPortraitButtonListeners()
        {
            foreach (var listener in portraitButtonListeners)
            {
                if (listener.button != null)
                    listener.button.onClick.RemoveListener(listener.action);
            }

            portraitButtonListeners.Clear();
        }

        private Transform FindDeepChild(Transform parent, string childName)
        {
            if (parent == null)
                return null;

            foreach (Transform child in parent)
            {
                if (child.name == childName)
                    return child;

                Transform found = FindDeepChild(child, childName);
                if (found != null)
                    return found;
            }

            return null;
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

            if (selectedPreviewStage != currentMonster.CurrentEvolutionStage + 1)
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
            foreach (Button button in runtimePortraitButtons)
            {
                if (button != null)
                    button.gameObject.SetActive(false);
            }
            foreach (Transform starContainer in runtimeStarContainers)
            {
                if (starContainer != null)
                    starContainer.gameObject.SetActive(false);
            }
            ClearEvolutionPreview();
            ClearRequirementRows();
            if (evolvedModelPreview != null) evolvedModelPreview.ClearPreview();
            if (evolveButton != null) evolveButton.interactable = false;
            if (evolveButtonText != null) evolveButtonText.text = "No Monster Selected";
        }

        private void OnDestroy()
        {
            if (evolveButton != null)
                evolveButton.onClick.RemoveListener(OnEvolveButtonClicked);

            ClearPortraitButtonListeners();
        }
    }
}

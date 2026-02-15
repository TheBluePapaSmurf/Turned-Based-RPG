using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Soulcast.Combat.Monsters;
using DG.Tweening;
using System.Collections.Generic;

namespace Soulcast.Inventory.UI
{
    public class SummonUI : MonoBehaviour
    {
        [System.Serializable]
        public class SummonTypeData
        {
            [Tooltip("Display name for this summon type")]
            public string typeName;
            
            [Tooltip("Soul stone data (includes banner, description, icon)")]
            public SoulStoneData soulStone;
            
            [Tooltip("Button to select this summon type")]
            public Button typeButton;
            
            [Tooltip("Override banner (optional - uses SoulStone.BannerImage if null)")]
            public Sprite bannerImageOverride;
            
            [Tooltip("Override description (optional - uses SoulStone.Description if empty)")]
            [TextArea(2, 4)]
            public string descriptionOverride;

            [Header("Animation Sequence")]
            [Tooltip("Summon sequence data for this type (VFX, camera, animations)")]
            public SummonSequenceData sequenceData;

            public Sprite GetBannerImage()
            {
                if (bannerImageOverride != null)
                    return bannerImageOverride;
                return soulStone != null ? soulStone.BannerImage : null;
            }

            public string GetDescription()
            {
                if (!string.IsNullOrEmpty(descriptionOverride))
                    return descriptionOverride;
                return soulStone != null ? soulStone.Description : "";
            }

            public (int min, int max) GetStarRange()
            {
                return soulStone != null ? soulStone.GetStarRange() : (1, 1);
            }
        }

        [Header("Summon Type Selection")]
        [SerializeField] private SummonTypeData[] summonTypes;
        [SerializeField] private Color selectedButtonColor = new Color(1f, 0.8f, 0.3f);
        [SerializeField] private Color normalButtonColor = Color.white;

        [Header("Center Display")]
        [SerializeField] private Image centerBannerImage;
        [SerializeField] private TextMeshProUGUI summonTypeText;
        [SerializeField] private TextMeshProUGUI summonDescriptionText;
        [SerializeField] private TextMeshProUGUI requiredSoulStonesText;
        [SerializeField] private Image soulStoneIcon;
        [SerializeField] private CanvasGroup centerDisplayGroup;

        [Header("Summon Buttons")]
        [SerializeField] private Button summonOnceButton;
        [SerializeField] private TextMeshProUGUI summonOnceCostText;
        [SerializeField] private Button summonTenButton;
        [SerializeField] private TextMeshProUGUI summonTenCostText;

        [Header("Currency Display")]
        [SerializeField] private TextMeshProUGUI soulCoinsText;
        [SerializeField] private TextMeshProUGUI crystalsText;

        [Header("Result Display")]
        [SerializeField] private GameObject summonResultPanel;
        [SerializeField] private Image resultMonsterIcon;
        [SerializeField] private TextMeshProUGUI resultMonsterName;
        [SerializeField] private TextMeshProUGUI resultMonsterStars;
        [SerializeField] private Button closeResultButton;
        [SerializeField] private CanvasGroup resultPanelGroup;

        [Header("Multi-Summon Result")]
        [SerializeField] private MultiSummonResultUI multiSummonResultUI;

        [Header("Animation Settings")]
        [SerializeField] private float bannerSwitchDuration = 0.5f;
        [SerializeField] private float summonAnimationDuration = 1.5f;
        [SerializeField] private float resultFadeInDuration = 0.5f;

        private int currentSelectedType = 0;
        private const int SOUL_STONE_COST_PER_SUMMON = 1;

        private void OnEnable()
        {
            InitializeButtons();
            SubscribeToEvents();
            SelectSummonType(0);
            UpdateCurrencyDisplay();
        }

        private void OnDisable()
        {
            UnsubscribeFromEvents();
            CleanupButtons();
        }

        private void InitializeButtons()
        {
            for (int i = 0; i < summonTypes.Length; i++)
            {
                int index = i;
                if (summonTypes[i].typeButton != null)
                {
                    summonTypes[i].typeButton.onClick.AddListener(() => SelectSummonType(index));
                }
            }

            if (summonOnceButton != null)
                summonOnceButton.onClick.AddListener(() => PerformSummon(1));

            if (summonTenButton != null)
                summonTenButton.onClick.AddListener(() => PerformSummon(10));

            if (closeResultButton != null)
                closeResultButton.onClick.AddListener(HideResultPanel);
        }

        private void CleanupButtons()
        {
            foreach (var type in summonTypes)
            {
                if (type.typeButton != null)
                    type.typeButton.onClick.RemoveAllListeners();
            }

            if (summonOnceButton != null)
                summonOnceButton.onClick.RemoveAllListeners();

            if (summonTenButton != null)
                summonTenButton.onClick.RemoveAllListeners();

            if (closeResultButton != null)
                closeResultButton.onClick.RemoveAllListeners();
        }

        private void SubscribeToEvents()
        {
            SummonSystem.OnMonsterSummoned += HandleMonsterSummoned;
            SummonSystem.OnSummonFailed += HandleSummonFailed;
            InventoryManager.OnSoulStoneChanged += HandleSoulStoneChanged;
        }

        private void UnsubscribeFromEvents()
        {
            SummonSystem.OnMonsterSummoned -= HandleMonsterSummoned;
            SummonSystem.OnSummonFailed -= HandleSummonFailed;
            InventoryManager.OnSoulStoneChanged -= HandleSoulStoneChanged;
        }

        public void SelectSummonType(int typeIndex)
        {
            if (typeIndex < 0 || typeIndex >= summonTypes.Length)
                return;

            currentSelectedType = typeIndex;
            AnimateBannerSwitch(typeIndex);
            UpdateButtonVisuals(typeIndex);
            UpdateSummonInfo(typeIndex);
            UpdateSummonButtonStates();
        }

        private void AnimateBannerSwitch(int typeIndex)
        {
            if (centerDisplayGroup == null) return;

            var currentType = summonTypes[typeIndex];

            centerDisplayGroup.DOKill();
            
            Sequence switchSequence = DOTween.Sequence();
            switchSequence.Append(centerDisplayGroup.DOFade(0f, bannerSwitchDuration * 0.5f))
                .AppendCallback(() =>
                {
                    if (centerBannerImage != null)
                    {
                        Sprite bannerSprite = currentType.GetBannerImage();
                        if (bannerSprite != null)
                            centerBannerImage.sprite = bannerSprite;
                    }

                    UpdateTextContent(currentType);
                })
                .Append(centerDisplayGroup.DOFade(1f, bannerSwitchDuration * 0.5f))
                .SetEase(Ease.InOutQuad)
                .SetUpdate(true);
        }

        private void UpdateTextContent(SummonTypeData typeData)
        {
            if (summonTypeText != null)
                summonTypeText.text = $"{typeData.typeName} Summon";

            if (summonDescriptionText != null)
                summonDescriptionText.text = typeData.GetDescription();

            if (requiredSoulStonesText != null)
            {
                int available = InventoryManager.Instance != null && typeData.soulStone != null 
                    ? InventoryManager.Instance.GetSoulStone(typeData.soulStone) 
                    : 0;

                var starRange = typeData.GetStarRange();
                requiredSoulStonesText.text = $"Gather {typeData.typeName} Scrolls to summon\n{starRange.min}-{starRange.max}★ Monsters!\n\nAvailable: {available}";
            }

            if (soulStoneIcon != null && typeData.soulStone != null && typeData.soulStone.Icon != null)
                soulStoneIcon.sprite = typeData.soulStone.Icon;
        }

        private void UpdateButtonVisuals(int selectedIndex)
        {
            for (int i = 0; i < summonTypes.Length; i++)
            {
                if (summonTypes[i].typeButton != null)
                {
                    var buttonImage = summonTypes[i].typeButton.GetComponent<Image>();
                    if (buttonImage != null)
                    {
                        buttonImage.DOKill();
                        buttonImage.DOColor(i == selectedIndex ? selectedButtonColor : normalButtonColor, 0.2f)
                            .SetUpdate(true);
                    }
                }
            }
        }

        private void UpdateSummonInfo(int typeIndex)
        {
            var currentType = summonTypes[typeIndex];
            
            if (summonOnceCostText != null)
                summonOnceCostText.text = $"{SOUL_STONE_COST_PER_SUMMON}";

            if (summonTenCostText != null)
                summonTenCostText.text = $"{SOUL_STONE_COST_PER_SUMMON * 10}";
        }

        private void UpdateSummonButtonStates()
        {
            if (currentSelectedType < 0 || currentSelectedType >= summonTypes.Length)
                return;

            var currentType = summonTypes[currentSelectedType];
            int available = InventoryManager.Instance != null && currentType.soulStone != null
                ? InventoryManager.Instance.GetSoulStone(currentType.soulStone)
                : 0;

            if (summonOnceButton != null)
                summonOnceButton.interactable = available >= SOUL_STONE_COST_PER_SUMMON;

            if (summonTenButton != null)
                summonTenButton.interactable = available >= SOUL_STONE_COST_PER_SUMMON * 10;
        }

        private void PerformSummon(int amount)
        {
            if (currentSelectedType < 0 || currentSelectedType >= summonTypes.Length)
                return;

            var currentType = summonTypes[currentSelectedType];
            
            if (SummonSystem.Instance == null || currentType.soulStone == null)
                return;

            // For now, only support single summons with animation
            // Multi-summon (10x) can show rapid animations or summary screen
            if (amount == 1)
            {
                PerformSingleSummonWithAnimation(currentType);
            }
            else
            {
                PerformMultiSummon(currentType, amount);
            }
        }

        private void PerformSingleSummonWithAnimation(SummonTypeData summonType)
        {
            Debug.Log($"[SummonUI] === STARTING SINGLE SUMMON ===");
            Debug.Log($"[SummonUI] Type: {summonType.typeName}");
            Debug.Log($"[SummonUI] Soul Stone: {(summonType.soulStone != null ? summonType.soulStone.name : "NULL")}");
            Debug.Log($"[SummonUI] Sequence Data: {(summonType.sequenceData != null ? summonType.sequenceData.name : "NULL")}");

            // Summon monster through system
            MonsterInstance summoned = SummonSystem.Instance.SummonMonster(summonType.soulStone);
            
            if (summoned == null)
            {
                Debug.LogWarning("[SummonUI] Summon failed - no monster returned!");
                return;
            }

            Debug.Log($"[SummonUI] Monster summoned: {summoned.MonsterName} ({summoned.MonsterData.BaseStars}★)");
            Debug.Log($"[SummonUI] Monster has model: {(summoned.MonsterData.ModelPrefab != null ? summoned.MonsterData.ModelPrefab.name : "NULL")}");

            // Find animation controller (even if GameObject is inactive)
            SummonAnimationController animController = FindSummonAnimationController();

            // Check if animation controller is available
            if (animController != null && summonType.sequenceData != null)
            {
                Debug.Log("[SummonUI] Playing full 3D animation sequence...");

                // Activate the SummonAnimationCanvas
                animController.ActivateCanvas();

                // Play full animation sequence
                animController.PlaySummonSequence(
                    summoned.MonsterData,
                    summoned,
                    summonType.sequenceData,
                    (monsterData) =>
                    {
                        Debug.Log("[SummonUI] Animation complete! Showing result panel...");
                        // After animation completes, show result panel
                        ShowResultPanel(summoned);
                        UpdateSummonButtonStates();
                    }
                );
            }
            else
            {
                if (animController == null)
                {
                    Debug.LogWarning("[SummonUI] SummonAnimationController not found in scene! Using fallback animation.");
                }
                else if (summonType.sequenceData == null)
                {
                    Debug.LogWarning("[SummonUI] SequenceData not assigned for this summon type! Using fallback animation.");
                }

                // Fallback to simple animation if controller not available
                PlaySummonAnimation(() =>
                {
                    ShowResultPanel(summoned);
                    UpdateSummonButtonStates();
                });
            }
        }

        private void PerformMultiSummon(SummonTypeData summonType, int amount)
        {
            Debug.Log($"[SummonUI] === STARTING MULTI SUMMON ({amount}x) ===");
            
            // Summon all monsters
            List<MonsterInstance> summonedMonsters = new List<MonsterInstance>();
            for (int i = 0; i < amount; i++)
            {
                MonsterInstance monster = SummonSystem.Instance.SummonMonster(summonType.soulStone);
                if (monster != null)
                {
                    summonedMonsters.Add(monster);
                }
            }

            if (summonedMonsters.Count == 0)
            {
                Debug.LogError("[SummonUI] No monsters summoned!");
                return;
            }

            Debug.Log($"[SummonUI] Successfully summoned {summonedMonsters.Count} monsters");

            // Find animation controller
            SummonAnimationController animController = FindSummonAnimationController();

            if (animController != null && summonType.sequenceData != null)
            {
                // Activate canvas and play multi-summon sequence
                animController.ActivateCanvas();
                
                animController.PlayMultiSummonSequence(
                    summonedMonsters,
                    summonType.sequenceData,
                    (monsters) =>
                    {
                        Debug.Log("[SummonUI] Multi-summon animation complete! Showing results...");
                        ShowMultiSummonResults(monsters);
                        UpdateSummonButtonStates();
                    }
                );
            }
            else
            {
                // Fallback: Show results immediately
                Debug.LogWarning("[SummonUI] No animation controller found, showing results directly");
                ShowMultiSummonResults(summonedMonsters);
                UpdateSummonButtonStates();
            }
        }

        private void ShowMultiSummonResults(List<MonsterInstance> monsters)
        {
            // Find MultiSummonResultUI (even if GameObject is inactive)
            MultiSummonResultUI resultUI = FindMultiSummonResultUI();
            
            if (resultUI != null)
            {
                resultUI.Show(monsters);
            }
            else
            {
                Debug.LogError("[SummonUI] MultiSummonResultUI not found! Make sure 'MultiSummonResultPanel' GameObject exists with MultiSummonResultUI component.");
            }
        }

        private MultiSummonResultUI FindMultiSummonResultUI()
        {
            // First try the cached reference
            if (multiSummonResultUI != null)
            {
                Debug.Log("[SummonUI] Using cached MultiSummonResultUI reference");
                return multiSummonResultUI;
            }

            // Search for inactive GameObjects
            Debug.Log("[SummonUI] Searching for MultiSummonResultUI (including inactive GameObjects)...");
            
            MultiSummonResultUI resultUI = FindObjectOfType<MultiSummonResultUI>(true);
            
            if (resultUI != null)
            {
                Debug.Log($"[SummonUI] Found MultiSummonResultUI on GameObject: {resultUI.gameObject.name}");
                multiSummonResultUI = resultUI; // Cache it
                return resultUI;
            }

            Debug.LogError("[SummonUI] MultiSummonResultUI not found in scene! Make sure 'MultiSummonResultPanel' GameObject exists with MultiSummonResultUI component.");
            return null;
        }

        private void PlaySummonAnimation(System.Action onComplete)
        {
            if (centerBannerImage == null) return;

            var originalScale = centerBannerImage.transform.localScale;
            var originalRotation = centerBannerImage.transform.localRotation;

            Sequence summonSequence = DOTween.Sequence();
            
            summonSequence.Append(centerBannerImage.transform.DOScale(originalScale * 1.2f, summonAnimationDuration * 0.3f))
                .Join(centerBannerImage.transform.DORotate(new Vector3(0, 0, 360), summonAnimationDuration * 0.6f, RotateMode.FastBeyond360))
                .AppendCallback(() => onComplete?.Invoke())
                .Append(centerBannerImage.transform.DOScale(originalScale, summonAnimationDuration * 0.3f))
                .Join(centerBannerImage.transform.DORotate(Vector3.zero, summonAnimationDuration * 0.1f))
                .SetEase(Ease.OutBack)
                .SetUpdate(true);
        }

        private void HandleMonsterSummoned(MonsterInstance monster, SoulStoneData soulStone)
        {
            // Only show result panel if not using animation system
            // (animation system handles result display in its callback)
            if (SummonAnimationController.Instance == null || !SummonAnimationController.Instance.isActiveAndEnabled)
            {
                ShowResultPanel(monster);
            }
            UpdateSummonButtonStates();
        }

        private void HandleSummonFailed(SoulStoneData soulStone, string errorMessage)
        {
            Debug.LogWarning($"[SummonUI] Summon failed: {errorMessage}");
        }

        private void HandleSoulStoneChanged(SoulStoneData soulStone, int newAmount)
        {
            UpdateSummonButtonStates();
            UpdateSummonInfo(currentSelectedType);
        }

        private SummonAnimationController FindSummonAnimationController()
        {
            // First try to get the singleton instance (if GameObject is active)
            if (SummonAnimationController.Instance != null)
            {
                Debug.Log("[SummonUI] Found active SummonAnimationController instance");
                return SummonAnimationController.Instance;
            }

            // If not found, search for inactive GameObjects
            Debug.Log("[SummonUI] Searching for SummonAnimationController (including inactive GameObjects)...");
            
            // FindObjectOfType with includeInactive = true
            SummonAnimationController controller = FindObjectOfType<SummonAnimationController>(true);
            
            if (controller != null)
            {
                Debug.Log($"[SummonUI] Found SummonAnimationController on GameObject: {controller.gameObject.name}");
                return controller;
            }

            Debug.LogError("[SummonUI] SummonAnimationController not found in scene! Make sure 'SummonAnimationCanvas' GameObject exists with SummonAnimationController component.");
            return null;
        }

        private void ShowResultPanel(MonsterInstance monster)
        {
            if (summonResultPanel == null || resultPanelGroup == null)
                return;

            summonResultPanel.SetActive(true);
            resultPanelGroup.alpha = 0f;
            resultPanelGroup.transform.localScale = Vector3.zero;

            if (resultMonsterIcon != null && monster.MonsterData.Portrait != null)
                resultMonsterIcon.sprite = monster.MonsterData.Portrait;

            if (resultMonsterName != null)
                resultMonsterName.text = monster.MonsterName;

            if (resultMonsterStars != null)
            {
                string stars = new string('★', monster.CurrentStars);
                resultMonsterStars.text = stars;
            }

            Sequence resultSequence = DOTween.Sequence();
            resultSequence.Append(resultPanelGroup.DOFade(1f, resultFadeInDuration))
                .Join(resultPanelGroup.transform.DOScale(Vector3.one, resultFadeInDuration))
                .SetEase(Ease.OutBack)
                .SetUpdate(true);
        }

        private void HideResultPanel()
        {
            if (summonResultPanel == null || resultPanelGroup == null)
                return;

            resultPanelGroup.DOFade(0f, 0.2f)
                .OnComplete(() => summonResultPanel.SetActive(false))
                .SetUpdate(true);
        }

        private void UpdateCurrencyDisplay()
        {
            if (soulCoinsText != null)
                soulCoinsText.text = "0";

            if (crystalsText != null)
                crystalsText.text = "0";
        }
    }
}

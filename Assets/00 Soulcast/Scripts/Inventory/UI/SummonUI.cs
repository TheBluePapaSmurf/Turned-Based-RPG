using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Soulcast.Combat.Monsters;
using Soulcast.Combat.Data;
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

            [Tooltip("Text field inside the summon type button that shows the owned stone count")]
            public TextMeshProUGUI stoneCountText;
            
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

        private void OnEnable()
        {
            InitializeButtons();
            SubscribeToEvents();
            SelectSummonType(0);
            UpdateCurrencyDisplay();
            UpdateAllStoneCountTexts();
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
            SummonSystem.OnSummonRewardReceived += HandleSummonRewardReceived;
            SummonSystem.OnSummonFailed += HandleSummonFailed;
            InventoryManager.OnSoulStoneChanged += HandleSoulStoneChanged;
        }

        private void UnsubscribeFromEvents()
        {
            SummonSystem.OnSummonRewardReceived -= HandleSummonRewardReceived;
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

            int singleCost = currentType.soulStone != null ? currentType.soulStone.SummonCost : 0;
            int tenCost    = singleCost * 10;

            if (summonOnceCostText != null)
                summonOnceCostText.text = singleCost.ToString("N0");

            if (summonTenCostText != null)
                summonTenCostText.text = tenCost.ToString("N0");
        }

        private void UpdateSummonButtonStates()
        {
            if (currentSelectedType < 0 || currentSelectedType >= summonTypes.Length)
                return;

            SoulStoneData soulStone = summonTypes[currentSelectedType].soulStone;

            // Beide condities (soul stones én soul coins) moeten volledig voldaan zijn
            bool canSummonOnce = SummonSystem.Instance != null && SummonSystem.Instance.CanSummonMultiple(soulStone, 1);
            bool canSummonTen  = SummonSystem.Instance != null && SummonSystem.Instance.CanSummonMultiple(soulStone, 10);

            if (summonOnceButton != null)
                summonOnceButton.interactable = canSummonOnce;

            if (summonTenButton != null)
                summonTenButton.interactable = canSummonTen;

            UpdateAllStoneCountTexts();
        }

        /// <summary>Updates the stone count label inside every summon type button.</summary>
        private void UpdateAllStoneCountTexts()
        {
            foreach (SummonTypeData summonType in summonTypes)
            {
                if (summonType.stoneCountText == null || summonType.soulStone == null)
                    continue;

                int count = InventoryManager.Instance != null
                    ? InventoryManager.Instance.GetSoulStone(summonType.soulStone)
                    : 0;

                summonType.stoneCountText.text = $"Vessels: {count}";
            }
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

            SummonReward reward = SummonSystem.Instance.SummonMonster(summonType.soulStone);
            
            if (reward == null)
            {
                Debug.LogWarning("[SummonUI] Summon failed - no reward returned!");
                return;
            }

            MonsterData rewardMonsterData = reward.RewardType == SummonRewardType.Monster 
                ? reward.Monster.MonsterData 
                : reward.FragmentMonsterData;

            Debug.Log($"[SummonUI] Reward received: {rewardMonsterData.MonsterName} ({rewardMonsterData.BaseStars}★) - Type: {reward.RewardType}");
            Debug.Log($"[SummonUI] Monster has model: {(rewardMonsterData.ModelPrefab != null ? rewardMonsterData.ModelPrefab.name : "NULL")}");

            SummonAnimationController animController = FindSummonAnimationController();

            if (animController != null && summonType.sequenceData != null)
            {
                Debug.Log("[SummonUI] Playing full 3D animation sequence...");

                animController.ActivateCanvas();

                animController.PlaySummonSequence(
                    rewardMonsterData,
                    reward.RewardType == SummonRewardType.Monster ? reward.Monster : null,
                    summonType.sequenceData,
                    (monsterData) =>
                    {
                        Debug.Log("[SummonUI] Animation complete! Showing result panel...");
                        ShowResultPanel(reward);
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

                PlaySummonAnimation(() =>
                {
                    ShowResultPanel(reward);
                    UpdateSummonButtonStates();
                });
            }
        }

        private void PerformMultiSummon(SummonTypeData summonType, int amount)
        {
            Debug.Log($"[SummonUI] === STARTING MULTI SUMMON ({amount}x) ===");
            
            List<SummonReward> summonRewards = new List<SummonReward>();
            for (int i = 0; i < amount; i++)
            {
                SummonReward reward = SummonSystem.Instance.SummonMonster(summonType.soulStone);
                if (reward != null)
                {
                    summonRewards.Add(reward);
                }
            }

            if (summonRewards.Count == 0)
            {
                Debug.LogError("[SummonUI] No rewards received from summons!");
                return;
            }

            Debug.Log($"[SummonUI] Successfully completed {summonRewards.Count} summons");

            SummonAnimationController animController = FindSummonAnimationController();

            if (animController != null && summonType.sequenceData != null)
            {
                animController.ActivateCanvas();
                
                List<MonsterInstance> monstersForAnimation = new List<MonsterInstance>();
                foreach (var reward in summonRewards)
                {
                    if (reward.RewardType == SummonRewardType.Monster)
                    {
                        monstersForAnimation.Add(reward.Monster);
                    }
                }
                
                if (monstersForAnimation.Count > 0)
                {
                    animController.PlayMultiSummonSequence(
                        monstersForAnimation,
                        summonType.sequenceData,
                        (monsters) =>
                        {
                            Debug.Log("[SummonUI] Multi-summon animation complete! Showing results...");
                            ShowMultiSummonResults(summonRewards);
                            UpdateSummonButtonStates();
                        }
                    );
                }
                else
                {
                    Debug.Log("[SummonUI] No monsters to animate (all fragments), showing results directly");
                    ShowMultiSummonResults(summonRewards);
                    UpdateSummonButtonStates();
                }
            }
            else
            {
                Debug.LogWarning("[SummonUI] No animation controller found, showing results directly");
                ShowMultiSummonResults(summonRewards);
                UpdateSummonButtonStates();
            }
        }

        private void ShowMultiSummonResults(List<SummonReward> rewards)
        {
            MultiSummonResultUI resultUI = FindMultiSummonResultUI();
            
            if (resultUI != null)
            {
                resultUI.Show(rewards);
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
            
            MultiSummonResultUI resultUI = FindFirstObjectByType<MultiSummonResultUI>(FindObjectsInactive.Include);
            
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

        private void HandleSummonRewardReceived(SummonReward reward, SoulStoneData soulStone)
        {
            if (SummonAnimationController.Instance == null || !SummonAnimationController.Instance.isActiveAndEnabled)
            {
                ShowResultPanel(reward);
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
            UpdateAllStoneCountTexts();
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
            SummonAnimationController controller = FindFirstObjectByType<SummonAnimationController>(FindObjectsInactive.Include);
            
            if (controller != null)
            {
                Debug.Log($"[SummonUI] Found SummonAnimationController on GameObject: {controller.gameObject.name}");
                return controller;
            }

            Debug.LogError("[SummonUI] SummonAnimationController not found in scene! Make sure 'SummonAnimationCanvas' GameObject exists with SummonAnimationController component.");
            return null;
        }

        private void ShowResultPanel(SummonReward reward)
        {
            if (summonResultPanel == null || resultPanelGroup == null)
                return;

            summonResultPanel.SetActive(true);
            resultPanelGroup.alpha = 0f;
            resultPanelGroup.transform.localScale = Vector3.zero;

            MonsterData monsterData = reward.RewardType == SummonRewardType.Monster 
                ? reward.Monster.MonsterData 
                : reward.FragmentMonsterData;

            int stars = reward.RewardType == SummonRewardType.Monster 
                ? reward.Monster.CurrentStars 
                : reward.FragmentStars;

            if (resultMonsterIcon != null && monsterData.Portrait != null)
                resultMonsterIcon.sprite = monsterData.Portrait;

            if (resultMonsterName != null)
            {
                if (reward.RewardType == SummonRewardType.Fragments)
                {
                    resultMonsterName.text = $"{monsterData.MonsterName} Fragments x{reward.FragmentAmount}";
                }
                else
                {
                    resultMonsterName.text = reward.Monster.MonsterName;
                }
            }

            if (resultMonsterStars != null)
            {
                string starText = new string('★', stars);
                resultMonsterStars.text = starText;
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

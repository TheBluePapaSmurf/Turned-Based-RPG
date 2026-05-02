using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Soulcast.Arena.UI.Data;

namespace Soulcast.Arena.UI
{
    public class ArenaWeeklyRewardsView : MonoBehaviour
    {
        [Serializable]
        private class RewardCardSlot
        {
            public GameObject Root;
            public Image BackgroundImage;
            public Image IconImage;
            public TextMeshProUGUI RewardNameText;
            public TextMeshProUGUI RewardAmountText;
            public TextMeshProUGUI RewardTypeText;
            public TextMeshProUGUI ClaimStatusText;
        }

        [Header("References")]
        [SerializeField] private Image backgroundPanel;
        [SerializeField] private TextMeshProUGUI currentRankText;
        [SerializeField] private TextMeshProUGUI arenaPointsText;
        [SerializeField] private TextMeshProUGUI claimStatusText;
        [SerializeField] private List<RewardCardSlot> rewardCardSlots = new List<RewardCardSlot>();

        [Header("Mock Data")]
        [SerializeField] private bool useMockData = true;
        [SerializeField] private string mockCurrentRank = "Bronze I";
        [SerializeField] private int mockArenaPoints = 1000;
        [SerializeField] private string mockClaimStatus = "Claim status placeholder";
        [SerializeField] private List<ArenaRewardUiData> mockRewards = new List<ArenaRewardUiData>();

        [Header("Style")]
        [SerializeField] private Color backgroundColor = new Color(0.071f, 0.043f, 0.180f, 1f);
        [SerializeField] private Color cardColor = new Color(0.118f, 0.075f, 0.263f, 1f);
        [SerializeField] private Color accentColor = new Color(1f, 0.843f, 0f, 1f);
        [SerializeField] private Color textColor = new Color(0.878f, 0.878f, 0.984f, 1f);

        private readonly List<ArenaRewardUiData> currentRewards = new List<ArenaRewardUiData>();

        private void Awake()
        {
            EnsureMockRewards();
            ApplyStyle();
        }

        private void OnEnable()
        {
            if (useMockData && currentRewards.Count == 0)
            {
                // TODO: Replace with ArenaService.GetCurrentRankTier(), GetPlayerArenaPoints(), and GetRewardsForCurrentRank().
                SetWeeklyRewards(mockCurrentRank, mockArenaPoints, mockRewards, mockClaimStatus);
            }
            else
            {
                RefreshRewardCards();
            }
        }

        public void SetWeeklyRewards(string currentRank, int arenaPoints, IEnumerable<ArenaRewardUiData> rewards, string claimStatus)
        {
            currentRewards.Clear();

            if (rewards != null)
                currentRewards.AddRange(rewards);

            if (currentRankText != null)
            {
                currentRankText.text = currentRank;
                currentRankText.color = accentColor;
            }

            if (arenaPointsText != null)
            {
                arenaPointsText.text = $"{arenaPoints} Arena Points";
                arenaPointsText.color = textColor;
            }

            if (claimStatusText != null)
            {
                claimStatusText.text = claimStatus;
                claimStatusText.color = textColor;
            }

            RefreshRewardCards();
        }

        private void RefreshRewardCards()
        {
            for (int i = 0; i < rewardCardSlots.Count; i++)
            {
                RewardCardSlot slot = rewardCardSlots[i];
                if (slot == null)
                    continue;

                bool hasReward = i < currentRewards.Count && currentRewards[i] != null;
                if (slot.Root != null)
                    slot.Root.SetActive(hasReward);

                if (!hasReward)
                    continue;

                ArenaRewardUiData reward = currentRewards[i];

                if (slot.BackgroundImage != null)
                    slot.BackgroundImage.color = cardColor;

                if (slot.IconImage != null)
                {
                    slot.IconImage.sprite = reward.Icon;
                    slot.IconImage.enabled = reward.Icon != null;
                    slot.IconImage.color = accentColor;
                }

                if (slot.RewardNameText != null)
                {
                    slot.RewardNameText.text = reward.DisplayName;
                    slot.RewardNameText.color = textColor;
                }

                if (slot.RewardAmountText != null)
                {
                    slot.RewardAmountText.text = $"x{reward.Amount}";
                    slot.RewardAmountText.color = accentColor;
                }

                if (slot.RewardTypeText != null)
                {
                    slot.RewardTypeText.text = reward.RewardType;
                    slot.RewardTypeText.color = textColor;
                }

                if (slot.ClaimStatusText != null)
                {
                    slot.ClaimStatusText.text = string.IsNullOrWhiteSpace(reward.ClaimStatus) ? "Claim status placeholder" : reward.ClaimStatus;
                    slot.ClaimStatusText.color = textColor;
                }
            }
        }

        private void EnsureMockRewards()
        {
            if (mockRewards.Count > 0)
                return;

            mockRewards.Add(new ArenaRewardUiData("weekly_bronze_gold", "Gold", "Currency", 2500, "Not claimable yet"));
            mockRewards.Add(new ArenaRewardUiData("weekly_bronze_energy", "Energy", "Resource", 50, "Not claimable yet"));
            mockRewards.Add(new ArenaRewardUiData("weekly_bronze_scroll", "Mystic Scroll", "Item", 1, "Not claimable yet"));
        }

        private void ApplyStyle()
        {
            if (backgroundPanel != null)
                backgroundPanel.color = backgroundColor;
        }

        private void OnValidate()
        {
            ApplyStyle();
        }
    }
}

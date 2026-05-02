using System;
using UnityEngine;

namespace Soulcast.Arena.UI.Data
{
    [Serializable]
    public class ArenaRewardUiData
    {
        [SerializeField] private string rewardInternalId;
        [SerializeField] private string displayName;
        [SerializeField] private string rewardType;
        [SerializeField] private int amount;
        [SerializeField] private string claimStatus;
        [SerializeField] private Sprite icon;

        public ArenaRewardUiData()
        {
        }

        public ArenaRewardUiData(string rewardInternalId, string displayName, string rewardType, int amount, string claimStatus, Sprite icon = null)
        {
            this.rewardInternalId = rewardInternalId;
            this.displayName = displayName;
            this.rewardType = rewardType;
            this.amount = amount;
            this.claimStatus = claimStatus;
            this.icon = icon;
        }

        public string RewardInternalId
        {
            get => rewardInternalId;
            set => rewardInternalId = value;
        }

        public string DisplayName
        {
            get => displayName;
            set => displayName = value;
        }

        public string RewardType
        {
            get => rewardType;
            set => rewardType = value;
        }

        public int Amount
        {
            get => amount;
            set => amount = value;
        }

        public string ClaimStatus
        {
            get => claimStatus;
            set => claimStatus = value;
        }

        public Sprite Icon
        {
            get => icon;
            set => icon = value;
        }
    }
}

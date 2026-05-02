using System;
using System.Collections.Generic;
using UnityEngine;

namespace Soulcast.Arena.UI.Data
{
    [Serializable]
    public class ArenaRivalTeamUiData
    {
        [SerializeField] private string teamInternalId;
        [SerializeField] private string teamName;
        [SerializeField] private string rankTier;
        [SerializeField] private int teamPower;
        [SerializeField] private bool isBossTeam;
        [SerializeField] private List<ArenaMonsterUiData> monsterPreviews = new List<ArenaMonsterUiData>();

        public ArenaRivalTeamUiData()
        {
        }

        public ArenaRivalTeamUiData(
            string teamInternalId,
            string teamName,
            string rankTier,
            int teamPower,
            bool isBossTeam,
            List<ArenaMonsterUiData> monsterPreviews)
        {
            this.teamInternalId = teamInternalId;
            this.teamName = teamName;
            this.rankTier = rankTier;
            this.teamPower = teamPower;
            this.isBossTeam = isBossTeam;
            this.monsterPreviews = monsterPreviews ?? new List<ArenaMonsterUiData>();
        }

        public string TeamInternalId
        {
            get => teamInternalId;
            set => teamInternalId = value;
        }

        public string TeamName
        {
            get => teamName;
            set => teamName = value;
        }

        public string RankTier
        {
            get => rankTier;
            set => rankTier = value;
        }

        public int TeamPower
        {
            get => teamPower;
            set => teamPower = value;
        }

        public bool IsBossTeam
        {
            get => isBossTeam;
            set => isBossTeam = value;
        }

        public List<ArenaMonsterUiData> MonsterPreviews
        {
            get
            {
                if (monsterPreviews == null)
                    monsterPreviews = new List<ArenaMonsterUiData>();

                return monsterPreviews;
            }
            set => monsterPreviews = value ?? new List<ArenaMonsterUiData>();
        }
    }
}

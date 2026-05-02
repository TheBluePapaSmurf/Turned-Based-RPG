using System;
using System.Collections.Generic;
using UnityEngine;

namespace Soulcast.Arena.UI.Data
{
    [Serializable]
    public class ArenaRivalTeamMockData
    {
        [SerializeField] private string teamInternalId;
        [SerializeField] private string teamName;
        [SerializeField] private string rankTier;
        [SerializeField] private int teamPower;
        [SerializeField] private bool isBossTeam;
        [SerializeField] private List<ArenaRivalMonsterMockData> monsters = new List<ArenaRivalMonsterMockData>();

        public ArenaRivalTeamMockData()
        {
        }

        public ArenaRivalTeamMockData(
            string teamInternalId,
            string teamName,
            string rankTier,
            int teamPower,
            bool isBossTeam,
            List<ArenaRivalMonsterMockData> monsters)
        {
            this.teamInternalId = teamInternalId;
            this.teamName = teamName;
            this.rankTier = rankTier;
            this.teamPower = teamPower;
            this.isBossTeam = isBossTeam;
            this.monsters = monsters ?? new List<ArenaRivalMonsterMockData>();
        }

        public ArenaRivalTeamUiData ToUiData()
        {
            List<ArenaMonsterUiData> monsterPreviews = new List<ArenaMonsterUiData>();

            if (monsters != null)
            {
                for (int i = 0; i < monsters.Count && i < 4; i++)
                {
                    if (monsters[i] == null)
                        continue;

                    monsterPreviews.Add(monsters[i].ToUiData(i));
                }
            }

            return new ArenaRivalTeamUiData(
                teamInternalId,
                teamName,
                rankTier,
                teamPower,
                isBossTeam,
                monsterPreviews);
        }
    }
}

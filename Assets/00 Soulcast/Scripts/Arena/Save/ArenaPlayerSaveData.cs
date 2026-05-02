using System;
using System.Collections.Generic;

namespace Soulcast.Arena.Save
{
    [Serializable]
    public class ArenaPlayerSaveData
    {
        public string PlayerDefenseTeamId;
        public List<string> DefenseMonsterInternalIds = new List<string>();
        public int ArenaPoints;
        public int Wins;
        public int Losses;
        public List<ArenaBattleHistoryEntry> BattleHistory = new List<ArenaBattleHistoryEntry>();
        public List<string> ClaimedRewardInternalIds = new List<string>();
        public string CurrentRankTierInternalId;

        public static ArenaPlayerSaveData CreateDefault()
        {
            return new ArenaPlayerSaveData
            {
                PlayerDefenseTeamId = "PLAYER_DEFENSE_TEAM_LOCAL",
                DefenseMonsterInternalIds = new List<string>(),
                ArenaPoints = 1000,
                Wins = 0,
                Losses = 0,
                BattleHistory = new List<ArenaBattleHistoryEntry>(),
                ClaimedRewardInternalIds = new List<string>(),
                CurrentRankTierInternalId = "ARENA_RANK_BRONZE_II"
            };
        }
    }
}

using System;

namespace Soulcast.Arena.Save
{
    [Serializable]
    public class ArenaBattleHistoryEntry
    {
        public string BattleId;
        public string OpponentTeamInternalId;
        public bool PlayerWon;
        public int ArenaPointChange;
        public string BattleDateTime;
    }
}

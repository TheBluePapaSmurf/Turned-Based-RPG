using SQLite;

namespace Soulcast.Database.Models.Arena
{
    [Table("ArenaNpcTeams")]
    public class ArenaNpcTeamDbModel
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed(Unique = true)]
        public string InternalId { get; set; }

        [Indexed]
        public string DisplayName { get; set; }

        [Indexed]
        public string RankTierInternalId { get; set; }

        [Indexed]
        public int TeamPower { get; set; }

        [Indexed]
        public bool IsBossTeam { get; set; }
    }
}

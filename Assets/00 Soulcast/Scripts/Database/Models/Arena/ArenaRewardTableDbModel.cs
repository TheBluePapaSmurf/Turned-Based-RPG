using SQLite;

namespace Soulcast.Database.Models.Arena
{
    [Table("ArenaRewardTables")]
    public class ArenaRewardTableDbModel
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed(Unique = true)]
        public string InternalId { get; set; }

        [Indexed]
        public string RankTierInternalId { get; set; }

        [Indexed]
        public string RewardType { get; set; }

        [Indexed]
        public string RewardInternalId { get; set; }

        public int Amount { get; set; }

        [Indexed]
        public string ClaimType { get; set; }
    }
}

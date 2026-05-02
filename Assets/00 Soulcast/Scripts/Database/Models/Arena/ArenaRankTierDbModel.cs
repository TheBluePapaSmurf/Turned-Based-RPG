using SQLite;

namespace Soulcast.Database.Models.Arena
{
    [Table("ArenaRankTiers")]
    public class ArenaRankTierDbModel
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed(Unique = true)]
        public string InternalId { get; set; }

        [Indexed]
        public string DisplayName { get; set; }

        [Indexed]
        public int MinArenaPoints { get; set; }

        [Indexed]
        public int MaxArenaPoints { get; set; }

        [Indexed]
        public int SortOrder { get; set; }
    }
}

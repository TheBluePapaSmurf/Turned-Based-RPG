using SQLite;

namespace Soulcast.Database.Models
{
    [Table("Items")]
    public class ItemDbModel
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed(Unique = true)]
        public string InternalId { get; set; }

        [Indexed]
        public string DisplayName { get; set; }

        [Indexed]
        public string ItemType { get; set; }

        [Indexed]
        public string Rarity { get; set; }

        public string Description { get; set; }
    }
}

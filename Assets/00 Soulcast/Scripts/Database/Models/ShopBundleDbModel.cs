using SQLite;

namespace Soulcast.Database.Models
{
    [Table("ShopBundles")]
    public class ShopBundleDbModel
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed(Unique = true)]
        public string InternalId { get; set; }

        [Indexed]
        public string DisplayName { get; set; }

        [Indexed]
        public string CostCurrency { get; set; }

        public int CostAmount { get; set; }

        [Indexed]
        public string RewardType { get; set; }

        public int RewardAmount { get; set; }

        [Indexed]
        public bool IsF2PFriendly { get; set; }
    }
}

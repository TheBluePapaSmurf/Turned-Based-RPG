using SQLite;

namespace Soulcast.Database.Models
{
    [Table("Monsters")]
    public class MonsterDbModel
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed(Unique = true)]
        public string InternalId { get; set; }

        [Indexed]
        public string DisplayName { get; set; }

        [Indexed]
        public string Element { get; set; }

        [Indexed]
        public int RarityStars { get; set; }

        [Indexed]
        public string Role { get; set; }

        public int BaseHp { get; set; }
        public int BaseAttack { get; set; }
        public int BaseDefense { get; set; }
        public int BaseSpeed { get; set; }
        public int BaseAccuracy { get; set; }
        public int BaseResistance { get; set; }
        public int BaseCriticalDamage { get; set; }
        public int BaseCriticalRate { get; set; }
    }
}

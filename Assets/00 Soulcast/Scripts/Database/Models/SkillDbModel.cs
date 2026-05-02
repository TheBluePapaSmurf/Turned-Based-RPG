using SQLite;

namespace Soulcast.Database.Models
{
    [Table("Skills")]
    public class SkillDbModel
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed(Unique = true)]
        public string InternalId { get; set; }

        [Indexed]
        public string MonsterInternalId { get; set; }

        [Indexed]
        public string DisplayName { get; set; }

        [Indexed]
        public string SkillType { get; set; }

        [Indexed]
        public string TargetType { get; set; }

        public int EnergyCost { get; set; }
        public float DamageMultiplier { get; set; }
        public string EffectType { get; set; }
        public int BaseChance { get; set; }
        public int Duration { get; set; }
    }
}

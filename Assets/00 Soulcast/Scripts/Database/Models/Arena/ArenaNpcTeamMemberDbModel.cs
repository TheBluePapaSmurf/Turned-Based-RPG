using SQLite;

namespace Soulcast.Database.Models.Arena
{
    [Table("ArenaNpcTeamMembers")]
    public class ArenaNpcTeamMemberDbModel
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed("IX_ArenaNpcTeamMembers_TeamSlot", 1, Unique = true)]
        public string TeamInternalId { get; set; }

        [Indexed]
        public string MonsterInternalId { get; set; }

        [Indexed("IX_ArenaNpcTeamMembers_TeamSlot", 2, Unique = true)]
        public int SlotIndex { get; set; }

        public int Level { get; set; }
        public int EvolutionStage { get; set; }
        public int Stars { get; set; }

        [Indexed]
        public string RunePresetInternalId { get; set; }

        [Indexed]
        public string AiBehaviorType { get; set; }
    }
}

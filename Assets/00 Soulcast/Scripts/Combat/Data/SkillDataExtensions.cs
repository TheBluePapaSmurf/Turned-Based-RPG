using System.Collections.Generic;
using System.Linq;

namespace Soulcast.Combat.Data
{
    public static class SkillDataExtensions
    {
        public static IEnumerable<SkillData> FilterByCombatStyle(this IEnumerable<SkillData> skills, CombatStyle combatStyle)
        {
            return skills.Where(skill => skill != null && skill.IsCompatibleWithCombatStyle(combatStyle));
        }

        public static bool IsUniversalSkill(this SkillData skill)
        {
            return skill != null && skill.AllowedCombatStyles == CombatStyleFilter.All;
        }

        public static string GetCompatibilityDescription(this SkillData skill)
        {
            if (skill == null) return "Invalid skill";

            if (skill.IsUniversalSkill())
                return "Universal (All Combat Styles)";

            List<string> compatibleStyles = new List<string>();

            if ((skill.AllowedCombatStyles & CombatStyleFilter.Knight) != 0)
                compatibleStyles.Add("Knight");
            if ((skill.AllowedCombatStyles & CombatStyleFilter.Berserker) != 0)
                compatibleStyles.Add("Berserker");
            if ((skill.AllowedCombatStyles & CombatStyleFilter.Assassin) != 0)
                compatibleStyles.Add("Assassin");
            if ((skill.AllowedCombatStyles & CombatStyleFilter.Ranger) != 0)
                compatibleStyles.Add("Ranger");
            if ((skill.AllowedCombatStyles & CombatStyleFilter.Wizard) != 0)
                compatibleStyles.Add("Wizard");
            if ((skill.AllowedCombatStyles & CombatStyleFilter.Lancer) != 0)
                compatibleStyles.Add("Lancer");

            return compatibleStyles.Count > 0 
                ? string.Join(", ", compatibleStyles) 
                : "No Combat Styles";
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

namespace Soulcast.Combat.Data
{
    [CreateAssetMenu(fileName = "SkillDatabase", menuName = "Soul Casters/Database/Skill Database")]
    public class SkillDatabase : ScriptableObject
    {
        [SerializeField] private List<SkillData> skills = new List<SkillData>();
        
        public SkillData GetSkillById(string skillId)
        {
            if (string.IsNullOrEmpty(skillId))
                return null;
                
            return skills.Find(s => s.SkillId == skillId);
        }
        
        public IReadOnlyList<SkillData> GetAllSkills()
        {
            return skills.AsReadOnly();
        }
    }
}

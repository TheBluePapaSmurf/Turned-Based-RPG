using System.Collections.Generic;
using Soulcast.Combat.Data;

namespace Soulcast.Combat.Core
{
    public class SkillExecutionResult
    {
        public SkillData UsedSkill { get; private set; }
        public SkillData Skill => UsedSkill;
        public CombatantController Caster { get; private set; }
        public List<CombatantController> Targets { get; private set; }
        public List<int> DamageDealt { get; private set; }
        public List<int> HealingDealt { get; private set; }
        public bool WasCritical { get; private set; }
        public bool WasSuccess { get; private set; }
        public string FailReason { get; private set; }

        public SkillExecutionResult(
            SkillData skill, 
            CombatantController caster, 
            List<CombatantController> targets)
        {
            UsedSkill = skill;
            Caster = caster;
            Targets = targets ?? new List<CombatantController>();
            DamageDealt = new List<int>();
            HealingDealt = new List<int>();
            WasCritical = false;
            WasSuccess = true;
            FailReason = string.Empty;
        }

        public void AddDamage(int damage)
        {
            DamageDealt.Add(damage);
        }

        public void AddHealing(int healing)
        {
            HealingDealt.Add(healing);
        }

        public void SetCritical(bool critical)
        {
            WasCritical = critical;
        }

        public void SetFailed(string reason)
        {
            WasSuccess = false;
            FailReason = reason;
        }

        public int GetTotalDamage()
        {
            int total = 0;
            foreach (var damage in DamageDealt)
            {
                total += damage;
            }
            return total;
        }

        public int GetTotalHealing()
        {
            int total = 0;
            foreach (var healing in HealingDealt)
            {
                total += healing;
            }
            return total;
        }
    }
}

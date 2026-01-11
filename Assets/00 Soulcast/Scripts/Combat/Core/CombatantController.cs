using System.Collections.Generic;
using Soulcast.Combat.Data;
using Soulcast.Combat.Monsters;
using UnityEngine;

namespace Soulcast.Combat.Core
{
    public class CombatantController
    {
        private MonsterInstance monsterInstance;
        private CombatTeam team;
        private int currentEnergy;
        private bool hasActedThisTurn;
        private GameObject visualRepresentation;

        public MonsterInstance Monster => monsterInstance;
        public CombatTeam Team => team;
        public int CurrentEnergy => currentEnergy;
        public int MaxEnergy => monsterInstance.MonsterData.MaxEnergy;
        public bool HasActedThisTurn => hasActedThisTurn;
        public GameObject VisualRepresentation => visualRepresentation;
        public bool IsAlive => monsterInstance.Stats.CurrentHealth > 0;
        public string Name => monsterInstance.MonsterName;

        public CombatantController(MonsterInstance monster, CombatTeam team, GameObject visual = null)
        {
            this.monsterInstance = monster;
            this.team = team;
            this.visualRepresentation = visual;
            
            InitializeEnergy();
        }

        private void InitializeEnergy()
        {
            currentEnergy = 0;
        }

        public void RegenerateEnergy()
        {
            int maxEnergy = monsterInstance.MonsterData.MaxEnergy;
            int regenAmount = monsterInstance.MonsterData.EnergyRegenPerTurn;
            
            currentEnergy = Mathf.Min(currentEnergy + regenAmount, maxEnergy);
        }

        public bool CanUseSkill(SkillData skill)
        {
            if (!IsAlive) return false;
            if (!monsterInstance.CanAct()) return false;
            if (skill.SkillType == SkillType.Passive) return false;
            
            return currentEnergy >= skill.EnergyCost;
        }

        public bool ConsumeEnergy(int amount)
        {
            if (currentEnergy >= amount)
            {
                currentEnergy -= amount;
                return true;
            }
            return false;
        }

        public void AddEnergy(int amount)
        {
            int maxEnergy = monsterInstance.MonsterData.MaxEnergy;
            currentEnergy = Mathf.Min(currentEnergy + amount, maxEnergy);
        }

        public void ResetEnergy()
        {
            currentEnergy = 0;
        }

        public void StartTurn()
        {
            hasActedThisTurn = false;
            monsterInstance.ProcessStatusEffects();
            
            CombatEvents.RaiseTurnStart(this);
        }

        public void EndTurn()
        {
            hasActedThisTurn = true;
            CombatEvents.RaiseTurnEnd(this);
        }

        public void TakeDamage(int damage)
        {
            monsterInstance.Stats.TakeDamage(damage);
            CombatEvents.RaiseDamageTaken(this, damage);
            
            if (!IsAlive)
            {
                CombatEvents.RaiseMonsterDefeated(this);
            }
        }

        public void Heal(int healing)
        {
            if (monsterInstance.CanReceiveHealing())
            {
                monsterInstance.Stats.Heal(healing);
                CombatEvents.RaiseHealingReceived(this, healing);
            }
        }

        public List<SkillData> GetUsableSkills()
        {
            var usableSkills = new List<SkillData>();
            
            if (!monsterInstance.CanUseSkill()) return usableSkills;
            
            var allSkills = monsterInstance.MonsterData.GetAllSkills();
            foreach (var skill in allSkills)
            {
                if (skill != null && CanUseSkill(skill))
                {
                    usableSkills.Add(skill);
                }
            }
            
            return usableSkills;
        }

        public SkillData GetBasicAttack()
        {
            return monsterInstance.MonsterData.BasicSkill;
        }

        public float GetSpeed()
        {
            return monsterInstance.Stats.FinalStats.speed;
        }

        public void ResetForNewCombat()
        {
            monsterInstance.ResetHealth();
            ResetEnergy();
            hasActedThisTurn = false;
        }
    }
}

using System.Collections.Generic;
using Soulcast.Combat.Data;
using Soulcast.Combat.Monsters;
using Soulcast.Combat.Animation;
using Soulcast.Combat.UI;
using UnityEngine;

namespace Soulcast.Combat.Core
{
    public class CombatantController
    {
        private MonsterInstance monsterInstance;
        private CombatTeam team;
        private bool hasActedThisTurn;
        private GameObject visualRepresentation;
        private CombatAnimationController animationController;
        private FloatingHealthBar healthBar;
        private PlayerCombatInfo combatInfo;
        private int spawnPositionIndex;

        // Tracks remaining cooldown turns per skill ID.
        private readonly Dictionary<string, int> skillCooldowns = new Dictionary<string, int>();

        public MonsterInstance Monster => monsterInstance;
        public CombatTeam Team => team;
        public bool HasActedThisTurn => hasActedThisTurn;
        public GameObject VisualRepresentation => visualRepresentation;
        public CombatAnimationController AnimationController => animationController;
        public bool IsAlive => monsterInstance.Stats.CurrentHealth > 0;
        public string Name => monsterInstance.MonsterName;
        public FloatingHealthBar HealthBar => healthBar;
        public PlayerCombatInfo CombatInfo => combatInfo;
        public int SpawnPositionIndex => spawnPositionIndex;

        public CombatantController(MonsterInstance monster, CombatTeam team, GameObject visual = null, int spawnIndex = 0)
        {
            this.monsterInstance = monster;
            this.team = team;
            this.visualRepresentation = visual;
            this.spawnPositionIndex = spawnIndex;
            
            if (visual != null)
            {
                animationController = visual.GetComponent<CombatAnimationController>();
                if (animationController == null)
                {
                    animationController = visual.AddComponent<CombatAnimationController>();
                }
                animationController.Initialize(this);
            }
            
            if (monsterInstance != null && monsterInstance.StatusEffects != null)
            {
                monsterInstance.StatusEffects.OnEffectsChanged += OnStatusEffectsChanged;
            }
        }

        private void OnStatusEffectsChanged()
        {
            if (animationController != null)
            {
                animationController.UpdateStatusEffectAnimations();
            }
        }

        // ── Cooldown API ─────────────────────────────────────────────────────────

        /// <summary>Returns the remaining cooldown turns for a skill, or 0 if not on cooldown.</summary>
        public int GetCooldown(SkillData skill) =>
            skillCooldowns.TryGetValue(skill.SkillId, out int remaining) ? remaining : 0;

        /// <summary>Returns true when the skill is currently on cooldown.</summary>
        public bool IsOnCooldown(SkillData skill) => GetCooldown(skill) > 0;

        /// <summary>Places the skill on cooldown for the number of turns defined in SkillData.</summary>
        public void TriggerCooldown(SkillData skill, int skillLevel = 1)
        {
            int turns = skill.GetCooldownAtLevel(skillLevel);
            if (turns > 0)
            {
                skillCooldowns[skill.SkillId] = turns;
                Debug.Log($"[CombatantController] {monsterInstance.MonsterName}: '{skill.SkillName}' on cooldown for {turns} turn(s).");
            }
        }

        /// <summary>Decrements all active cooldowns by 1 at the start of each turn.</summary>
        public void TickCooldowns()
        {
            var keys = new List<string>(skillCooldowns.Keys);
            foreach (string skillId in keys)
            {
                skillCooldowns[skillId]--;
                if (skillCooldowns[skillId] <= 0)
                {
                    skillCooldowns.Remove(skillId);
                    Debug.Log($"[CombatantController] {monsterInstance.MonsterName}: skill '{skillId}' is no longer on cooldown.");
                }
            }
        }

        // ── Skill usability ───────────────────────────────────────────────────────

        public bool CanUseSkill(SkillData skill)
        {
            if (!IsAlive) return false;
            if (!monsterInstance.CanAct()) return false;
            if (skill.SkillType == SkillType.Passive) return false;
            if (IsOnCooldown(skill)) return false;
            if (!monsterInstance.MonsterData.IsSkillUnlockedAtStage(skill.SkillType, monsterInstance.CurrentEvolutionStage)) return false;

            return true;
        }

        public void StartTurn()
        {
            hasActedThisTurn = false;
            TickCooldowns();
            monsterInstance.ProcessStatusEffects();
            
            if (animationController != null)
            {
                animationController.UpdateStatusEffectAnimations();
            }
            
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
            
            if (!IsAlive && animationController != null)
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

            int evolutionStage = monsterInstance.CurrentEvolutionStage;
            var unlockedSkills = monsterInstance.MonsterData.GetUnlockedSkillsAtStage(evolutionStage);

            foreach (var skill in unlockedSkills)
            {
                if (skill != null && CanUseSkill(skill))
                    usableSkills.Add(skill);
            }
            
            return usableSkills;
        }

        public SkillData GetBasicAttack()
        {
            var basicSkill = monsterInstance.MonsterData.BasicSkill;
            if (basicSkill == null) return null;

            bool isUnlocked = monsterInstance.MonsterData.IsSkillUnlockedAtStage(
                SkillType.Basic,
                monsterInstance.CurrentEvolutionStage);

            return isUnlocked ? basicSkill : null;
        }

        public float GetSpeed()
        {
            return monsterInstance.Stats.FinalStats.speed;
        }

        public void ResetForNewCombat()
        {
            monsterInstance.ResetHealth();
            skillCooldowns.Clear();
            hasActedThisTurn = false;
            
            if (animationController != null)
            {
                animationController.Revive();
                animationController.SetIdleState();
            }

            ShowHealthBar();
        }

        public void Cleanup()
        {
            if (monsterInstance != null && monsterInstance.StatusEffects != null)
            {
                monsterInstance.StatusEffects.OnEffectsChanged -= OnStatusEffectsChanged;
            }
        }

        public Vector3 GetPosition()
        {
            if (visualRepresentation != null)
            {
                return visualRepresentation.transform.position;
            }
            return Vector3.zero;
        }

        public void SetHealthBar(FloatingHealthBar bar)
        {
            healthBar = bar;
        }

        public void SetCombatInfo(PlayerCombatInfo info)
        {
            combatInfo = info;
        }

        public void HideHealthBar()
        {
            healthBar?.Hide();
            combatInfo?.Hide();
        }

        public void ShowHealthBar()
        {
            healthBar?.Show();
            combatInfo?.Show();
        }
    }
}

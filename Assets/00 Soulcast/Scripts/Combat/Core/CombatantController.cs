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
        private int currentEnergy;
        private bool hasActedThisTurn;
        private GameObject visualRepresentation;
        private CombatAnimationController animationController;
        private FloatingHealthBar healthBar;
        private int spawnPositionIndex;

        public MonsterInstance Monster => monsterInstance;
        public CombatTeam Team => team;
        public int CurrentEnergy => currentEnergy;
        public int MaxEnergy => monsterInstance.MonsterData.MaxEnergy;
        public bool HasActedThisTurn => hasActedThisTurn;
        public GameObject VisualRepresentation => visualRepresentation;
        public CombatAnimationController AnimationController => animationController;
        public bool IsAlive => monsterInstance.Stats.CurrentHealth > 0;
        public string Name => monsterInstance.MonsterName;
        public FloatingHealthBar HealthBar => healthBar;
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
            
            InitializeEnergy();
        }

        private void OnStatusEffectsChanged()
        {
            if (animationController != null)
            {
                animationController.UpdateStatusEffectAnimations();
            }
        }

        private void InitializeEnergy()
        {
            if (monsterInstance == null || monsterInstance.MonsterData == null)
            {
                Debug.LogError("InitializeEnergy: MonsterInstance of MonsterData is null!");
                currentEnergy = 0;
                return;
            }

            int maxEnergy = monsterInstance.MonsterData.MaxEnergy;
            currentEnergy = maxEnergy;
            
            Debug.Log($"InitializeEnergy: {monsterInstance.MonsterName} start met {currentEnergy}/{maxEnergy} energy");
        }

        public void RegenerateEnergy()
        {
            int maxEnergy = monsterInstance.MonsterData.MaxEnergy;
            int regenAmount = monsterInstance.MonsterData.EnergyRegenPerTurn;
            int previousEnergy = currentEnergy;
            
            currentEnergy = Mathf.Min(currentEnergy + regenAmount, maxEnergy);
            
            Debug.Log($"RegenerateEnergy: {monsterInstance.MonsterName} regenereert {regenAmount} energy ({previousEnergy} → {currentEnergy})");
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
                int previousEnergy = currentEnergy;
                currentEnergy -= amount;
                Debug.Log($"ConsumeEnergy: {monsterInstance.MonsterName} gebruikt {amount} energy ({previousEnergy} → {currentEnergy})");
                return true;
            }
            
            Debug.LogWarning($"ConsumeEnergy: {monsterInstance.MonsterName} heeft onvoldoende energy! Nodig: {amount}, Heeft: {currentEnergy}");
            return false;
        }

        public void AddEnergy(int amount)
        {
            int maxEnergy = monsterInstance.MonsterData.MaxEnergy;
            currentEnergy = Mathf.Min(currentEnergy + amount, maxEnergy);
        }

        public void ResetEnergy()
        {
            currentEnergy = monsterInstance.MonsterData.MaxEnergy;
            Debug.Log($"ResetEnergy: {monsterInstance.MonsterName} energy reset naar {currentEnergy}");
        }

        public void StartTurn()
        {
            hasActedThisTurn = false;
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

        public void HideHealthBar()
        {
            if (healthBar != null)
            {
                healthBar.Hide();
            }
        }

        public void ShowHealthBar()
        {
            if (healthBar != null)
            {
                healthBar.Show();
            }
        }
    }
}

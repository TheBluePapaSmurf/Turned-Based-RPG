using UnityEngine;
using Soulcast.Combat.Core;
using Soulcast.Combat.Data;
using Soulcast.Combat.Parry;
using Soulcast.Combat.QTE;
using Soulcast.Combat.Systems;
using System.Collections.Generic;

namespace Soulcast.Combat.Systems
{
    /// <summary>
    /// Manages the player team's Momentum bar and bonuses.
    /// Rewards active play and good timing, punishes failures.
    /// </summary>
    public class MomentumManager : MonoBehaviour
    {
        public static MomentumManager Instance { get; private set; }

        [Header("Settings")]
        [SerializeField] private float maxMomentum = 100f;
        [SerializeField] private float currentMomentum = 0f;

        [Header("Rewards")]
        [SerializeField] private float goodAttackReward = 10f;
        [SerializeField] private float perfectAttackReward = 20f;
        [SerializeField] private float parryReward = 15f;
        [SerializeField] private float enemyKOReward = 25f;

        [Header("Penalties")]
        [SerializeField] private float timingMissPenalty = 5f;
        [SerializeField] private float allyKOPenalty = 20f;

        [Header("Bonus Values")]
        private const float Threshold1 = 33f;
        private const float Threshold2 = 66f;
        private const float Threshold3 = 100f;
        private const float TimingWindowBonus = 0.15f; // 15%
        private const float ElementalDamageBonus = 0.15f; // 15%

        public float CurrentMomentum => currentMomentum;
        public float MomentumPercent => currentMomentum / maxMomentum;

        private bool hasFocusBurstPending = false;
        public bool HasFocusBurst => hasFocusBurstPending;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void OnEnable()
        {
            CombatEvents.OnParryResolved += HandleParryResolved;
            CombatEvents.OnSkillExecuted += HandleSkillExecuted;
            CombatEvents.OnMonsterDefeated += HandleMonsterDefeated;
        }

        private void OnDisable()
        {
            CombatEvents.OnParryResolved -= HandleParryResolved;
            CombatEvents.OnSkillExecuted -= HandleSkillExecuted;
            CombatEvents.OnMonsterDefeated -= HandleMonsterDefeated;
        }

        private void HandleParryResolved(CombatantController target, SkillData skill, ParryResult result)
        {
            // Only reward parries for the player team
            if (target.Team != CombatTeam.Player) return;

            switch (result)
            {
                case ParryResult.Perfect:
                case ParryResult.Good:
                    AddMomentum(parryReward);
                    break;
                case ParryResult.Miss:
                    RemoveMomentum(timingMissPenalty);
                    break;
            }
        }

        private void HandleSkillExecuted(CombatantController caster, SkillExecutionResult result)
        {
            // Only track momentum for player team attacks
            if (caster.Team != CombatTeam.Player) return;

            // Note: Focus Burst consumption is now handled by CombatManager 
            // after the extra turn is actually completed.
        }

        /// <summary>
        /// Explicitly add momentum for attack timing. 
        /// Called by systems that calculate attack quality (like QTE handlers).
        /// </summary>
        public void AddAttackTimingReward(bool perfect)
        {
            AddMomentum(perfect ? perfectAttackReward : goodAttackReward);
        }

        public void ReportAttackMiss()
        {
            RemoveMomentum(timingMissPenalty);
        }

        private void HandleMonsterDefeated(CombatantController defeated)
        {
            if (defeated.Team == CombatTeam.Enemy)
            {
                AddMomentum(enemyKOReward);
            }
            else if (defeated.Team == CombatTeam.Player)
            {
                RemoveMomentum(allyKOPenalty);
            }
        }

        public void AddMomentum(float amount)
        {
            currentMomentum = Mathf.Min(maxMomentum, currentMomentum + amount);
            UpdateBonuses();
            UpdateAllUI();
        }

        public void RemoveMomentum(float amount)
        {
            currentMomentum = Mathf.Max(0f, currentMomentum - amount);
            UpdateBonuses();
            UpdateAllUI();
        }

        private void UpdateBonuses()
        {
            // Focus Burst check (Threshold 3)
            if (currentMomentum >= Threshold3)
            {
                if (!hasFocusBurstPending)
                {
                    hasFocusBurstPending = true;
                    Debug.Log("[MomentumManager] Focus Burst Activated!");
                }
            }

            ApplyVisualStatusEffects();
        }

        private void ApplyVisualStatusEffects()
        {
            var combatManager = FindFirstObjectByType<CombatManager>();
            if (combatManager == null) return;

            foreach (var combatant in combatManager.AllCombatants)
            {
                if (combatant.Team != CombatTeam.Player || !combatant.IsAlive) continue;

                // Threshold 1: Status_1
                UpdateStatusEffect(combatant, StatusEffectType.Status_1, currentMomentum >= Threshold1);
                // Threshold 2: Status_2
                UpdateStatusEffect(combatant, StatusEffectType.Status_2, currentMomentum >= Threshold2);
                // Threshold 3: Status_3
                UpdateStatusEffect(combatant, StatusEffectType.Status_3, currentMomentum >= Threshold3);
            }
        }

        private void UpdateStatusEffect(CombatantController combatant, StatusEffectType effect, bool active)
        {
            bool currentlyHas = combatant.Monster.HasStatusEffect(effect);
            if (active && !currentlyHas)
            {
                combatant.Monster.ApplyStatusEffect(effect, 99, 1f);
            }
            else if (!active && currentlyHas)
            {
                combatant.Monster.RemoveStatusEffect(effect);
            }
        }

        public void ConsumeFocusBurst()
        {
            hasFocusBurstPending = false;
            currentMomentum = 0f;
            UpdateBonuses();
            UpdateAllUI();
            Debug.Log("[MomentumManager] Focus Burst Consumed, Momentum reset to 0.");
        }

        public float GetTimingWindowMultiplier()
        {
            return currentMomentum >= Threshold1 ? (1f + TimingWindowBonus) : 1f;
        }

        public float GetElementalDamageBonusMultiplier()
        {
            return currentMomentum >= Threshold2 ? ElementalDamageBonus : 0f;
        }

        private void UpdateAllUI()
        {
            // Update any UI that needs to show momentum
            // For example, the FloatingHealthBars of the player team
            var combatManager = FindFirstObjectByType<CombatManager>();
            if (combatManager != null)
            {
                foreach (var combatant in combatManager.AllCombatants)
                {
                    if (combatant.Team == CombatTeam.Player && combatant.HealthBar != null)
                    {
                        combatant.HealthBar.SetMomentum(currentMomentum);
                    }
                }
            }
        }
    }
}

using System;
using Soulcast.Combat.Monsters;
using Soulcast.Combat.Data;
using Soulcast.Combat;
using UnityEngine;

namespace Soulcast.Combat.Core
{
    public static class CombatEvents
    {
        public static event Action OnCombatStart;
        public static event Action<CombatTeam> OnCombatEnd;
        public static event Action<CombatantController> OnTurnStart;
        public static event Action<CombatantController> OnActionSelectionReady;
        public static event Action<CombatantController> OnTurnEnd;
        public static event Action<CombatantController, SkillData> OnAttackAnimationStart;
        public static event Action<CombatantController, SkillExecutionResult> OnSkillExecuted;
        public static event Action<CombatantController, int> OnDamageTaken;
        public static event Action<CombatantController, CombatantController, SkillData, int, bool> OnDamageDealt;
        public static event Action<CombatantController, CombatantController, SkillData> OnMeleeImpact;
        public static event Action<CombatantController, CombatantController, SkillData> OnRangedImpact;
        public static event Action<CombatantController, int> OnHealingReceived;
        public static event Action<CombatantController, StatusEffectType, EffectType> OnEffectApplied;
        public static event Action<CombatantController> OnMonsterDefeated;
        public static event Action<CombatantController> OnMonsterRevived;
        public static event Action<CombatTeam> OnVictory;
        public static event Action<CombatTeam> OnDefeat;
        public static event Action<bool, int> OnBossBattleStart;

        public static void RaiseCombatStart() => OnCombatStart?.Invoke();
        public static void RaiseCombatEnd(CombatTeam winner) => OnCombatEnd?.Invoke(winner);
        public static void RaiseTurnStart(CombatantController combatant) => OnTurnStart?.Invoke(combatant);
        public static void RaiseActionSelectionReady(CombatantController combatant) => OnActionSelectionReady?.Invoke(combatant);
        public static void RaiseTurnEnd(CombatantController combatant) => OnTurnEnd?.Invoke(combatant);
        public static void RaiseAttackAnimationStart(CombatantController caster, SkillData skill) => OnAttackAnimationStart?.Invoke(caster, skill);
        public static void RaiseSkillExecuted(CombatantController caster, SkillExecutionResult result) => OnSkillExecuted?.Invoke(caster, result);
        public static void RaiseDamageTaken(CombatantController target, int damage) => OnDamageTaken?.Invoke(target, damage);
        public static void RaiseDamageDealt(CombatantController attacker, CombatantController target, SkillData skill, int damage, bool isCritical = false) => OnDamageDealt?.Invoke(attacker, target, skill, damage, isCritical);
        public static void RaiseMeleeImpact(CombatantController attacker, CombatantController target, SkillData skill) => OnMeleeImpact?.Invoke(attacker, target, skill);
        public static void RaiseRangedImpact(CombatantController attacker, CombatantController target, SkillData skill) => OnRangedImpact?.Invoke(attacker, target, skill);
        public static void RaiseHealingReceived(CombatantController target, int healing) => OnHealingReceived?.Invoke(target, healing);
        public static void RaiseEffectApplied(CombatantController target, StatusEffectType effectType, EffectType category) => OnEffectApplied?.Invoke(target, effectType, category);
        public static void RaiseMonsterDefeated(CombatantController defeated) => OnMonsterDefeated?.Invoke(defeated);
        public static void RaiseMonsterRevived(CombatantController revived) => OnMonsterRevived?.Invoke(revived);
        
        public static void RaiseVictory(CombatTeam winner)
        {
            Debug.Log($"<color=yellow>[CombatEvents] RaiseVictory called with winner: {winner}, Subscribers: {OnVictory?.GetInvocationList()?.Length ?? 0}</color>");
            OnVictory?.Invoke(winner);
        }
        
        public static void RaiseDefeat(CombatTeam loser) => OnDefeat?.Invoke(loser);
        
        /// <summary>Signaleer dat een boss battle is gestart, inclusief de index van de boss in het enemy team</summary>
        public static void RaiseBossBattleStart(bool isBossBattle, int bossIndex = 0) => OnBossBattleStart?.Invoke(isBossBattle, bossIndex);

        public static void ClearAllEvents()
        {
            OnCombatStart = null;
            OnCombatEnd = null;
            OnTurnStart = null;
            OnActionSelectionReady = null;
            OnTurnEnd = null;
            OnAttackAnimationStart = null;
            OnSkillExecuted = null;
            OnDamageTaken = null;
            OnDamageDealt = null;
            OnMeleeImpact = null;
            OnRangedImpact = null;
            OnHealingReceived = null;
            OnEffectApplied = null;
            OnMonsterDefeated = null;
            OnMonsterRevived = null;
            OnVictory = null;
            OnDefeat = null;
            OnBossBattleStart = null;
        }
    }
}
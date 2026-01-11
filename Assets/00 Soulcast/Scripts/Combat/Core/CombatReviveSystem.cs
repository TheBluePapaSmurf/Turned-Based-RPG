using Soulcast.Combat.Monsters;
using UnityEngine;

namespace Soulcast.Combat.Core
{
    public static class CombatReviveSystem
    {
        public static bool ReviveCombatant(CombatantController combatant, int healthPercentage = 30)
        {
            if (combatant == null)
            {
                Debug.LogWarning("ReviveCombatant: Combatant is null!");
                return false;
            }

            if (combatant.IsAlive)
            {
                Debug.LogWarning($"ReviveCombatant: {combatant.Name} is al in leven!");
                return false;
            }

            int reviveHealth = Mathf.CeilToInt(combatant.Monster.Stats.FinalStats.healthPoints * (healthPercentage / 100f));
            
            combatant.Monster.Stats.Heal(reviveHealth);
            
            combatant.Monster.ClearAllDebuffs();

            if (combatant.AnimationController != null)
            {
                combatant.AnimationController.Revive();
            }

            CombatEvents.RaiseMonsterRevived(combatant);

            Debug.Log($"{combatant.Name} is gerevived met {reviveHealth} HP!");
            return true;
        }

        public static void ApplyReviveBuff(CombatantController combatant)
        {
            if (combatant == null || !combatant.IsAlive) return;

            combatant.Monster.ApplyStatusEffect(
                StatusEffectType.Revive,
                duration: 3,
                value: 30f,
                caster: combatant.Monster
            );

            Debug.Log($"{combatant.Name} heeft Revive buff ontvangen!");
        }
    }
}

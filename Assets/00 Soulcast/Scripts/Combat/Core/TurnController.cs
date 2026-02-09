using System.Collections.Generic;
using System.Linq;

namespace Soulcast.Combat.Core
{
    public class TurnController
    {
        private List<CombatantController> turnQueue;
        private int currentTurnIndex;

        public CombatantController CurrentCombatant => 
            turnQueue != null && currentTurnIndex < turnQueue.Count ? turnQueue[currentTurnIndex] : null;
        
        public int CurrentTurnIndex => currentTurnIndex;
        public IReadOnlyList<CombatantController> TurnQueue => turnQueue.AsReadOnly();

        public TurnController()
        {
            turnQueue = new List<CombatantController>();
            currentTurnIndex = 0;
        }

        public void InitializeTurnOrder(List<CombatantController> allCombatants)
        {
            turnQueue = allCombatants
                .Where(c => c.IsAlive)
                .OrderByDescending(c => c.GetSpeed())
                .ThenBy(c => UnityEngine.Random.value)
                .ToList();

            currentTurnIndex = 0;
            
            UnityEngine.Debug.Log("=== Turn Order Geïnitialiseerd ===");
            for (int i = 0; i < turnQueue.Count; i++)
            {
                UnityEngine.Debug.Log($"{i + 1}. {turnQueue[i].Name} (Team: {turnQueue[i].Team}, SPD: {turnQueue[i].GetSpeed()})");
            }
        }

        public void RecalculateTurnOrder(List<CombatantController> allCombatants)
        {
            var currentCombatant = CurrentCombatant;
            
            turnQueue = allCombatants
                .Where(c => c.IsAlive)
                .OrderByDescending(c => c.GetSpeed())
                .ThenBy(c => UnityEngine.Random.value)
                .ToList();

            if (currentCombatant != null && turnQueue.Contains(currentCombatant))
            {
                currentTurnIndex = turnQueue.IndexOf(currentCombatant);
            }
            else
            {
                currentTurnIndex = 0;
            }
        }

        public bool AdvanceTurn()
        {
            do
            {
                currentTurnIndex++;

                if (currentTurnIndex >= turnQueue.Count)
                {
                    return false;
                }
            }
            while (!CurrentCombatant.IsAlive);

            return true;
        }

        public void StartNewRound(List<CombatantController> allCombatants)
        {
            turnQueue = allCombatants
                .Where(c => c.IsAlive)
                .OrderByDescending(c => c.GetSpeed())
                .ThenBy(c => UnityEngine.Random.value)
                .ToList();

            currentTurnIndex = 0;
            
            UnityEngine.Debug.Log("=== Nieuwe Ronde Begonnen - Turn Order ===");
            for (int i = 0; i < turnQueue.Count; i++)
            {
                UnityEngine.Debug.Log($"{i + 1}. {turnQueue[i].Name} (Team: {turnQueue[i].Team}, SPD: {turnQueue[i].GetSpeed()})");
            }
        }

        public List<CombatantController> GetTurnOrder(int upcomingTurns = 5)
        {
            var upcomingOrder = new List<CombatantController>();
            
            int index = currentTurnIndex;
            int turnsAdded = 0;

            while (turnsAdded < upcomingTurns)
            {
                if (index >= turnQueue.Count)
                {
                    index = 0;
                }

                var combatant = turnQueue[index];
                if (combatant.IsAlive)
                {
                    upcomingOrder.Add(combatant);
                    turnsAdded++;
                }

                index++;

                if (index == currentTurnIndex && turnsAdded > 0)
                {
                    break;
                }
            }

            return upcomingOrder;
        }

        public bool HasActiveCombatants()
        {
            return turnQueue.Any(c => c.IsAlive);
        }

        public void RemoveDefeatedCombatants()
        {
            int removedBeforeCurrent = 0;
            
            for (int i = 0; i < turnQueue.Count; i++)
            {
                if (!turnQueue[i].IsAlive)
                {
                    if (i < currentTurnIndex)
                    {
                        removedBeforeCurrent++;
                    }
                }
            }
            
            turnQueue.RemoveAll(c => !c.IsAlive);
            
            currentTurnIndex -= removedBeforeCurrent;
            
            if (currentTurnIndex < 0)
            {
                currentTurnIndex = 0;
            }
            else if (currentTurnIndex >= turnQueue.Count && turnQueue.Count > 0)
            {
                currentTurnIndex = turnQueue.Count - 1;
            }
        }
    }
}

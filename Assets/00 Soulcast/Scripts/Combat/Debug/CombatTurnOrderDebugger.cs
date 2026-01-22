using UnityEngine;
using Soulcast.Combat.Core;
using Soulcast.Combat.UI;
using System.Text;

namespace Soulcast.Combat.Debugging
{
    public class CombatTurnOrderDebugger : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private CombatManager combatManager;
        [SerializeField] private TurnOrderVisualizer turnOrderVisualizer;
        [SerializeField] private bool autoUpdateVisualizer = true;
        [SerializeField] private bool logTurnOrderEveryTurn = true;

        private void Awake()
        {
            if (combatManager == null)
            {
                combatManager = FindFirstObjectByType<CombatManager>();
            }

            if (turnOrderVisualizer == null)
            {
                turnOrderVisualizer = FindFirstObjectByType<TurnOrderVisualizer>();
            }

            if (turnOrderVisualizer != null && combatManager != null)
            {
                turnOrderVisualizer.Initialize(combatManager);
            }
        }

        private void OnEnable()
        {
            if (autoUpdateVisualizer)
            {
                CombatEvents.OnCombatStart += OnCombatStarted;
                CombatEvents.OnCombatEnd += OnCombatEnded;
                CombatEvents.OnTurnStart += OnTurnStarted;
            }
        }

        private void OnDisable()
        {
            CombatEvents.OnCombatStart -= OnCombatStarted;
            CombatEvents.OnCombatEnd -= OnCombatEnded;
            CombatEvents.OnTurnStart -= OnTurnStarted;
        }

        private void OnCombatStarted()
        {
            if (turnOrderVisualizer != null)
            {
                turnOrderVisualizer.Show();
                turnOrderVisualizer.UpdateTurnOrder();
            }

            if (logTurnOrderEveryTurn)
            {
                LogCurrentTurnOrder();
            }
        }

        private void OnCombatEnded(CombatTeam winner)
        {
            if (turnOrderVisualizer != null)
            {
                turnOrderVisualizer.Hide();
            }
        }

        private void OnTurnStarted(CombatantController currentCombatant)
        {
            if (turnOrderVisualizer != null)
            {
                turnOrderVisualizer.UpdateTurnOrder();
            }

            if (logTurnOrderEveryTurn)
            {
                LogCurrentTurnOrder();
            }
        }

        [ContextMenu("Log Current Turn Order")]
        public void LogCurrentTurnOrder()
        {
            if (combatManager == null)
            {
                UnityEngine.Debug.LogWarning("CombatManager is niet toegewezen!");
                return;
            }

            var turnQueue = combatManager.GetTurnQueue();
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("=== HUIDIGE TURN ORDER ===");
            
            var currentCombatant = combatManager.CurrentCombatant;
            if (currentCombatant != null)
            {
                sb.AppendLine($"Huidige beurt: {currentCombatant.Name} ({currentCombatant.Team}, SPD: {currentCombatant.GetSpeed()})");
                sb.AppendLine();
            }

            sb.AppendLine("Volgende beurten:");
            for (int i = 0; i < turnQueue.Count; i++)
            {
                var combatant = turnQueue[i];
                sb.AppendLine($"{i + 1}. {combatant.Name} ({combatant.Team}, SPD: {combatant.GetSpeed()})");
            }

            UnityEngine.Debug.Log(sb.ToString());
        }

        [ContextMenu("Log All Combatants Stats")]
        public void LogAllCombatantsStats()
        {
            if (combatManager == null)
            {
                UnityEngine.Debug.LogWarning("CombatManager is niet toegewezen!");
                return;
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("=== ALLE COMBATANTEN ===");
            
            sb.AppendLine("\n--- PLAYER TEAM ---");
            foreach (var combatant in combatManager.PlayerTeam)
            {
                sb.AppendLine($"{combatant.Name}: SPD={combatant.GetSpeed()}, HP={combatant.Monster.Stats.CurrentHealth}/{combatant.Monster.Stats.MaxHealth}, Alive={combatant.IsAlive}");
            }

            sb.AppendLine("\n--- ENEMY TEAM ---");
            foreach (var combatant in combatManager.EnemyTeam)
            {
                sb.AppendLine($"{combatant.Name}: SPD={combatant.GetSpeed()}, HP={combatant.Monster.Stats.CurrentHealth}/{combatant.Monster.Stats.MaxHealth}, Alive={combatant.IsAlive}");
            }

            UnityEngine.Debug.Log(sb.ToString());
        }
    }
}

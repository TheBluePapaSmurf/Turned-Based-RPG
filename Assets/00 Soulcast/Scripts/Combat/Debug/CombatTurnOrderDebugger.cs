using UnityEngine;
using Soulcast.Combat.Core;
using System.Text;

namespace Soulcast.Combat.Debugging
{
    public class CombatTurnOrderDebugger : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private CombatManager combatManager;
        [SerializeField] private bool showDebugGUI = true;
        [SerializeField] private bool logTurnOrderEveryTurn = true;

        private GUIStyle headerStyle;
        private GUIStyle normalStyle;
        private GUIStyle playerStyle;
        private GUIStyle enemyStyle;

        private void Awake()
        {
            if (combatManager == null)
            {
                combatManager = FindFirstObjectByType<CombatManager>();
            }
        }

        private void OnGUI()
        {
            if (!showDebugGUI || combatManager == null) return;

            InitializeStyles();

            float width = 400f;
            float height = 300f;
            float x = Screen.width - width - 10;
            float y = 10;

            GUI.Box(new Rect(x, y, width, height), "");
            
            GUILayout.BeginArea(new Rect(x + 10, y + 10, width - 20, height - 20));
            
            GUILayout.Label("Turn Order Debug", headerStyle);
            GUILayout.Space(10);

            var currentCombatant = combatManager.CurrentCombatant;
            if (currentCombatant != null)
            {
                GUIStyle style = currentCombatant.Team == CombatTeam.Player ? playerStyle : enemyStyle;
                GUILayout.Label($"Huidige Beurt: {currentCombatant.Name}", style);
                GUILayout.Label($"Team: {currentCombatant.Team}", normalStyle);
                GUILayout.Label($"SPD: {currentCombatant.GetSpeed()}", normalStyle);
                GUILayout.Space(10);
            }

            GUILayout.Label("Volgende Beurten:", headerStyle);
            
            var turnQueue = combatManager.GetTurnQueue();
            for (int i = 0; i < Mathf.Min(8, turnQueue.Count); i++)
            {
                var combatant = turnQueue[i];
                GUIStyle style = combatant.Team == CombatTeam.Player ? playerStyle : enemyStyle;
                string marker = i == 0 ? "► " : $"{i + 1}. ";
                GUILayout.Label($"{marker}{combatant.Name} (SPD: {combatant.GetSpeed()})", style);
            }

            GUILayout.EndArea();
        }

        private void InitializeStyles()
        {
            if (headerStyle == null)
            {
                headerStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 16,
                    fontStyle = FontStyle.Bold,
                    normal = { textColor = Color.white }
                };
            }

            if (normalStyle == null)
            {
                normalStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 12,
                    normal = { textColor = Color.white }
                };
            }

            if (playerStyle == null)
            {
                playerStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 12,
                    normal = { textColor = new Color(0.3f, 0.8f, 1f) }
                };
            }

            if (enemyStyle == null)
            {
                enemyStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 12,
                    normal = { textColor = new Color(1f, 0.4f, 0.4f) }
                };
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

using System.Collections.Generic;
using Soulcast.Combat.Core;
using Soulcast.Combat.Data;
using Soulcast.Combat.Monsters;
using UnityEngine;

namespace Soulcast.Combat.Testing
{
    public class CombatSystemTester : MonoBehaviour
    {
        [Header("Combat Setup")]
        [SerializeField] private CombatManager combatManager;
        
        [Header("Player Team")]
        [SerializeField] private List<MonsterData> playerMonsters = new List<MonsterData>();
        [SerializeField] private List<GameObject> playerVisuals = new List<GameObject>();
        
        [Header("Enemy Team")]
        [SerializeField] private List<MonsterData> enemyMonsters = new List<MonsterData>();
        [SerializeField] private List<GameObject> enemyVisuals = new List<GameObject>();
        
        [Header("Monster Levels")]
        [SerializeField] private int playerMonstersLevel = 10;
        [SerializeField] private int enemyMonstersLevel = 10;
        
        [Header("Test Settings")]
        [SerializeField] private bool startCombatOnStart = false;
        [SerializeField] private bool logCombatEvents = true;

        private List<MonsterInstance> playerInstances;
        private List<MonsterInstance> enemyInstances;

        private void Start()
        {
            if (combatManager == null)
            {
                combatManager = FindObjectOfType<CombatManager>();
                if (combatManager == null)
                {
                    Debug.LogError("Geen CombatManager gevonden in de scene!");
                    return;
                }
            }

            if (logCombatEvents)
            {
                SubscribeToCombatEvents();
            }

            if (startCombatOnStart)
            {
                StartTestCombat();
            }
        }

        private void OnDestroy()
        {
            if (logCombatEvents)
            {
                UnsubscribeFromCombatEvents();
            }
        }

        [ContextMenu("Start Test Combat")]
        public void StartTestCombat()
        {
            if (playerMonsters.Count == 0)
            {
                Debug.LogError("Geen player monsters geconfigureerd!");
                return;
            }

            if (enemyMonsters.Count == 0)
            {
                Debug.LogError("Geen enemy monsters geconfigureerd!");
                return;
            }

            CreateMonsterInstances();
            combatManager.StartCombat(playerInstances, enemyInstances, playerVisuals, enemyVisuals);
        }

        private void CreateMonsterInstances()
        {
            playerInstances = new List<MonsterInstance>();
            foreach (var monsterData in playerMonsters)
            {
                if (monsterData != null)
                {
                    var instance = new MonsterInstance(monsterData, playerMonstersLevel);
                    playerInstances.Add(instance);
                }
            }

            enemyInstances = new List<MonsterInstance>();
            foreach (var monsterData in enemyMonsters)
            {
                if (monsterData != null)
                {
                    var instance = new MonsterInstance(monsterData, enemyMonstersLevel);
                    enemyInstances.Add(instance);
                }
            }
        }

        private void SubscribeToCombatEvents()
        {
            CombatEvents.OnCombatStart += HandleCombatStart;
            CombatEvents.OnCombatEnd += HandleCombatEnd;
            CombatEvents.OnTurnStart += HandleTurnStart;
            CombatEvents.OnTurnEnd += HandleTurnEnd;
            CombatEvents.OnSkillExecuted += HandleSkillExecuted;
            CombatEvents.OnDamageTaken += HandleDamageTaken;
            CombatEvents.OnHealingReceived += HandleHealingReceived;
            CombatEvents.OnMonsterDefeated += HandleMonsterDefeated;
            CombatEvents.OnVictory += HandleVictory;
            CombatEvents.OnDefeat += HandleDefeat;
        }

        private void UnsubscribeFromCombatEvents()
        {
            CombatEvents.OnCombatStart -= HandleCombatStart;
            CombatEvents.OnCombatEnd -= HandleCombatEnd;
            CombatEvents.OnTurnStart -= HandleTurnStart;
            CombatEvents.OnTurnEnd -= HandleTurnEnd;
            CombatEvents.OnSkillExecuted -= HandleSkillExecuted;
            CombatEvents.OnDamageTaken -= HandleDamageTaken;
            CombatEvents.OnHealingReceived -= HandleHealingReceived;
            CombatEvents.OnMonsterDefeated -= HandleMonsterDefeated;
            CombatEvents.OnVictory -= HandleVictory;
            CombatEvents.OnDefeat -= HandleDefeat;
        }

        private void HandleCombatStart()
        {
            Debug.Log("=== COMBAT GESTART ===");
            Debug.Log($"Player Team: {string.Join(", ", playerInstances.ConvertAll(m => m.MonsterName))}");
            Debug.Log($"Enemy Team: {string.Join(", ", enemyInstances.ConvertAll(m => m.MonsterName))}");
        }

        private void HandleCombatEnd(CombatTeam winner)
        {
            Debug.Log($"=== COMBAT AFGELOPEN - Winnaar: {winner} ===");
        }

        private void HandleTurnStart(CombatantController combatant)
        {
            Debug.Log($"--- {combatant.Name} ({combatant.Team}) begint beurt ---");
            Debug.Log($"HP: {combatant.Monster.Stats.CurrentHealth}/{combatant.Monster.Stats.FinalStats.healthPoints}");
            Debug.Log($"Energie: {combatant.CurrentEnergy}/{combatant.Monster.MonsterData.MaxEnergy}");
        }

        private void HandleTurnEnd(CombatantController combatant)
        {
            Debug.Log($"--- {combatant.Name} ({combatant.Team}) eindigt beurt ---");
        }

        private void HandleSkillExecuted(CombatantController caster, SkillExecutionResult result)
        {
            if (result.WasSuccess)
            {
                string targetsInfo = string.Join(", ", result.Targets.ConvertAll(t => t.Name));
                string critInfo = result.WasCritical ? " [CRITICAL!]" : "";
                
                Debug.Log($"{caster.Name} gebruikt {result.UsedSkill.SkillName} op {targetsInfo}{critInfo}");
                
                if (result.DamageDealt.Count > 0)
                {
                    Debug.Log($"Totale Schade: {result.GetTotalDamage()}");
                }
                
                if (result.HealingDealt.Count > 0)
                {
                    Debug.Log($"Totale Healing: {result.GetTotalHealing()}");
                }
            }
            else
            {
                Debug.LogWarning($"{caster.Name} kon skill niet gebruiken: {result.FailReason}");
            }
        }

        private void HandleDamageTaken(CombatantController target, int damage)
        {
            Debug.Log($"{target.Name} neemt {damage} schade! (HP: {target.Monster.Stats.CurrentHealth}/{target.Monster.Stats.FinalStats.healthPoints})");
        }

        private void HandleHealingReceived(CombatantController target, int healing)
        {
            Debug.Log($"{target.Name} ontvangt {healing} healing! (HP: {target.Monster.Stats.CurrentHealth}/{target.Monster.Stats.FinalStats.healthPoints})");
        }

        private void HandleMonsterDefeated(CombatantController defeated)
        {
            Debug.Log($"💀 {defeated.Name} ({defeated.Team}) is verslagen!");
        }

        private void HandleVictory(CombatTeam winner)
        {
            Debug.Log($"🎉 {winner} WINT DE COMBAT!");
        }

        private void HandleDefeat(CombatTeam loser)
        {
            Debug.Log($"💥 {loser} VERLIEST DE COMBAT!");
        }

        private void OnGUI()
        {
            if (combatManager == null || combatManager.CurrentState == CombatState.Idle)
                return;

            GUILayout.BeginArea(new Rect(10, 10, 400, 600));
            GUILayout.Label("=== COMBAT STATUS ===", GUI.skin.box);
            GUILayout.Label($"State: {combatManager.CurrentState}");
            
            if (combatManager.CurrentCombatant != null)
            {
                var current = combatManager.CurrentCombatant;
                GUILayout.Label($"Huidige Beurt: {current.Name} ({current.Team})");
                GUILayout.Label($"HP: {current.Monster.Stats.CurrentHealth}/{current.Monster.Stats.FinalStats.healthPoints}");
                GUILayout.Label($"Energie: {current.CurrentEnergy}/{current.Monster.MonsterData.MaxEnergy}");
            }

            GUILayout.Space(10);
            GUILayout.Label("=== PLAYER TEAM ===", GUI.skin.box);
            DisplayTeamInfo(combatManager.PlayerTeam);

            GUILayout.Space(10);
            GUILayout.Label("=== ENEMY TEAM ===", GUI.skin.box);
            DisplayTeamInfo(combatManager.EnemyTeam);

            GUILayout.EndArea();
        }

        private void DisplayTeamInfo(IReadOnlyList<CombatantController> team)
        {
            foreach (var combatant in team)
            {
                string status = combatant.IsAlive ? "✓" : "✗";
                string info = $"{status} {combatant.Name} - HP: {combatant.Monster.Stats.CurrentHealth}/{combatant.Monster.Stats.FinalStats.healthPoints} | Energy: {combatant.CurrentEnergy}";
                GUILayout.Label(info);
            }
        }
    }
}

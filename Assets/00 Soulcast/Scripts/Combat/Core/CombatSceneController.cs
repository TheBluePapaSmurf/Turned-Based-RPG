using System;
using System.Collections.Generic;
using Soulcast.Combat.Data;
using Soulcast.Combat.Monsters;
using Soulcast.Combat.UI;
using UnityEngine;

namespace Soulcast.Combat.Core
{
    [Serializable]
    public class TestMonsterEntry
    {
        [Tooltip("The monster to use in the test combat")]
        public MonsterData monsterData;

        [Tooltip("The level to spawn this monster at")]
        public int level = GameConstants.CombatScene.DefaultTestMonsterLevel;

        [Tooltip("The evolution stage to spawn this monster at (0 = base form)")]
        [Range(GameConstants.Evolution.MinEvolutionLevel, GameConstants.Evolution.MaxEvolutionLevel)]
        public int evolutionStage = 0;
    }

    public class CombatSceneController : MonoBehaviour
    {
        [Header("Core Systems")]
        [SerializeField] private CombatManager combatManager;
        [SerializeField] private MonsterSpawner monsterSpawner;
        [SerializeField] private TargetSelector targetSelector;
        [SerializeField] private PlayerActionController playerActionController;
        [SerializeField] private SkillPanel skillPanel;

        [Header("Test Configuration")]
        [SerializeField] private List<TestMonsterEntry> testPlayerMonsters;
        [SerializeField] private List<TestMonsterEntry> testEnemyMonsters;
        [SerializeField] private bool startCombatOnAwake = false;
        
        private bool currentBattleIsBoss = false;
        private int currentBossIndex = 0;

        private void Start()
        {
            InitializeSystems();
            
            if (CombatTransitionEffect.Instance != null)
            {
                CombatTransitionEffect.Instance.FadeIn(GameConstants.CombatScene.DefaultTransitionFadeInDuration);
            }
            
            if (CombatTransitionManager.Instance.HasPendingCombat)
            {
                LoadPendingCombat();
            }
            else if (startCombatOnAwake)
            {
                StartTestCombat();
            }
        }
        
        /// <summary>Laad een pending combat inclusief boss battle detectie</summary>
        private void LoadPendingCombat()
        {
            CombatTransitionManager.Instance.GetPendingCombatData(
                out List<MonsterInstance> playerTeam,
                out List<MonsterInstance> enemyTeam,
                out bool isBossBattle,
                out int bossIndex
            );
            
            if (playerTeam != null && enemyTeam != null)
            {
                currentBattleIsBoss = isBossBattle;
                currentBossIndex = bossIndex;
                
                Debug.Log($"[CombatSceneController] Laden van pending combat: {playerTeam.Count} vs {enemyTeam.Count} (Boss Battle: {isBossBattle})");
                StartCombat(playerTeam, enemyTeam);
                CombatTransitionManager.Instance.ClearPendingTeams();
            }
            else
            {
                Debug.LogWarning("[CombatSceneController] Pending combat data is ongeldig!");
            }
        }

        private void InitializeSystems()
        {
            if (combatManager == null)
                Debug.LogWarning("[CombatSceneController] CombatManager reference is not assigned.");

            if (monsterSpawner == null)
                Debug.LogWarning("[CombatSceneController] MonsterSpawner reference is not assigned.");

            if (targetSelector == null)
                Debug.LogWarning("[CombatSceneController] TargetSelector reference is not assigned.");

            if (playerActionController == null)
                Debug.LogWarning("[CombatSceneController] PlayerActionController reference is not assigned.");

            if (skillPanel == null)
                Debug.LogWarning("[CombatSceneController] SkillPanel reference is not assigned.");

            if (targetSelector != null && combatManager != null)
            {
                targetSelector.Initialize(combatManager);
            }

            if (playerActionController != null && skillPanel != null)
            {
                playerActionController.SetReferences(combatManager, targetSelector, skillPanel);
                skillPanel.SetActionController(playerActionController);
            }

            Debug.Log("✓ Combat systems geïnitialiseerd");
        }

        public void StartTestCombat()
        {
            if (testPlayerMonsters == null || testPlayerMonsters.Count == 0)
            {
                Debug.LogWarning("Geen player monsters geconfigureerd voor test!");
                return;
            }

            if (testEnemyMonsters == null || testEnemyMonsters.Count == 0)
            {
                Debug.LogWarning("Geen enemy monsters geconfigureerd voor test!");
                return;
            }

            List<MonsterInstance> playerInstances = CreateMonsterInstances(testPlayerMonsters);
            List<MonsterInstance> enemyInstances = CreateMonsterInstances(testEnemyMonsters);

            StartCombat(playerInstances, enemyInstances);
        }

        /// <summary>Start het combat met optionele boss battle spawning</summary>
        public void StartCombat(List<MonsterInstance> playerMonsters, List<MonsterInstance> enemyMonsters)
        {
            if (monsterSpawner == null)
            {
                Debug.LogError("MonsterSpawner niet gevonden!");
                return;
            }

            if (combatManager == null)
            {
                Debug.LogError("CombatManager niet gevonden!");
                return;
            }

            monsterSpawner.ClearAllMonsters();

            List<GameObject> playerVisuals = monsterSpawner.SpawnPlayerTeam(playerMonsters, out _);
            
            List<GameObject> enemyVisuals;
            if (currentBattleIsBoss)
            {
                enemyVisuals = monsterSpawner.SpawnBossBattleTeam(enemyMonsters, currentBossIndex, out _);
                Debug.Log($"[CombatSceneController] Boss battle spawned op BossBattleSpawns (boss index: {currentBossIndex})");
            }
            else
            {
                enemyVisuals = monsterSpawner.SpawnEnemyTeam(enemyMonsters, out _);
            }

            combatManager.SetBossBattleConfig(currentBattleIsBoss, currentBossIndex);
            combatManager.StartCombat(playerMonsters, enemyMonsters, playerVisuals, enemyVisuals);
            
            if (currentBattleIsBoss)
            {
                monsterSpawner.UpdateHealthBarControllers(
                    new List<CombatantController>(combatManager.PlayerTeam),
                    new List<CombatantController>(combatManager.EnemyTeam),
                    skipEnemyIndex: currentBossIndex
                );
            }
            else
            {
                monsterSpawner.UpdateHealthBarControllers(
                    new List<CombatantController>(combatManager.PlayerTeam),
                    new List<CombatantController>(combatManager.EnemyTeam)
                );
            }
            
            CombatEvents.RaiseBossBattleStart(currentBattleIsBoss, currentBossIndex);

            Debug.Log($"Combat gestart: {playerMonsters.Count} vs {enemyMonsters.Count} (Boss: {currentBattleIsBoss})");
        }

        private List<MonsterInstance> CreateMonsterInstances(List<TestMonsterEntry> entries)
        {
            var instances = new List<MonsterInstance>();

            foreach (var entry in entries)
            {
                if (entry?.monsterData == null)
                    continue;

                int clampedStage = Mathf.Clamp(
                    entry.evolutionStage,
                    GameConstants.Evolution.MinEvolutionLevel,
                    entry.monsterData.MaxEvolutionStages);
                var instance = new MonsterInstance(entry.monsterData, level: entry.level, evolutionStage: clampedStage);
                instances.Add(instance);
            }

            return instances;
        }

        public void EndCombat()
        {
            if (combatManager != null)
            {
                combatManager.ForceEndCombat();
            }

            if (monsterSpawner != null)
            {
                monsterSpawner.ClearAllMonsters();
            }

            Debug.Log("Combat beëindigd");
        }

        private void OnDestroy()
        {
            EndCombat();
        }
    }
}

using System.Collections.Generic;
using Soulcast.Combat.Monsters;
using Soulcast.Combat.UI;
using UnityEngine;

namespace Soulcast.Combat.Core
{
    public class MonsterSpawner : MonoBehaviour
    {
        [Header("Spawn Configuration")]
        [SerializeField] private Transform playerSpawnParent;
        [SerializeField] private Transform enemySpawnParent;
        [SerializeField] private Transform bossBattleSpawnParent;
        [SerializeField] private GameObject defaultMonsterPrefab;
        [SerializeField] private GameObject floatingHealthBarPrefab;
        [SerializeField] private GameObject playerCombatInfoPrefab;
        [SerializeField] private Transform  playerCombatInfoParent;
        [SerializeField] private float spawnHeight = 0f;

        private List<GameObject> spawnedPlayerMonsters = new List<GameObject>();
        private List<GameObject> spawnedEnemyMonsters  = new List<GameObject>();
        private List<FloatingHealthBar> activeHealthBars  = new List<FloatingHealthBar>();
        private List<PlayerCombatInfo>  activeCombatInfos = new List<PlayerCombatInfo>();

        public List<GameObject> SpawnPlayerTeam(List<MonsterInstance> playerMonsters, out List<CombatantController> controllers)
        {
            return SpawnTeam(playerMonsters, playerSpawnParent, CombatTeam.Player, spawnedPlayerMonsters, out controllers);
        }

        /// <summary>Spawn het enemy team op de standaard enemy spawn punten</summary>
        public List<GameObject> SpawnEnemyTeam(List<MonsterInstance> enemyMonsters, out List<CombatantController> controllers)
        {
            return SpawnTeam(enemyMonsters, enemySpawnParent, CombatTeam.Enemy, spawnedEnemyMonsters, out controllers);
        }
        
        /// <summary>Spawn het enemy team op de boss battle spawn punten; de boss (bossIndex) krijgt geen FloatingHealthBar</summary>
        public List<GameObject> SpawnBossBattleTeam(List<MonsterInstance> enemyMonsters, int bossIndex, out List<CombatantController> controllers)
        {
            Transform spawnParent = bossBattleSpawnParent != null ? bossBattleSpawnParent : enemySpawnParent;
            
            if (bossBattleSpawnParent == null)
            {
                Debug.LogWarning("[MonsterSpawner] BossBattleSpawnParent niet ingesteld, valt terug op EnemySpawnParent");
            }
            
            return SpawnTeam(enemyMonsters, spawnParent, CombatTeam.Enemy, spawnedEnemyMonsters, bossIndex, out controllers);
        }

        private List<GameObject> SpawnTeam(
            List<MonsterInstance> monsters,
            Transform spawnParent,
            CombatTeam team,
            List<GameObject> spawnList,
            out List<CombatantController> controllers)
        {
            return SpawnTeam(monsters, spawnParent, team, spawnList, skipHealthBarIndex: -1, out controllers);
        }

        private List<GameObject> SpawnTeam(
            List<MonsterInstance> monsters,
            Transform spawnParent,
            CombatTeam team,
            List<GameObject> spawnList,
            int skipHealthBarIndex,
            out List<CombatantController> controllers)
        {
            controllers = new List<CombatantController>();
            List<GameObject> visualObjects = new List<GameObject>();

            if (spawnParent == null || monsters == null || monsters.Count == 0)
            {
                Debug.LogWarning($"Kan {team} team niet spawnen: missende configuratie");
                return visualObjects;
            }

            List<Transform> spawnPoints = GetSpawnPoints(spawnParent);

            for (int i = 0; i < monsters.Count && i < spawnPoints.Count; i++)
            {
                GameObject monsterObj = SpawnMonsterAtPosition(monsters[i], spawnPoints[i].position, spawnPoints[i].rotation);
                
                if (monsterObj != null)
                {
                    monsterObj.name = $"{monsters[i].MonsterName} ({team})";
                    monsterObj.transform.SetParent(spawnParent);
                    visualObjects.Add(monsterObj);
                    spawnList.Add(monsterObj);

                    CombatantController controller = new CombatantController(monsters[i], team, monsterObj, i);
                    controllers.Add(controller);

                    bool isBossWithDedicatedHealthBar = skipHealthBarIndex >= 0 && i == skipHealthBarIndex;
                    if (!isBossWithDedicatedHealthBar)
                    {
                        if (team == CombatTeam.Player)
                            CreatePlayerCombatInfo(controller);
                        else
                            CreateFloatingHealthBar(monsterObj.transform, controller);
                    }
                    else
                    {
                        Debug.Log($"[MonsterSpawner] Boss '{monsters[i].MonsterName}' krijgt geen FloatingHealthBar (gebruikt BossPanel)");
                    }
                }
            }

            Debug.Log($"Spawned {visualObjects.Count} {team} monsters");
            return visualObjects;
        }

        private GameObject SpawnMonsterAtPosition(MonsterInstance monster, Vector3 position, Quaternion rotation)
        {
            int evolutionStage = monster.CurrentEvolutionStage;
            GameObject prefabToUse = monster.MonsterData.GetModelPrefabForStage(evolutionStage);

            if (prefabToUse == null)
            {
                Debug.LogWarning($"{monster.MonsterName} (stage {evolutionStage}) heeft geen Model Prefab! Gebruik default prefab.");
                prefabToUse = defaultMonsterPrefab;
            }

            if (prefabToUse == null)
            {
                Debug.LogWarning($"{monster.MonsterName}: Geen prefab beschikbaar, spawn placeholder cube.");
                GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cube.transform.position = position + Vector3.up * spawnHeight;
                cube.transform.rotation = rotation;
                cube.transform.localScale = Vector3.one * 0.8f;
                return cube;
            }

            GameObject monsterObj = Instantiate(prefabToUse, position + Vector3.up * spawnHeight, rotation);

            monsterObj.transform.localScale = monster.ModelScale;
            
            SetupMonsterAnimator(monsterObj, monster);
            
            return monsterObj;
        }

        private void SetupMonsterAnimator(GameObject monsterObj, MonsterInstance monster)
        {
            int evolutionStage = monster.CurrentEvolutionStage;
            RuntimeAnimatorController animatorController = monster.MonsterData.GetAnimatorControllerForStage(evolutionStage);
            
            if (animatorController == null)
            {
                return;
            }

            Animator animator = monsterObj.GetComponent<Animator>();
            
            if (animator == null)
            {
                animator = monsterObj.GetComponentInChildren<Animator>();
            }

            if (animator == null)
            {
                Debug.LogWarning($"{monster.MonsterName}: Model heeft geen Animator component!");
                return;
            }

            animator.runtimeAnimatorController = animatorController;
            Debug.Log($"✓ Animator controller ingesteld voor {monster.MonsterName} (stage {evolutionStage})");
        }

        /// <summary>Instantiates a PlayerCombatInfo card and docks it under playerCombatInfoParent.</summary>
        private void CreatePlayerCombatInfo(CombatantController controller)
        {
            if (playerCombatInfoPrefab == null)
            {
                Debug.LogWarning("[MonsterSpawner] Player Combat Info prefab niet ingesteld — speler krijgt geen Combat Info kaart.");
                return;
            }

            Transform parent = playerCombatInfoParent != null ? playerCombatInfoParent : transform;
            GameObject infoObj = Instantiate(playerCombatInfoPrefab, parent);
            infoObj.SetActive(true);

            PlayerCombatInfo combatInfo = infoObj.GetComponent<PlayerCombatInfo>();
            if (combatInfo != null)
            {
                combatInfo.Initialize(controller);
                activeCombatInfos.Add(combatInfo);
                controller.SetCombatInfo(combatInfo);
            }
            else
            {
                Debug.LogWarning("[MonsterSpawner] PlayerCombatInfo component niet gevonden op prefab!");
            }
        }

        private void CreateFloatingHealthBar(Transform monsterTransform, CombatantController controller)
        {
            if (floatingHealthBarPrefab == null)
            {
                GameObject template = GameObject.Find("Floating Health Bar Template");
                if (template != null)
                {
                    floatingHealthBarPrefab = template;
                }
                else
                {
                    Debug.LogWarning("Floating Health Bar prefab niet gevonden!");
                    return;
                }
            }

            GameObject healthBarObj = Instantiate(floatingHealthBarPrefab);
            healthBarObj.SetActive(true);
            
            FloatingHealthBar healthBar = healthBarObj.GetComponent<FloatingHealthBar>();
            
            if (healthBar != null)
            {
                healthBar.Initialize(controller, monsterTransform);
                activeHealthBars.Add(healthBar);
                controller.SetHealthBar(healthBar);
            }
        }

        private List<Transform> GetSpawnPoints(Transform parent)
        {
            List<Transform> spawnPoints = new List<Transform>();
            
            foreach (Transform child in parent)
            {
                spawnPoints.Add(child);
            }

            if (spawnPoints.Count == 0)
            {
                Debug.LogWarning($"Geen spawn points gevonden in {parent.name}!");
                spawnPoints.Add(parent);
            }

            return spawnPoints;
        }

        public void UpdateHealthBarControllers(List<CombatantController> playerControllers, List<CombatantController> enemyControllers)
        {
            UpdateHealthBarControllers(playerControllers, enemyControllers, skipEnemyIndex: -1);
        }

        /// <summary>Koppelt active health bars aan de juiste controllers; slaat de boss (skipEnemyIndex) over</summary>
        public void UpdateHealthBarControllers(List<CombatantController> playerControllers, List<CombatantController> enemyControllers, int skipEnemyIndex)
        {
            List<CombatantController> controllersWithHealthBars = new List<CombatantController>();
            controllersWithHealthBars.AddRange(playerControllers);

            for (int i = 0; i < enemyControllers.Count; i++)
            {
                if (i != skipEnemyIndex)
                {
                    controllersWithHealthBars.Add(enemyControllers[i]);
                }
            }

            if (activeHealthBars.Count != controllersWithHealthBars.Count)
            {
                Debug.LogWarning($"[MonsterSpawner] UpdateHealthBarControllers: {activeHealthBars.Count} health bars vs {controllersWithHealthBars.Count} controllers");
            }

            for (int i = 0; i < Mathf.Min(activeHealthBars.Count, controllersWithHealthBars.Count); i++)
            {
                if (activeHealthBars[i] != null && controllersWithHealthBars[i] != null)
                {
                    activeHealthBars[i].Initialize(controllersWithHealthBars[i], controllersWithHealthBars[i].VisualRepresentation.transform);
                    controllersWithHealthBars[i].SetHealthBar(activeHealthBars[i]);
                }
            }
        }

        public void ClearAllMonsters()
        {
            foreach (var monster in spawnedPlayerMonsters)
                if (monster != null) Destroy(monster);

            foreach (var monster in spawnedEnemyMonsters)
                if (monster != null) Destroy(monster);

            foreach (var healthBar in activeHealthBars)
                if (healthBar != null) Destroy(healthBar.gameObject);

            foreach (var combatInfo in activeCombatInfos)
                if (combatInfo != null) Destroy(combatInfo.gameObject);

            spawnedPlayerMonsters.Clear();
            spawnedEnemyMonsters.Clear();
            activeHealthBars.Clear();
            activeCombatInfos.Clear();
        }
    }
}

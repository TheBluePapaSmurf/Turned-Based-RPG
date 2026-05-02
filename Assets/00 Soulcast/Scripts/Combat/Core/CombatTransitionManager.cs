using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Soulcast.Combat.Monsters;
using Soulcast.Enemy;
using Soulcast.SaveSystem;

namespace Soulcast.Combat.Core
{
    public class CombatTransitionManager : MonoBehaviour
    {
        private static CombatTransitionManager instance;
        public static CombatTransitionManager Instance
        {
            get
            {
                if (instance == null)
                {
                    GameObject managerObject = new GameObject("CombatTransitionManager");
                    instance = managerObject.AddComponent<CombatTransitionManager>();
                    DontDestroyOnLoad(managerObject);
                }
                return instance;
            }
        }
        
        [Header("Scene Configuration")]
        [Tooltip("Fallback combat scene die gebruikt wordt als de EnemyTeamManager geen scene heeft ingesteld")]
        [SerializeField] private string combatSceneName = "CombatTestScene";
        
        private List<MonsterInstance> pendingPlayerTeam;
        private List<MonsterInstance> pendingEnemyTeam;
        private EnemyTeamManager.BattleRewards pendingRewards;
        private string returnSceneName;
        private Vector3 playerReturnPosition;
        private Quaternion playerReturnRotation;
        private string defeatedEnemyId;
        private bool hasPendingCombat = false;
        private bool playerWonLastCombat = false;
        private bool pendingIsBossBattle = false;
        private int pendingBossIndex = 0;
        private bool pendingIsPermanentDefeat = false;
        private bool needsSaveOnOverworldReturn = false;
        private string deferredPermanentDefeatId = null;
        
        public bool HasPendingCombat => hasPendingCombat;
        public bool HasReturnScene => !string.IsNullOrEmpty(returnSceneName);
        public EnemyTeamManager.BattleRewards PendingRewards => pendingRewards;
        public Vector3 PlayerReturnPosition => playerReturnPosition;
        public Quaternion PlayerReturnRotation => playerReturnRotation;
        public bool PlayerWonLastCombat => playerWonLastCombat;
        public bool PendingIsBossBattle => pendingIsBossBattle;
        public int PendingBossIndex => pendingBossIndex;
        
        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            instance = this;
            DontDestroyOnLoad(gameObject);
            
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        
        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
        
        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name == returnSceneName && !string.IsNullOrEmpty(returnSceneName))
            {
                RestorePlayerPosition();
            }

            if (needsSaveOnOverworldReturn && scene.name == returnSceneName && !string.IsNullOrEmpty(returnSceneName))
            {
                needsSaveOnOverworldReturn = false;
                StartCoroutine(SaveAfterFrame());
            }
        }

        /// <summary>Wacht tot WorldStateSaveModule beschikbaar is, verwerk de permanent defeat en sla op</summary>
        private IEnumerator SaveAfterFrame()
        {
            float maxWaitTime = 3f;
            float elapsedTime = 0f;

            while (WorldStateSaveModule.Instance == null && elapsedTime < maxWaitTime)
            {
                yield return null;
                elapsedTime += Time.unscaledDeltaTime;
            }

            if (WorldStateSaveModule.Instance != null && !string.IsNullOrEmpty(deferredPermanentDefeatId))
            {
                WorldStateSaveModule.Instance.MarkEnemyPermanentlyDefeated(deferredPermanentDefeatId);
                Debug.Log($"[CombatTransitionManager] WorldStateSaveModule: Enemy '{deferredPermanentDefeatId}' permanent verslagen geregistreerd.");
            }
            else if (WorldStateSaveModule.Instance == null)
            {
                Debug.LogWarning($"[CombatTransitionManager] WorldStateSaveModule niet beschikbaar na {maxWaitTime}s wachten — permanent defeat '{deferredPermanentDefeatId}' niet opgeslagen.");
            }

            deferredPermanentDefeatId = null;

            while (SaveManager.Instance == null && elapsedTime < maxWaitTime)
            {
                yield return null;
                elapsedTime += Time.unscaledDeltaTime;
            }

            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.SaveGame();
                Debug.Log("[CombatTransitionManager] Game opgeslagen na permanent verslagen vijand.");
            }
            else
            {
                Debug.LogWarning("[CombatTransitionManager] SaveManager niet gevonden — permanent defeat niet opgeslagen naar schijf.");
            }
        }
        
        private void RestorePlayerPosition()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                CharacterController characterController = player.GetComponent<CharacterController>();
                if (characterController != null)
                {
                    characterController.enabled = false;
                }
                
                player.transform.position = playerReturnPosition;
                player.transform.rotation = playerReturnRotation;
                
                if (characterController != null)
                {
                    characterController.enabled = true;
                }
                
                Debug.Log($"[CombatTransitionManager] Player positie hersteld naar: {playerReturnPosition}");
            }
            else
            {
                Debug.LogWarning("[CombatTransitionManager] Player niet gevonden om positie te herstellen");
            }
        }
        
        public void InitiateCombat(List<MonsterInstance> playerTeam, List<MonsterInstance> enemyTeam)
        {
            InitiateCombat(playerTeam, enemyTeam, null, null);
        }
        
        public void InitiateCombat(List<MonsterInstance> playerTeam, List<MonsterInstance> enemyTeam, EnemyTeamManager.BattleRewards rewards)
        {
            InitiateCombat(playerTeam, enemyTeam, rewards, null);
        }
        
        public void InitiateCombat(List<MonsterInstance> playerTeam, List<MonsterInstance> enemyTeam, EnemyTeamManager.BattleRewards rewards, string enemyId)
        {
            InitiateCombat(playerTeam, enemyTeam, rewards, enemyId, false, 0, combatSceneName, false);
        }

        /// <summary>Start combat waarbij de combat scene uit de EnemyTeamManager gehaald wordt</summary>
        public void InitiateCombat(List<MonsterInstance> playerTeam, EnemyTeamManager enemyManager)
        {
            string resolvedScene = ResolveSceneName(enemyManager);
            string enemyId = enemyManager.UniqueEnemyId;
            bool isPermanentDefeat = enemyManager.IsPermanentDefeat;

            Debug.Log($"[CombatTransitionManager] InitiateCombat — enemyId: {enemyId}, isPermanentDefeat: {isPermanentDefeat}");

            InitiateCombat(
                playerTeam,
                enemyManager.GetTeam(),
                enemyManager.Rewards,
                enemyId,
                enemyManager.IsBossBattle,
                enemyManager.BossMonsterIndex,
                resolvedScene,
                isPermanentDefeat
            );
        }
        
        /// <summary>Start een combat met optionele boss battle configuratie</summary>
        public void InitiateCombat(List<MonsterInstance> playerTeam, List<MonsterInstance> enemyTeam, EnemyTeamManager.BattleRewards rewards, string enemyId, bool isBossBattle, int bossIndex)
        {
            InitiateCombat(playerTeam, enemyTeam, rewards, enemyId, isBossBattle, bossIndex, combatSceneName, false);
        }

        /// <summary>Interne implementatie — gebruikt de meegegeven scene naam</summary>
        public void InitiateCombatInScene(List<MonsterInstance> playerTeam, List<MonsterInstance> enemyTeam, string targetSceneName, bool isBossBattle = false, int bossIndex = 0)
        {
            string resolvedSceneName = string.IsNullOrWhiteSpace(targetSceneName)
                ? combatSceneName
                : targetSceneName;

            InitiateCombat(playerTeam, enemyTeam, null, null, isBossBattle, bossIndex, resolvedSceneName, false);
        }

        private void InitiateCombat(List<MonsterInstance> playerTeam, List<MonsterInstance> enemyTeam, EnemyTeamManager.BattleRewards rewards, string enemyId, bool isBossBattle, int bossIndex, string targetSceneName, bool isPermanentDefeat)
        {
            if (playerTeam == null || playerTeam.Count == 0)
            {
                Debug.LogError("[CombatTransitionManager] Player team is leeg of null!");
                return;
            }
            
            if (enemyTeam == null || enemyTeam.Count == 0)
            {
                Debug.LogError("[CombatTransitionManager] Enemy team is leeg of null!");
                return;
            }
            
            pendingPlayerTeam = new List<MonsterInstance>(playerTeam);
            pendingEnemyTeam = new List<MonsterInstance>(enemyTeam);
            pendingRewards = rewards;
            defeatedEnemyId = enemyId;
            pendingIsBossBattle = isBossBattle;
            pendingBossIndex = bossIndex;
            pendingIsPermanentDefeat = isPermanentDefeat;
            returnSceneName = SceneManager.GetActiveScene().name;
            hasPendingCombat = true;
            
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerReturnPosition = player.transform.position;
                playerReturnRotation = player.transform.rotation;
                Debug.Log($"[CombatTransitionManager] Player positie opgeslagen: {playerReturnPosition}");
            }
            else
            {
                Debug.LogWarning("[CombatTransitionManager] Player niet gevonden - positie niet opgeslagen");
            }
            
            Debug.Log($"[CombatTransitionManager] Combat geïnitieerd: {playerTeam.Count} vs {enemyTeam.Count}");
            Debug.Log($"[CombatTransitionManager] Return scene: {returnSceneName}");
            if (rewards != null)
            {
                Debug.Log($"[CombatTransitionManager] Rewards: {rewards.soulCoins} coins, {rewards.crystals} crystals, {rewards.experiencePerMonster} XP");
            }
            if (!string.IsNullOrEmpty(enemyId))
            {
                Debug.Log($"[CombatTransitionManager] Enemy ID: {enemyId}");
            }
            Debug.Log($"[CombatTransitionManager] Laden van combat scene: {targetSceneName}");
            
            if (CombatTransitionEffect.Instance != null)
            {
                CombatTransitionEffect.Instance.PlayTransitionEffect(() =>
                {
                    SceneManager.LoadScene(targetSceneName);
                });
            }
            else
            {
                SceneManager.LoadScene(targetSceneName);
            }
        }

        /// <summary>Geeft de combat scene naam terug uit de EnemyTeamManager, of valt terug op de Inspector-waarde</summary>
        private string ResolveSceneName(EnemyTeamManager enemyManager)
        {
            if (enemyManager != null && enemyManager.HasCombatScene)
            {
                return enemyManager.CombatSceneName;
            }

            Debug.LogWarning($"[CombatTransitionManager] EnemyTeamManager heeft geen combat scene ingesteld, fallback naar: {combatSceneName}");
            return combatSceneName;
        }
        
        /// <summary>Haal pending combat data op inclusief boss battle info</summary>
        public void GetPendingCombatData(out List<MonsterInstance> playerTeam, out List<MonsterInstance> enemyTeam)
        {
            playerTeam = pendingPlayerTeam;
            enemyTeam = pendingEnemyTeam;
        }
        
        /// <summary>Haal pending combat data op inclusief boss battle info</summary>
        public void GetPendingCombatData(out List<MonsterInstance> playerTeam, out List<MonsterInstance> enemyTeam, out bool isBossBattle, out int bossIndex)
        {
            playerTeam = pendingPlayerTeam;
            enemyTeam = pendingEnemyTeam;
            isBossBattle = pendingIsBossBattle;
            bossIndex = pendingBossIndex;
        }
        
        public void HealPendingTeams()
        {
            if (pendingPlayerTeam != null)
            {
                foreach (var monster in pendingPlayerTeam)
                {
                    if (monster != null)
                    {
                        monster.Stats.FullHeal();
                    }
                }
                Debug.Log("[CombatTransitionManager] Player team fully healed for retry");
            }
            
            if (pendingEnemyTeam != null)
            {
                foreach (var monster in pendingEnemyTeam)
                {
                    if (monster != null)
                    {
                        monster.Stats.FullHeal();
                    }
                }
                Debug.Log("[CombatTransitionManager] Enemy team fully healed for retry");
            }
        }
        
        public void ClearPendingTeams()
        {
            // Don't clear hasPendingCombat flag - keep it true for retry functionality
            // Only clear teams when explicitly requested (e.g., on return to overworld)
            // This allows retry to work properly
            
            Debug.Log("[CombatTransitionManager] ClearPendingTeams called - Teams remain available for retry");
        }
        
        public void FullyClearPendingTeams()
        {
            hasPendingCombat = false;
            pendingPlayerTeam = null;
            pendingEnemyTeam = null;
            
            Debug.Log("[CombatTransitionManager] Pending teams fully cleared");
        }
        
        public void ClearPendingCombat()
        {
            hasPendingCombat = false;
            pendingPlayerTeam = null;
            pendingEnemyTeam = null;
            pendingRewards = null;
            pendingIsBossBattle = false;
            pendingBossIndex = 0;
            
            if (playerWonLastCombat && !string.IsNullOrEmpty(defeatedEnemyId))
            {
                Enemy.DefeatedEnemyTracker.Instance.MarkEnemyAsDefeated(defeatedEnemyId);

                if (pendingIsPermanentDefeat)
                {
                    deferredPermanentDefeatId = defeatedEnemyId;
                    needsSaveOnOverworldReturn = true;
                    Debug.Log($"[CombatTransitionManager] Enemy '{defeatedEnemyId}' permanent verslagen — wordt verwerkt na scene load.");
                }

                Debug.Log($"[CombatTransitionManager] Enemy {defeatedEnemyId} gemarkeerd als verslagen (player won)");
                defeatedEnemyId = null;
            }
            else if (!playerWonLastCombat && !string.IsNullOrEmpty(defeatedEnemyId))
            {
                Debug.Log($"[CombatTransitionManager] Enemy {defeatedEnemyId} NIET gemarkeerd als verslagen (player lost)");
                defeatedEnemyId = null;
            }
            
            pendingIsPermanentDefeat = false;
            playerWonLastCombat = false;
            
            Debug.Log("[CombatTransitionManager] Alle pending combat data gewist");
        }
        
        public void MarkPlayerVictory()
        {
            playerWonLastCombat = true;
            Debug.Log("[CombatTransitionManager] Player victory gemarkeerd");
        }
        
        public void MarkPlayerDefeat()
        {
            playerWonLastCombat = false;
            Debug.Log("[CombatTransitionManager] Player defeat gemarkeerd");
        }
        
        public void ReturnToOverworld()
        {
            if (string.IsNullOrEmpty(returnSceneName))
            {
                Debug.LogWarning("[CombatTransitionManager] Geen return scene ingesteld!");
                return;
            }
            
            Debug.Log($"[CombatTransitionManager] Terugkeren naar: {returnSceneName}");
            
            if (CombatTransitionEffect.Instance != null)
            {
                CombatTransitionEffect.Instance.PlayReturnTransition(() =>
                {
                    SceneManager.LoadScene(returnSceneName);
                    
                    // Fully clear teams when returning to overworld (not just on combat clear)
                    FullyClearPendingTeams();
                    ClearPendingCombat();
                });
            }
            else
            {
                SceneManager.LoadScene(returnSceneName);
                
                // Fully clear teams when returning to overworld (not just on combat clear)
                FullyClearPendingTeams();
                ClearPendingCombat();
            }
        }
    }
}

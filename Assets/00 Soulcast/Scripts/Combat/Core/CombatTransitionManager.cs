using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Soulcast.Combat.Monsters;
using Soulcast.Enemy;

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
        [SerializeField] private string combatSceneName = "CombatTestScene";
        
        private List<MonsterInstance> pendingPlayerTeam;
        private List<MonsterInstance> pendingEnemyTeam;
        private EnemyTeamManager.BattleRewards pendingRewards;
        private string returnSceneName;
        private Vector3 playerReturnPosition;
        private Quaternion playerReturnRotation;
        private string defeatedEnemyId;
        private bool hasPendingCombat = false;
        
        public bool HasPendingCombat => hasPendingCombat;
        public bool HasReturnScene => !string.IsNullOrEmpty(returnSceneName);
        public EnemyTeamManager.BattleRewards PendingRewards => pendingRewards;
        public Vector3 PlayerReturnPosition => playerReturnPosition;
        public Quaternion PlayerReturnRotation => playerReturnRotation;
        
        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            instance = this;
            DontDestroyOnLoad(gameObject);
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
            Debug.Log($"[CombatTransitionManager] Laden van combat scene: {combatSceneName}");
            
            if (CombatTransitionEffect.Instance != null)
            {
                CombatTransitionEffect.Instance.PlayTransitionEffect(() =>
                {
                    SceneManager.LoadScene(combatSceneName);
                });
            }
            else
            {
                SceneManager.LoadScene(combatSceneName);
            }
        }
        
        public void GetPendingCombatData(out List<MonsterInstance> playerTeam, out List<MonsterInstance> enemyTeam)
        {
            playerTeam = pendingPlayerTeam;
            enemyTeam = pendingEnemyTeam;
        }
        
        public void ClearPendingTeams()
        {
            hasPendingCombat = false;
            pendingPlayerTeam = null;
            pendingEnemyTeam = null;
            
            Debug.Log("[CombatTransitionManager] Pending teams gewist (rewards blijven bewaard)");
        }
        
        public void ClearPendingCombat()
        {
            hasPendingCombat = false;
            pendingPlayerTeam = null;
            pendingEnemyTeam = null;
            pendingRewards = null;
            
            if (!string.IsNullOrEmpty(defeatedEnemyId))
            {
                Enemy.DefeatedEnemyTracker.Instance.MarkEnemyAsDefeated(defeatedEnemyId);
                defeatedEnemyId = null;
            }
            
            Debug.Log("[CombatTransitionManager] Alle pending combat data gewist");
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
                    ClearPendingCombat();
                });
            }
            else
            {
                SceneManager.LoadScene(returnSceneName);
                ClearPendingCombat();
            }
        }
    }
}

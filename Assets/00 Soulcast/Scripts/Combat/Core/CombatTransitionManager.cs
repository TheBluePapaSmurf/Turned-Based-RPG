using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Soulcast.Combat.Monsters;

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
        private string returnSceneName;
        private bool hasPendingCombat = false;
        
        public bool HasPendingCombat => hasPendingCombat;
        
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
            returnSceneName = SceneManager.GetActiveScene().name;
            hasPendingCombat = true;
            
            Debug.Log($"[CombatTransitionManager] Combat geïnitieerd: {playerTeam.Count} vs {enemyTeam.Count}");
            Debug.Log($"[CombatTransitionManager] Return scene: {returnSceneName}");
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
        
        public void ClearPendingCombat()
        {
            hasPendingCombat = false;
            pendingPlayerTeam = null;
            pendingEnemyTeam = null;
            
            Debug.Log("[CombatTransitionManager] Pending combat data gewist");
        }
        
        public void ReturnToOverworld()
        {
            if (string.IsNullOrEmpty(returnSceneName))
            {
                Debug.LogWarning("[CombatTransitionManager] Geen return scene ingesteld!");
                return;
            }
            
            Debug.Log($"[CombatTransitionManager] Terugkeren naar: {returnSceneName}");
            SceneManager.LoadScene(returnSceneName);
            
            ClearPendingCombat();
        }
    }
}

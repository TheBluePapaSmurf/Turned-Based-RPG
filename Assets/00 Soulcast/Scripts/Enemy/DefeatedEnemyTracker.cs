using UnityEngine;
using System.Collections.Generic;

namespace Soulcast.Enemy
{
    public class DefeatedEnemyTracker : MonoBehaviour
    {
        private static DefeatedEnemyTracker instance;
        public static DefeatedEnemyTracker Instance
        {
            get
            {
                if (instance == null)
                {
                    GameObject trackerObject = new GameObject("DefeatedEnemyTracker");
                    instance = trackerObject.AddComponent<DefeatedEnemyTracker>();
                    DontDestroyOnLoad(trackerObject);
                }
                return instance;
            }
        }
        
        private HashSet<string> defeatedEnemyIds = new HashSet<string>();
        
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
        
        public void MarkEnemyAsDefeated(string enemyId)
        {
            if (string.IsNullOrEmpty(enemyId))
            {
                Debug.LogWarning("[DefeatedEnemyTracker] Tried to mark enemy with null or empty ID as defeated");
                return;
            }
            
            defeatedEnemyIds.Add(enemyId);
            Debug.Log($"[DefeatedEnemyTracker] Enemy marked as defeated: {enemyId}");
        }
        
        public bool IsEnemyDefeated(string enemyId)
        {
            if (string.IsNullOrEmpty(enemyId))
            {
                return false;
            }
            
            return defeatedEnemyIds.Contains(enemyId);
        }
        
        public void ClearDefeatedEnemies()
        {
            defeatedEnemyIds.Clear();
            Debug.Log("[DefeatedEnemyTracker] All defeated enemies cleared");
        }
        
        public void RemoveDefeatedEnemy(string enemyId)
        {
            if (defeatedEnemyIds.Remove(enemyId))
            {
                Debug.Log($"[DefeatedEnemyTracker] Enemy removed from defeated list: {enemyId}");
            }
        }
    }
}

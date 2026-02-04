using UnityEngine;
using Soulcast.Core;

namespace Soulcast.Enemy
{
    [RequireComponent(typeof(UniqueIdentifier))]
    public class DefeatedEnemyHandler : MonoBehaviour
    {
        private void Start()
        {
            UniqueIdentifier uniqueId = GetComponent<UniqueIdentifier>();
            
            if (uniqueId == null)
            {
                Debug.LogWarning($"[DefeatedEnemyHandler] {gameObject.name} heeft geen UniqueIdentifier!");
                return;
            }
            
            if (DefeatedEnemyTracker.Instance.IsEnemyDefeated(uniqueId.UniqueId))
            {
                Debug.Log($"[DefeatedEnemyHandler] Enemy {gameObject.name} ({uniqueId.UniqueId}) is al verslagen - wordt verwijderd");
                Destroy(gameObject);
            }
        }
    }
}

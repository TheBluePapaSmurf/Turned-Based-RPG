using UnityEngine;

namespace Soulcast
{
    public class SpawnPoint : MonoBehaviour
    {
        [Header("Spawn Point Configuration")]
        [SerializeField] private string spawnPointName = "SpawnPointA";

        public string SpawnPointName => spawnPointName;

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, 0.5f);
            Gizmos.DrawLine(transform.position, transform.position + transform.forward * 1.5f);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(transform.position, 0.5f);
        }
    }
}

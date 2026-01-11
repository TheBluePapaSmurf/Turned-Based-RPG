using UnityEngine;

namespace Soulcast.Combat.Core
{
    public class SpawnPoint : MonoBehaviour
    {
        [Header("Spawn Point Info")]
        [SerializeField] private CombatTeam team;
        [SerializeField] private int slotIndex;
        [SerializeField] private Color gizmoColor = Color.green;
        [SerializeField] private float gizmoSize = 0.5f;

        public CombatTeam Team => team;
        public int SlotIndex => slotIndex;

        private void OnDrawGizmos()
        {
            Gizmos.color = gizmoColor;
            
            Vector3 position = transform.position;
            Gizmos.DrawWireSphere(position, gizmoSize);
            
            Gizmos.DrawLine(position, position + Vector3.up * (gizmoSize * 2));
            
            Vector3 forward = transform.forward;
            Gizmos.DrawRay(position, forward * gizmoSize * 1.5f);
            
            Gizmos.color = new Color(gizmoColor.r, gizmoColor.g, gizmoColor.b, 0.2f);
            Gizmos.DrawSphere(position, gizmoSize * 0.8f);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, gizmoSize * 1.2f);
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (team == CombatTeam.Player)
            {
                gizmoColor = new Color(0.3f, 0.7f, 1f);
            }
            else if (team == CombatTeam.Enemy)
            {
                gizmoColor = new Color(1f, 0.3f, 0.3f);
            }
        }
#endif
    }
}

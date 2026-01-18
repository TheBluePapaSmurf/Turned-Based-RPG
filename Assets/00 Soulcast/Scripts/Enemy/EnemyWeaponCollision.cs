using UnityEngine;

namespace Soulcast.Enemy
{
    [RequireComponent(typeof(Collider))]
    public class EnemyWeaponCollision : MonoBehaviour
    {
        [Header("Weapon Settings")]
        [SerializeField] private LayerMask targetLayerMask;
        [SerializeField] private bool debugMode = true;
        
        private Collider weaponCollider;
        private bool isWeaponActive;
        private EnemyChaseController enemyController;

        private void Awake()
        {
            weaponCollider = GetComponent<Collider>();
            
            if (weaponCollider == null)
            {
                Debug.LogError($"EnemyWeaponCollision on {gameObject.name} requires a Collider component!");
            }
            
            weaponCollider.isTrigger = true;
            
            DeactivateWeapon();
        }

        private void Start()
        {
            enemyController = GetComponentInParent<EnemyChaseController>();
            
            if (enemyController == null)
            {
                Debug.LogWarning($"EnemyWeaponCollision on {gameObject.name} could not find EnemyChaseController in parent hierarchy");
            }
        }

        public void ActivateWeapon()
        {
            isWeaponActive = true;
            
            if (debugMode)
            {
                Debug.Log($"[{gameObject.name}] Weapon ACTIVATED - Ready to hit");
            }
        }

        public void DeactivateWeapon()
        {
            isWeaponActive = false;
            
            if (debugMode)
            {
                Debug.Log($"[{gameObject.name}] Weapon DEACTIVATED");
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!isWeaponActive)
                return;

            if (!IsInLayerMask(other.gameObject.layer, targetLayerMask))
                return;

            OnWeaponHit(other);
        }

        private void OnWeaponHit(Collider hitCollider)
        {
            if (debugMode)
            {
                Debug.Log($"<color=red>[WEAPON HIT]</color> Enemy weapon hit: {hitCollider.gameObject.name} at position {hitCollider.transform.position}");
            }

            if (enemyController != null)
            {
                enemyController.OnWeaponHitTarget(hitCollider.gameObject);
            }

            DeactivateWeapon();
        }

        private bool IsInLayerMask(int layer, LayerMask layerMask)
        {
            return (layerMask.value & (1 << layer)) != 0;
        }

        private void OnDrawGizmos()
        {
            if (weaponCollider == null)
                weaponCollider = GetComponent<Collider>();

            if (weaponCollider == null)
                return;

            Gizmos.color = isWeaponActive ? Color.red : Color.gray;
            Gizmos.matrix = transform.localToWorldMatrix;

            if (weaponCollider is BoxCollider boxCollider)
            {
                Gizmos.DrawWireCube(boxCollider.center, boxCollider.size);
            }
            else if (weaponCollider is SphereCollider sphereCollider)
            {
                Gizmos.DrawWireSphere(sphereCollider.center, sphereCollider.radius);
            }
            else if (weaponCollider is CapsuleCollider capsuleCollider)
            {
                Gizmos.DrawWireSphere(capsuleCollider.center, capsuleCollider.radius);
            }
        }
    }
}

using UnityEngine;

namespace Soulcast.Player
{
    [RequireComponent(typeof(Collider))]
    public class PlayerWeaponCollision : MonoBehaviour
    {
        [Header("Weapon Settings")]
        [SerializeField] private LayerMask targetLayerMask;
        [SerializeField] private bool debugMode = true;
        
        private Collider weaponCollider;
        private bool isWeaponActive;
        private PlayerAttackController attackController;

        private void Awake()
        {
            weaponCollider = GetComponent<Collider>();
            
            if (weaponCollider == null)
            {
                Debug.LogError($"PlayerWeaponCollision on {gameObject.name} requires a Collider component!");
            }
            
            weaponCollider.isTrigger = true;
            
            DeactivateWeapon();
        }

        private void Start()
        {
            attackController = GetComponentInParent<PlayerAttackController>();
            
            if (attackController == null)
            {
                Debug.LogWarning($"PlayerWeaponCollision on {gameObject.name} could not find PlayerAttackController in parent hierarchy");
            }
        }

        public void ActivateWeapon()
        {
            isWeaponActive = true;
            
            if (debugMode)
            {
                Debug.Log($"[{gameObject.name}] Player weapon ACTIVATED - Ready to hit");
            }
        }

        public void DeactivateWeapon()
        {
            isWeaponActive = false;
            
            if (debugMode)
            {
                Debug.Log($"[{gameObject.name}] Player weapon DEACTIVATED");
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
                Debug.Log($"<color=cyan>[PLAYER WEAPON HIT]</color> Player weapon hit: {hitCollider.gameObject.name} at position {hitCollider.transform.position}");
            }

            if (attackController != null)
            {
                attackController.OnWeaponHitTarget(hitCollider.gameObject);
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

            Gizmos.color = isWeaponActive ? Color.cyan : Color.gray;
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

using UnityEngine;

namespace Soulcast.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class FallRespawnHandler : MonoBehaviour
    {
        [Header("Respawn Settings")]
        [SerializeField] private float fallThreshold = -20f;
        [SerializeField] private float respawnDelay = 0.5f;
        [SerializeField] private bool showDebugLogs = true;

        [Header("Respawn Point")]
        [SerializeField] private Transform respawnPoint;

        private CharacterController characterController;
        private PlayerMovementController movementController;
        private bool isRespawning = false;

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
            movementController = GetComponent<PlayerMovementController>();
        }

        private void Start()
        {
            if (respawnPoint == null)
            {
                FindRespawnPoint();
            }
        }

        private void Update()
        {
            if (isRespawning) return;

            if (transform.position.y < fallThreshold)
            {
                if (showDebugLogs)
                {
                    Debug.Log($"[FallRespawnHandler] Player viel onder Y={fallThreshold}. Respawning...");
                }
                RespawnPlayer();
            }
        }

        private void FindRespawnPoint()
        {
            SaveSystem.PlayerSpawner playerSpawner = FindFirstObjectByType<SaveSystem.PlayerSpawner>();
            
            if (playerSpawner != null)
            {
                Transform spawnPointTransform = playerSpawner.transform;
                respawnPoint = spawnPointTransform;
                
                if (showDebugLogs)
                {
                    Debug.Log($"[FallRespawnHandler] Automatisch spawn point gevonden: {respawnPoint.name}");
                }
            }
            else
            {
                Debug.LogWarning("[FallRespawnHandler] Geen PlayerSpawner gevonden in de scene. Stel handmatig een respawn point in.");
            }
        }

        private void RespawnPlayer()
        {
            if (respawnPoint == null)
            {
                Debug.LogError("[FallRespawnHandler] Kan niet respawnen: geen respawn point ingesteld!");
                return;
            }

            isRespawning = true;

            if (movementController != null)
            {
                movementController.StopMovement();
            }

            characterController.enabled = false;

            transform.position = respawnPoint.position;
            transform.rotation = respawnPoint.rotation;

            characterController.enabled = true;

            Invoke(nameof(ResetRespawnFlag), respawnDelay);

            if (showDebugLogs)
            {
                Debug.Log($"[FallRespawnHandler] Speler gerespawned naar: {respawnPoint.position}");
            }
        }

        private void ResetRespawnFlag()
        {
            isRespawning = false;
        }

        public void SetRespawnPoint(Transform newRespawnPoint)
        {
            respawnPoint = newRespawnPoint;
            
            if (showDebugLogs)
            {
                Debug.Log($"[FallRespawnHandler] Nieuw respawn point ingesteld: {newRespawnPoint.name}");
            }
        }

        public Transform GetRespawnPoint()
        {
            return respawnPoint;
        }

        private void OnDrawGizmosSelected()
        {
            if (respawnPoint != null)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawWireSphere(respawnPoint.position, 1f);
                Gizmos.DrawLine(respawnPoint.position, respawnPoint.position + respawnPoint.forward * 2f);
            }

            Gizmos.color = Color.red;
            Gizmos.DrawLine(new Vector3(-100f, fallThreshold, -100f), new Vector3(100f, fallThreshold, -100f));
            Gizmos.DrawLine(new Vector3(100f, fallThreshold, -100f), new Vector3(100f, fallThreshold, 100f));
            Gizmos.DrawLine(new Vector3(100f, fallThreshold, 100f), new Vector3(-100f, fallThreshold, 100f));
            Gizmos.DrawLine(new Vector3(-100f, fallThreshold, 100f), new Vector3(-100f, fallThreshold, -100f));
        }
    }
}

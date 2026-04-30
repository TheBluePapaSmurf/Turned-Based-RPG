using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Soulcast.SaveSystem;
using Soulcast.Enemy;

namespace Soulcast.Dungeon
{
    /// <summary>
    /// Controls a dungeon door that unlocks when all required enemies are defeated.
    /// Checks the WorldStateSaveModule for enemy defeat status using unique enemy IDs.
    /// </summary>
    public class DungeonDoor : MonoBehaviour
    {
        [Header("Door Unlock Requirements")]
        [Tooltip("List of unique enemy IDs that must be defeated to unlock this door. " +
                 "These correspond to the 'uniqueEnemyId' field on EnemyTeamManager.")]
        [SerializeField] private List<DoorUnlockRequirement> unlockRequirements = new List<DoorUnlockRequirement>();

        [Header("Door Behaviour")]
        [Tooltip("How often (in seconds) the door checks if all required enemies are defeated.")]
        [SerializeField] private float checkInterval = 1f;

        [Tooltip("If true, the door stays unlocked permanently after opening (saved via WorldStateSaveModule).")]
        [SerializeField] private bool permanentUnlock = true;

        [Tooltip("Unique ID for this door in the world state system. Auto-generated if empty.")]
        [SerializeField] private string doorId;

        [Header("Door Visuals")]
        [Tooltip("The visual GameObject(s) to hide/disable when the door is unlocked.")]
        [SerializeField] private List<GameObject> doorVisuals = new List<GameObject>();

        [Tooltip("Optional particle effect or animation to play when the door unlocks.")]
        [SerializeField] private GameObject unlockEffectPrefab;

        [Tooltip("Optional collider to disable when the door unlocks. If empty, tries to find one on this GameObject.")]
        [SerializeField] private Collider doorCollider;

        [Header("Audio")]
        [Tooltip("Audio clip to play when the door unlocks.")]
        [SerializeField] private AudioClip unlockSound;

        [Header("Events")]
        [Tooltip("Fired when the door unlocks.")]
        public UnityEvent onDoorUnlocked;

        [Tooltip("Fired when a required enemy is defeated (passes the current progress ratio 0-1).")]
        public UnityEvent<float> onProgressChanged;

        private bool isUnlocked = false;
        private float checkTimer = 0f;
        private int lastDefeatedCount = -1;

        /// <summary>
        /// Returns true if this door has been unlocked.
        /// </summary>
        public bool IsUnlocked => isUnlocked;

        /// <summary>
        /// Returns the total number of required enemies for this door.
        /// </summary>
        public int TotalRequiredEnemies => unlockRequirements.Count;

        /// <summary>
        /// Returns the number of required enemies that have been defeated so far.
        /// </summary>
        public int DefeatedRequiredEnemies => CountDefeatedEnemies();

        /// <summary>
        /// Returns the unlock progress as a ratio from 0 to 1.
        /// </summary>
        public float UnlockProgress
        {
            get
            {
                if (unlockRequirements.Count == 0) return 1f;
                return (float)DefeatedRequiredEnemies / unlockRequirements.Count;
            }
        }

        private void Awake()
        {
            EnsureDoorId();
        }

        private void Start()
        {
            // Check if door was already permanently unlocked in a previous session
            if (permanentUnlock && CheckPermanentUnlockState())
            {
                UnlockDoor(playEffects: false);
                return;
            }

            // If there are no requirements, unlock immediately
            if (unlockRequirements.Count == 0)
            {
                Debug.LogWarning($"[DungeonDoor] {gameObject.name} has no unlock requirements. Unlocking immediately.");
                UnlockDoor(playEffects: false);
                return;
            }

            // Auto-find collider if not assigned
            if (doorCollider == null)
            {
                doorCollider = GetComponent<Collider>();
            }

            // Perform initial check
            CheckUnlockConditions();
        }

        private void Update()
        {
            if (isUnlocked) return;

            checkTimer += Time.deltaTime;
            if (checkTimer >= checkInterval)
            {
                checkTimer = 0f;
                CheckUnlockConditions();
            }
        }

        /// <summary>
        /// Checks all unlock requirements and unlocks the door if all enemies are defeated.
        /// </summary>
        private void CheckUnlockConditions()
        {
            int currentDefeatedCount = CountDefeatedEnemies();

            // Fire progress event if defeated count changed
            if (currentDefeatedCount != lastDefeatedCount)
            {
                lastDefeatedCount = currentDefeatedCount;
                float progress = unlockRequirements.Count > 0
                    ? (float)currentDefeatedCount / unlockRequirements.Count
                    : 1f;
                onProgressChanged?.Invoke(progress);

                Debug.Log($"[DungeonDoor] {gameObject.name} progress: {currentDefeatedCount}/{unlockRequirements.Count} enemies defeated.");
            }

            // All requirements met
            if (unlockRequirements.Count > 0 && currentDefeatedCount >= unlockRequirements.Count)
            {
                UnlockDoor(playEffects: true);
            }
        }

        /// <summary>
        /// Counts how many of the required enemies have been defeated.
        /// Checks both WorldStateSaveModule (persistent) and DefeatedEnemyTracker (session).
        /// </summary>
        private int CountDefeatedEnemies()
        {
            int defeatedCount = 0;

            for (int i = 0; i < unlockRequirements.Count; i++)
            {
                DoorUnlockRequirement requirement = unlockRequirements[i];

                if (string.IsNullOrEmpty(requirement.enemyId))
                    continue;

                bool isPersistentlyDefeated = WorldStateSaveModule.Instance != null
                    && WorldStateSaveModule.Instance.IsEnemyDefeated(requirement.enemyId);

                bool isSessionDefeated = DefeatedEnemyTracker.Instance != null
                    && DefeatedEnemyTracker.Instance.IsEnemyDefeated(requirement.enemyId);

                if (isPersistentlyDefeated || isSessionDefeated)
                {
                    defeatedCount++;
                }
            }

            return defeatedCount;
        }

        /// <summary>
        /// Unlocks the door: disables visuals, removes collider, plays effects, and fires events.
        /// </summary>
        private void UnlockDoor(bool playEffects)
        {
            if (isUnlocked) return;

            isUnlocked = true;
            Debug.Log($"[DungeonDoor] {gameObject.name} (ID: {doorId}) is now UNLOCKED!");

            // Disable door visuals
            for (int i = 0; i < doorVisuals.Count; i++)
            {
                if (doorVisuals[i] != null)
                {
                    doorVisuals[i].SetActive(false);
                }
            }

            // Disable collider so player can pass through
            if (doorCollider != null)
            {
                doorCollider.enabled = false;
            }

            if (playEffects)
            {
                // Spawn unlock VFX
                if (unlockEffectPrefab != null)
                {
                    Instantiate(unlockEffectPrefab, transform.position, transform.rotation);
                }

                // Play unlock sound
                if (unlockSound != null)
                {
                    AudioSource.PlayClipAtPoint(unlockSound, transform.position);
                }
            }

            // Save permanent unlock state
            if (permanentUnlock && WorldStateSaveModule.Instance != null)
            {
                WorldStateSaveModule.Instance.MarkObjectInteracted(doorId);
            }

            onDoorUnlocked?.Invoke();
        }

        /// <summary>
        /// Forces the door to unlock regardless of enemy defeat status.
        /// </summary>
        public void ForceUnlock()
        {
            UnlockDoor(playEffects: true);
        }

        /// <summary>
        /// Checks the WorldStateSaveModule for a previously saved permanent unlock.
        /// </summary>
        private bool CheckPermanentUnlockState()
        {
            if (WorldStateSaveModule.Instance == null) return false;

            return WorldStateSaveModule.Instance.IsObjectInteracted(doorId);
        }

        /// <summary>
        /// Generates a unique door ID if one hasn't been assigned.
        /// </summary>
        private void EnsureDoorId()
        {
            if (string.IsNullOrEmpty(doorId))
            {
                string sceneName = gameObject.scene.name;
                Vector3 position = transform.position;
                doorId = $"door_{sceneName}_{gameObject.name}_{position.x:F1}_{position.y:F1}_{position.z:F1}";
                Debug.Log($"[DungeonDoor] Auto-generated doorId: {doorId}");
            }
        }

        /// <summary>
        /// Returns info about which enemies are still alive for UI or debug purposes.
        /// </summary>
        public List<DoorUnlockStatus> GetUnlockStatusList()
        {
            List<DoorUnlockStatus> statusList = new List<DoorUnlockStatus>();

            for (int i = 0; i < unlockRequirements.Count; i++)
            {
                DoorUnlockRequirement requirement = unlockRequirements[i];

                bool isPersistentlyDefeated = !string.IsNullOrEmpty(requirement.enemyId)
                    && WorldStateSaveModule.Instance != null
                    && WorldStateSaveModule.Instance.IsEnemyDefeated(requirement.enemyId);

                bool isSessionDefeated = !string.IsNullOrEmpty(requirement.enemyId)
                    && DefeatedEnemyTracker.Instance != null
                    && DefeatedEnemyTracker.Instance.IsEnemyDefeated(requirement.enemyId);

                statusList.Add(new DoorUnlockStatus
                {
                    displayName = requirement.displayName,
                    enemyId = requirement.enemyId,
                    isDefeated = isPersistentlyDefeated || isSessionDefeated
                });
            }

            return statusList;
        }

        private void OnValidate()
        {
            if (string.IsNullOrEmpty(doorId) && gameObject.scene.IsValid())
            {
                Vector3 position = transform.position;
                doorId = $"door_{gameObject.scene.name}_{gameObject.name}_{position.x:F1}_{position.y:F1}_{position.z:F1}";
            }
        }
    }

    /// <summary>
    /// Defines a single enemy that must be defeated to unlock a door.
    /// </summary>
    [Serializable]
    public class DoorUnlockRequirement
    {
        [Tooltip("Readable name for this enemy (shown in UI, e.g. 'Shadow Guardian').")]
        public string displayName;

        [Tooltip("The unique enemy ID from the EnemyTeamManager component. " +
                 "Copy-paste this from the enemy's 'uniqueEnemyId' field.")]
        public string enemyId;
    }

    /// <summary>
    /// Status information for a single unlock requirement, used for UI display.
    /// </summary>
    public struct DoorUnlockStatus
    {
        public string displayName;
        public string enemyId;
        public bool isDefeated;
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using DamageNumbersPro;
using Soulcast.Audio;
using Soulcast.Core;
using Soulcast.Inventory;

namespace Soulcast.Loot
{
    /// <summary>
    /// Handles chest interaction: proximity detection, input handling,
    /// lid open animation, SFX playback, loot distribution, and UI notification.
    /// Attach to the chest root GameObject alongside a UniqueIdentifier and a Collider.
    /// </summary>
    [RequireComponent(typeof(UniqueIdentifier))]
    public class LootableChest : MonoBehaviour
    {
        [Header("Loot Configuration")]
        [Tooltip("The loot table defining what this chest can drop.")]
        [SerializeField] private ChestLootTable lootTable;

        [Header("Interaction")]
        [Tooltip("Range within which the player can interact with the chest.")]
        [SerializeField] private float interactionRange = 2.5f;

        [Tooltip("Layer mask for detecting the player.")]
        [SerializeField] private LayerMask playerLayerMask;

        [Header("Interact Prompt")]
        [Tooltip("DamageNumbersPro InteractText prefab to show as interact prompt above the chest.")]
        [SerializeField] private DamageNumber interactTextPrefab;

        [Tooltip("Height offset above the chest where the prompt spawns.")]
        [SerializeField] private float promptHeightOffset = 1.2f;

        [Tooltip("Text displayed on the interact prompt.")]
        [SerializeField] private string promptText = "[E] Loot";

        [Header("Lid Animation")]
        [Tooltip("Reference to the chest lid transform (e.g. SM_PROP_chest_top_dungeon_01).")]
        [SerializeField] private Transform lidTransform;

        [Tooltip("Target X rotation when the lid is fully open (degrees).")]
        [SerializeField] private float lidOpenAngle = -120f;

        [Tooltip("How fast the lid opens (degrees per second).")]
        [SerializeField] private float lidOpenSpeed = 180f;

        [Header("Audio")]
        [Tooltip("Sound effect played when the chest opens.")]
        [SerializeField] private AudioClip openSoundEffect;

        [Tooltip("Volume scale for the open sound effect.")]
        [SerializeField] [Range(0f, 1f)] private float openSoundVolume = 1f;

        [Header("Loot Popup UI")]
        [Tooltip("Reference to the ChestLootPopupUI in the HUD canvas.")]
        [SerializeField] private ChestLootPopupUI lootPopupUI;

        private UniqueIdentifier uniqueIdentifier;
        private PlayerInputActions inputActions;
        private DamageNumber activePromptInstance;
        private bool isPlayerInRange;
        private bool isLooted;
        private bool isLidOpening;
        private float currentLidAngle;
        private Vector3 lidClosedEulerAngles;

        public static event Action<string, List<LootResult>> OnChestLooted;

        private void Awake()
        {
            uniqueIdentifier = GetComponent<UniqueIdentifier>();
            inputActions = new PlayerInputActions();

            if (lidTransform != null)
            {
                lidClosedEulerAngles = lidTransform.localEulerAngles;
                currentLidAngle = 0f;
            }
        }

        private void Start()
        {
            // Check if this chest was already looted
            if (LootedChestTracker.Instance.IsChestLooted(uniqueIdentifier.UniqueId))
            {
                isLooted = true;
                OpenLidInstantly();
            }
        }

        private void OnEnable()
        {
            inputActions.Player.Interact.performed += HandleInteractPerformed;
            inputActions.Player.Interact.Enable();
        }

        private void OnDisable()
        {
            inputActions.Player.Interact.performed -= HandleInteractPerformed;
            inputActions.Player.Interact.Disable();
            DestroyPromptInstance();
        }

        private void Update()
        {
            CheckPlayerProximity();
            AnimateLidOpening();
        }

        /// <summary>Detects whether the player is within interaction range.</summary>
        private void CheckPlayerProximity()
        {
            Collider[] nearbyColliders = Physics.OverlapSphere(
                transform.position,
                interactionRange,
                playerLayerMask,
                QueryTriggerInteraction.Ignore
            );

            bool playerNearby = nearbyColliders.Length > 0;

            // Player just entered range: show prompt
            if (playerNearby && !isPlayerInRange && !isLooted)
            {
                SpawnPromptInstance();
            }

            // Player just left range: hide prompt
            if (!playerNearby && isPlayerInRange)
            {
                DestroyPromptInstance();
            }

            isPlayerInRange = playerNearby;
        }

        /// <summary>Spawns the DamageNumbersPro interact text above the chest.</summary>
        private void SpawnPromptInstance()
        {
            if (interactTextPrefab == null) return;
            if (activePromptInstance != null) return;

            Vector3 spawnPosition = transform.position + Vector3.up * promptHeightOffset;
            activePromptInstance = interactTextPrefab.Spawn(spawnPosition, promptText, transform);
        }

        /// <summary>Destroys the active interact prompt.</summary>
        private void DestroyPromptInstance()
        {
            if (activePromptInstance != null)
            {
                activePromptInstance.DestroyDNP();
                activePromptInstance = null;
            }
        }

        /// <summary>Handles the interact input action when the player presses E.</summary>
        private void HandleInteractPerformed(InputAction.CallbackContext context)
        {
            if (!isPlayerInRange || isLooted)
                return;

            LootChest();
        }

        /// <summary>Executes the full loot sequence: animate, play SFX, distribute loot, show UI.</summary>
        private void LootChest()
        {
            isLooted = true;
            isLidOpening = true;

            // Mark as looted in the tracker
            LootedChestTracker.Instance.MarkChestAsLooted(uniqueIdentifier.UniqueId);

            // Hide the interact prompt
            DestroyPromptInstance();

            // Play the open sound effect
            PlayOpenSound();

            // Roll and distribute the loot
            List<LootResult> results = RollAndDistributeLoot();

            // Show the loot popup UI
            if (lootPopupUI != null && results.Count > 0)
            {
                lootPopupUI.ShowLootResults(results);
            }

            // Fire event for external systems
            OnChestLooted?.Invoke(uniqueIdentifier.UniqueId, results);

            Debug.Log($"[LootableChest] Chest '{gameObject.name}' looted with {results.Count} item(s).");
        }

        /// <summary>Plays the chest open sound effect via the AudioManager.</summary>
        private void PlayOpenSound()
        {
            if (openSoundEffect == null) return;

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlaySFX(openSoundEffect, openSoundVolume);
            }
            else
            {
                Debug.LogWarning("[LootableChest] AudioManager not found. Cannot play open SFX.");
            }
        }

        /// <summary>
        /// Rolls quantities from the loot table and adds items to the player's inventory.
        /// Returns a list of LootResults for UI display.
        /// </summary>
        private List<LootResult> RollAndDistributeLoot()
        {
            List<LootResult> results = new List<LootResult>();

            if (lootTable == null || lootTable.LootEntries == null)
            {
                Debug.LogWarning($"[LootableChest] No loot table assigned to '{gameObject.name}'.");
                return results;
            }

            InventoryManager inventory = InventoryManager.Instance;
            if (inventory == null)
            {
                Debug.LogError("[LootableChest] InventoryManager not found. Loot cannot be distributed.");
                return results;
            }

            foreach (ChestLootEntry entry in lootTable.LootEntries)
            {
                int quantity = entry.RollQuantity();

                switch (entry.rewardType)
                {
                    case ChestRewardType.Currency:
                        inventory.AddCurrency(entry.currencyType, quantity);
                        break;

                    case ChestRewardType.SoulStone:
                        if (entry.soulStone != null)
                            inventory.AddSoulStone(entry.soulStone, quantity);
                        break;

                    case ChestRewardType.Material:
                        if (entry.material != null)
                            inventory.AddMaterial(entry.material, quantity);
                        break;
                }

                results.Add(new LootResult(
                    entry.GetDisplayName(),
                    entry.GetIcon(),
                    quantity
                ));
            }

            return results;
        }

        /// <summary>Smoothly animates the chest lid opening over time.</summary>
        private void AnimateLidOpening()
        {
            if (!isLidOpening || lidTransform == null)
                return;

            currentLidAngle = Mathf.MoveTowards(
                currentLidAngle,
                lidOpenAngle,
                lidOpenSpeed * Time.deltaTime
            );

            lidTransform.localEulerAngles = new Vector3(
                lidClosedEulerAngles.x + currentLidAngle,
                lidClosedEulerAngles.y,
                lidClosedEulerAngles.z
            );

            if (Mathf.Approximately(currentLidAngle, lidOpenAngle))
            {
                isLidOpening = false;
            }
        }

        /// <summary>Instantly opens the lid without animation (used for already-looted chests).</summary>
        private void OpenLidInstantly()
        {
            if (lidTransform == null) return;

            lidClosedEulerAngles = lidTransform.localEulerAngles;
            currentLidAngle = lidOpenAngle;

            lidTransform.localEulerAngles = new Vector3(
                lidClosedEulerAngles.x + lidOpenAngle,
                lidClosedEulerAngles.y,
                lidClosedEulerAngles.z
            );
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.8f, 0.2f, 0.3f);
            Gizmos.DrawWireSphere(transform.position, interactionRange);
            UnityEditor.Handles.Label(
                transform.position + Vector3.up * (promptHeightOffset + 0.3f),
                isLooted ? "LOOTED" : "CHEST"
            );
        }
#endif
    }
}

using UnityEngine;
using Soulcast.SaveSystem;

namespace Soulcast.SceneManagement
{
    [RequireComponent(typeof(Collider))]
    public class DoorTrigger : MonoBehaviour
    {
        [Header("Door Setup")]
        [SerializeField] private DoorConfiguration doorConfiguration;

        [Header("Interaction Settings")]
        [SerializeField] private KeyCode interactionKey = KeyCode.E;
        [SerializeField] private bool requiresInteraction = true;
        [SerializeField] private float interactionDistance = 3f;

        [Header("Visual Feedback")]
        [SerializeField] private GameObject interactionPrompt;

        private bool playerInRange = false;
        private Collider doorCollider;

        private void Awake()
        {
            doorCollider = GetComponent<Collider>();
            doorCollider.isTrigger = true;

            if (interactionPrompt != null)
            {
                interactionPrompt.SetActive(false);
            }
        }

        private void OnValidate()
        {
            if (doorConfiguration == null)
            {
                Debug.LogWarning($"Door '{gameObject.name}' has no DoorConfiguration assigned!", this);
            }
        }

        private void Update()
        {
            if (playerInRange && requiresInteraction && Input.GetKeyDown(interactionKey))
            {
                TriggerTransition();
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag(GameStrings.Tags.Player))
            {
                playerInRange = true;

                if (interactionPrompt != null)
                {
                    interactionPrompt.SetActive(requiresInteraction);
                }

                if (!requiresInteraction)
                {
                    TriggerTransition();
                }
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag(GameStrings.Tags.Player))
            {
                playerInRange = false;

                if (interactionPrompt != null)
                {
                    interactionPrompt.SetActive(false);
                }
            }
        }

        private void TriggerTransition()
        {
            if (doorConfiguration == null)
            {
                Debug.LogError($"Cannot trigger door '{gameObject.name}' - no configuration assigned!", this);
                return;
            }

            if (doorConfiguration.TargetScene == null)
            {
                Debug.LogError($"Door '{doorConfiguration.DoorName}' has no target scene assigned!", this);
                return;
            }

            if (SceneTransitionController.Instance != null)
            {
                SceneTransitionController.Instance.TransitionToScene(
                    doorConfiguration.TargetScene,
                    doorConfiguration.TargetSpawnLabel,
                    doorConfiguration.TransitionSound
                );
            }
            else
            {
                Debug.LogError("SceneTransitionController instance not found!");
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(0, 1, 1, 0.3f);
            if (doorCollider != null)
            {
                Gizmos.DrawCube(transform.position, doorCollider.bounds.size);
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, interactionDistance);
        }
    }
}

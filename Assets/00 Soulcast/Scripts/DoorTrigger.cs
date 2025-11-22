using UnityEngine;
using Soulcast.SaveSystem;

namespace Soulcast
{
    public class DoorTrigger : MonoBehaviour
    {
        [Header("Door Configuration")]
        [SerializeField] private string doorIdentifier = "DoorB";

        [Header("Destination Settings")]
        [SerializeField] private string targetSceneName = "NextScene";
        [SerializeField] private string targetSpawnPointName = "SpawnPointB";

        [Header("Interaction Settings")]
        [SerializeField] private KeyCode interactionKey = KeyCode.E;
        [SerializeField] private bool requiresInteractionKey = true;

        private bool playerInRange = false;

        private void Update()
        {
            if (playerInRange && requiresInteractionKey && Input.GetKeyDown(interactionKey))
            {
                TriggerTransition();
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                playerInRange = true;

                if (!requiresInteractionKey)
                {
                    TriggerTransition();
                }
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                playerInRange = false;
            }
        }

        private void TriggerTransition()
        {
            if (SceneTransitionController.Instance != null)
            {
                Debug.Log($"Transitioning through {doorIdentifier} to {targetSceneName} at {targetSpawnPointName}");
                SceneTransitionController.Instance.TransitionToScene(targetSceneName, targetSpawnPointName);
            }
            else
            {
                Debug.LogError("SceneTransitionController instance not found!");
            }
        }
    }
}

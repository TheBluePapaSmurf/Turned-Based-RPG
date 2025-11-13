using UnityEngine;

namespace Soulcast.DialogueSystem
{
    public class DialogueTrigger : MonoBehaviour
    {
        [SerializeField] private Dialogue dialogue;
        [SerializeField] private bool triggerOnStart = false;
        [SerializeField] private KeyCode interactionKey = KeyCode.E;
        [SerializeField] private float interactionDistance = 3f;

        private Transform playerTransform;
        private bool playerInRange = false;

        private void Start()
        {
            if (triggerOnStart && dialogue != null)
            {
                TriggerDialogue();
            }

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerTransform = player.transform;
            }
        }

        private void Update()
        {
            if (playerTransform == null || dialogue == null) return;

            float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);
            playerInRange = distanceToPlayer <= interactionDistance;

            if (playerInRange && Input.GetKeyDown(interactionKey) && !DialogueManager.Instance.IsDialogueActive)
            {
                TriggerDialogue();
            }
        }

        public void TriggerDialogue()
        {
            if (dialogue != null)
            {
                DialogueManager.Instance.StartDialogue(dialogue);
            }
            else
            {
                Debug.LogWarning("No dialogue assigned to DialogueTrigger");
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, interactionDistance);
        }
    }
}

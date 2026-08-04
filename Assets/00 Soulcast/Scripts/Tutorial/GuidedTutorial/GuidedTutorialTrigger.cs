using UnityEngine;

namespace Soulcast.Tutorial
{
    /// <summary>
    /// Generic trigger that starts a guided tutorial by ID.
    /// Can be triggered via UnityEvent, code call, or collider trigger.
    /// Attach to any GameObject that should initiate a tutorial.
    /// </summary>
    public class GuidedTutorialTrigger : MonoBehaviour
    {
        [Header("Tutorial")]
        [Tooltip("The unique tutorial ID to start (must match a GuidedTutorialData.tutorialId).")]
        [SerializeField] private string tutorialId;

        [Header("Trigger Mode")]
        [Tooltip("If true, triggers on OnEnable (useful for UI panels that activate).")]
        [SerializeField] private bool triggerOnEnable;

        [Tooltip("If true, triggers when a Player-tagged collider enters (3D trigger collider required).")]
        [SerializeField] private bool triggerOnColliderEnter;

        [Header("Options")]
        [Tooltip("Optional delay in seconds before starting the tutorial.")]
        [SerializeField] private float startDelay;

        private bool hasTriggered;

        private void OnEnable()
        {
            if (triggerOnEnable)
            {
                TryTrigger();
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!triggerOnColliderEnter)
                return;

            if (!other.CompareTag(GameStrings.Tags.Player))
                return;

            TryTrigger();
        }

        /// <summary>Public entry point — call from UnityEvents, buttons, or other scripts.</summary>
        public void TryTrigger()
        {
            if (hasTriggered)
                return;

            if (string.IsNullOrEmpty(tutorialId))
            {
                Debug.LogWarning("[GuidedTutorialTrigger] Tutorial ID is empty.");
                return;
            }

            hasTriggered = true;

            if (startDelay > 0f)
            {
                StartCoroutine(TriggerAfterDelay());
            }
            else
            {
                FireTutorial();
            }
        }

        /// <summary>Delays the tutorial start by the configured amount.</summary>
        private System.Collections.IEnumerator TriggerAfterDelay()
        {
            yield return new WaitForSeconds(startDelay);
            FireTutorial();
        }

        /// <summary>Attempts to start the tutorial through the manager.</summary>
        private void FireTutorial()
        {
            if (GuidedTutorialManager.Instance == null)
            {
                Debug.LogWarning("[GuidedTutorialTrigger] GuidedTutorialManager.Instance is null.");
                return;
            }

            bool started = GuidedTutorialManager.Instance.TryStartTutorial(tutorialId);

            if (!started)
            {
                // Allow re-trigger if it didn't actually start (e.g. another tutorial was active).
                hasTriggered = false;
            }
        }
    }
}

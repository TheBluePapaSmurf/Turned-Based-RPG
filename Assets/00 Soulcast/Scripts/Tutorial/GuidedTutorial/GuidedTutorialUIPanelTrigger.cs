using UnityEngine;

namespace Soulcast.Tutorial
{
    /// <summary>
    /// Triggers a guided tutorial when a UI panel becomes active.
    /// Uses OnEnable to detect panel activation — attach directly to the UI panel GameObject.
    /// Supports an optional frame delay to let the panel finish layout before the popup appears.
    /// </summary>
    public class GuidedTutorialUIPanelTrigger : MonoBehaviour
    {
        [Header("Tutorial")]
        [Tooltip("The guided tutorial ID to start when this panel opens.")]
        [SerializeField] private string tutorialId;

        [Tooltip("Number of frames to wait after OnEnable before triggering (allows layout to settle).")]
        [SerializeField] private int frameDelay = 2;

        private bool hasTriggered;

        private void OnEnable()
        {
            if (hasTriggered)
                return;

            if (string.IsNullOrEmpty(tutorialId))
                return;

            if (frameDelay > 0)
            {
                StartCoroutine(TriggerAfterFrames());
            }
            else
            {
                AttemptTrigger();
            }
        }

        /// <summary>Waits for a configurable number of frames before triggering.</summary>
        private System.Collections.IEnumerator TriggerAfterFrames()
        {
            for (int i = 0; i < frameDelay; i++)
            {
                yield return null;
            }

            AttemptTrigger();
        }

        /// <summary>Attempts to start the tutorial through the manager.</summary>
        private void AttemptTrigger()
        {
            if (GuidedTutorialManager.Instance == null)
            {
                Debug.LogWarning("[GuidedTutorialUIPanelTrigger] GuidedTutorialManager.Instance is null.");
                return;
            }

            bool started = GuidedTutorialManager.Instance.TryStartTutorial(tutorialId);

            if (started)
            {
                hasTriggered = true;
            }
        }
    }
}

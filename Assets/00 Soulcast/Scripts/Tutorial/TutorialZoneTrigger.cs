using UnityEngine;

namespace Soulcast.Tutorial
{
    /// <summary>
    /// Trigger collider that advances the tutorial when the player enters.
    /// Attach to an empty GameObject with a Collider (Is Trigger = true).
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class TutorialZoneTrigger : MonoBehaviour
    {
        public enum TriggerAction
        {
            NotifyCombatCompleted,
            NotifySummonGateReached
        }

        [SerializeField] private TriggerAction action;
        [SerializeField] private bool triggerOnce = true;

        private bool hasTriggered;

        private void OnTriggerEnter(Collider other)
        {
            if (hasTriggered && triggerOnce)
                return;

            if (!other.CompareTag(GameStrings.Tags.Player))
                return;

            hasTriggered = true;
            FireAction();
        }

        private void FireAction()
        {
            if (TutorialProgressTracker.Instance == null)
            {
                Debug.LogWarning("[TutorialZoneTrigger] TutorialProgressTracker.Instance is null.");
                return;
            }

            switch (action)
            {
                case TriggerAction.NotifyCombatCompleted:
                    TutorialProgressTracker.Instance.NotifyCombatCompleted();
                    break;
                case TriggerAction.NotifySummonGateReached:
                    TutorialProgressTracker.Instance.NotifySummonGateReached();
                    break;
            }
        }
    }
}

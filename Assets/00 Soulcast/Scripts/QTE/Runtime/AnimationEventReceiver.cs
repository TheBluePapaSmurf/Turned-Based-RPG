using UnityEngine;

namespace Soulcast.Combat.QTE
{
    public class AnimationEventReceiver : MonoBehaviour
    {
        [Header("Debug")]
        [SerializeField] private bool logEvents = true;

        public void QTE_BEGIN(string metaId)
        {
            if (logEvents)
            {
                Debug.Log($"[AnimationEventReceiver] QTE_BEGIN triggered with metaId: {metaId} on {gameObject.name}");
            }

            if (string.IsNullOrEmpty(metaId))
            {
                Debug.LogWarning($"[AnimationEventReceiver] QTE_BEGIN called with empty metaId on {gameObject.name}");
                return;
            }

            if (QTEManager.Instance != null)
            {
                QTEManager.Instance.HandleQTEBegin(metaId, transform);
            }
            else
            {
                Debug.LogError("[AnimationEventReceiver] QTEManager instance not found!");
            }
        }

        public void QTE_END(string metaId)
        {
            if (logEvents)
            {
                Debug.Log($"[AnimationEventReceiver] QTE_END triggered with metaId: {metaId} on {gameObject.name}");
            }

            if (string.IsNullOrEmpty(metaId))
            {
                Debug.LogWarning($"[AnimationEventReceiver] QTE_END called with empty metaId on {gameObject.name}");
                return;
            }

            if (QTEManager.Instance != null)
            {
                QTEManager.Instance.HandleQTEEnd(metaId);
            }
            else
            {
                Debug.LogError("[AnimationEventReceiver] QTEManager instance not found!");
            }
        }

        public void QTE_SHAKE(float amplitude)
        {
            if (logEvents)
            {
                Debug.Log($"[AnimationEventReceiver] QTE_SHAKE triggered with amplitude: {amplitude}");
            }

            if (Cinematics.CinematicController.Instance != null)
            {
                Cinematics.CinematicController.Instance.TriggerCameraShake(amplitude);
            }
        }
    }
}

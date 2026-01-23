using UnityEngine;
using Soulcast.Combat.Animation;
using Soulcast.Combat.Core;

namespace Soulcast.Combat.QTE
{
    public class AnimationEventReceiver : MonoBehaviour
    {
        [Header("Debug")]
        [SerializeField] private bool logEvents = true;

        private CombatAnimationController animationController;

        private void Awake()
        {
            animationController = GetComponent<CombatAnimationController>();
        }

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

            if (!ShouldExecuteQTE())
            {
                if (logEvents)
                {
                    Debug.Log($"[AnimationEventReceiver] QTE_BEGIN ignored - Monster is in Enemy team");
                }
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

        private bool ShouldExecuteQTE()
        {
            if (animationController == null)
            {
                animationController = GetComponent<CombatAnimationController>();
            }

            if (animationController == null || animationController.Combatant == null)
            {
                return true;
            }

            return animationController.Combatant.Team == CombatTeam.Player;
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

        public void QTE_COMPLETE(string metaId)
        {
            if (logEvents)
            {
                Debug.Log($"[AnimationEventReceiver] QTE_COMPLETE triggered with metaId: {metaId} on {gameObject.name}");
            }

            if (string.IsNullOrEmpty(metaId))
            {
                Debug.LogWarning($"[AnimationEventReceiver] QTE_COMPLETE called with empty metaId on {gameObject.name}");
                return;
            }

            if (animationController != null)
            {
                animationController.NotifyQTEAnimationComplete();
            }

            if (QTEManager.Instance != null)
            {
                QTEManager.Instance.HandleQTEComplete(metaId);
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

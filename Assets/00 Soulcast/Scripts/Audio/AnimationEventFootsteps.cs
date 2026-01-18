using UnityEngine;

namespace Soulcast.Audio
{
    public class AnimationEventFootsteps : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private FootstepController footstepController;

        [Header("Auto-Find Settings")]
        [SerializeField] private bool autoFindController = true;

        private void Awake()
        {
            if (footstepController == null && autoFindController)
            {
                footstepController = GetComponentInChildren<FootstepController>();
                
                if (footstepController == null)
                {
                    footstepController = GetComponent<FootstepController>();
                }

                if (footstepController == null)
                {
                    Debug.LogWarning("[AnimationEventFootsteps] No FootstepController found! Please assign one or add it to the character.");
                }
            }
        }

        public void OnFootstep()
        {
            if (footstepController != null)
            {
                footstepController.PlayFootstep();
            }
        }

        public void OnFootstepSoft()
        {
            if (footstepController != null)
            {
                footstepController.PlayFootstep(FootstepIntensity.Soft);
            }
        }

        public void OnFootstepMedium()
        {
            if (footstepController != null)
            {
                footstepController.PlayFootstep(FootstepIntensity.Medium);
            }
        }

        public void OnFootstepHard()
        {
            if (footstepController != null)
            {
                footstepController.PlayFootstep(FootstepIntensity.Hard);
            }
        }

        public void OnJump()
        {
            if (footstepController != null)
            {
                footstepController.PlayJump();
            }
        }

        public void OnLand()
        {
            if (footstepController != null)
            {
                footstepController.PlayLand();
            }
        }

        public void OnScuff()
        {
            if (footstepController != null)
            {
                footstepController.PlayScuff();
            }
        }
    }
}

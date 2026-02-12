using UnityEngine;

namespace Soulcast.Combat.Animation
{
    [RequireComponent(typeof(Animator))]
    public class WeaponAnimatorOverrideSetup : MonoBehaviour
    {
        [Header("Setup")]
        [Tooltip("De base Animator Controller (bijv. BowAndArrowStance)")]
        [SerializeField] private RuntimeAnimatorController baseController;
        
        [Tooltip("De AnimatorOverrideController voor dit weapon")]
        [SerializeField] private AnimatorOverrideController overrideController;
        
        private Animator weaponAnimator;
        
        private void Awake()
        {
            weaponAnimator = GetComponent<Animator>();
            SetupOverrideController();
        }
        
        private void SetupOverrideController()
        {
            if (baseController == null)
            {
                Debug.LogError("[WeaponAnimatorOverrideSetup] Base Controller niet ingesteld!", this);
                return;
            }
            
            if (overrideController == null)
            {
                overrideController = new AnimatorOverrideController(baseController);
            }
            else
            {
                overrideController.runtimeAnimatorController = baseController;
            }
            
            weaponAnimator.runtimeAnimatorController = overrideController;
        }
        
        public void OverrideAnimation(string stateName, AnimationClip newClip)
        {
            if (overrideController == null)
                return;
            
            overrideController[stateName] = newClip;
        }
    }
}

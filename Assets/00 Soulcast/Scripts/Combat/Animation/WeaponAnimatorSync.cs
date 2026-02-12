using UnityEngine;

namespace Soulcast.Combat.Animation
{
    public class WeaponAnimatorSync : MonoBehaviour
    {
        [Header("References")]
        [Tooltip("De Animator component van de weapon (bow, sword, etc.)")]
        [SerializeField] private Animator weaponAnimator;
        
        [Tooltip("De Animator component van de character/player")]
        [SerializeField] private Animator characterAnimator;
        
        [Header("Settings")]
        [Tooltip("Synchroniseer automatisch alle parameters")]
        [SerializeField] private bool autoSyncAllParameters = true;
        
        [Tooltip("Update frequentie (elke X frames, 0 = elke frame)")]
        [SerializeField] private int updateInterval = 0;
        
        private int frameCounter = 0;
        
        private void LateUpdate()
        {
            if (weaponAnimator == null || characterAnimator == null)
                return;
            
            if (updateInterval > 0)
            {
                frameCounter++;
                if (frameCounter < updateInterval)
                    return;
                    
                frameCounter = 0;
            }
            
            SyncAnimatorParameters();
        }
        
        private void SyncAnimatorParameters()
        {
            if (!autoSyncAllParameters)
                return;
            
            foreach (AnimatorControllerParameter param in characterAnimator.parameters)
            {
                if (!HasParameter(weaponAnimator, param.name))
                    continue;
                
                switch (param.type)
                {
                    case AnimatorControllerParameterType.Float:
                        float floatValue = characterAnimator.GetFloat(param.name);
                        weaponAnimator.SetFloat(param.name, floatValue);
                        break;
                        
                    case AnimatorControllerParameterType.Int:
                        int intValue = characterAnimator.GetInteger(param.name);
                        weaponAnimator.SetInteger(param.name, intValue);
                        break;
                        
                    case AnimatorControllerParameterType.Bool:
                        bool boolValue = characterAnimator.GetBool(param.name);
                        weaponAnimator.SetBool(param.name, boolValue);
                        break;
                        
                    case AnimatorControllerParameterType.Trigger:
                        break;
                }
            }
        }
        
        private bool HasParameter(Animator animator, string paramName)
        {
            foreach (AnimatorControllerParameter param in animator.parameters)
            {
                if (param.name == paramName)
                    return true;
            }
            return false;
        }
        
        public void SetCharacterAnimator(Animator animator)
        {
            characterAnimator = animator;
        }
        
        public void SetWeaponAnimator(Animator animator)
        {
            weaponAnimator = animator;
        }
        
#if UNITY_EDITOR
        private void OnValidate()
        {
            if (weaponAnimator == null)
            {
                weaponAnimator = GetComponent<Animator>();
            }
            
            if (characterAnimator == null && transform.parent != null)
            {
                characterAnimator = transform.parent.GetComponentInParent<Animator>();
            }
        }
#endif
    }
}

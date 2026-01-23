using UnityEngine;

namespace Soulcast.Combat.Animation
{
    public class AttackStateBehaviour : StateMachineBehaviour
    {
        [Tooltip("The name of the bool parameter to reset when exiting this state")]
        public string attackBoolName = "IsBasicAttacking";

        public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            animator.SetBool(attackBoolName, false);
            Debug.Log($"[AttackStateBehaviour] Exiting attack state, setting {attackBoolName} to false");
        }
    }
}

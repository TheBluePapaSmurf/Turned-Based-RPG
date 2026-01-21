using System;
using System.Collections;
using Soulcast.Combat.Core;
using Soulcast.Combat.Data;
using Soulcast.Combat.Effects;
using UnityEngine;
using UnityEngine.AI;

namespace Soulcast.Combat.Animation
{
    public class CombatAnimationController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Animator animator;
        [SerializeField] private NavMeshAgent navMeshAgent;
        [SerializeField] private SkillEffectController effectController;

        [Header("Settings")]
        [SerializeField] private float movementSpeed = 3f;
        [SerializeField] private float attackDistance = 1.5f;

        private CombatantController combatant;
        private Vector3 spawnPosition;
        private Quaternion spawnRotation;
        private bool isDead;
        private bool isAnimating;
        
        private SkillData currentSkill;
        private Vector3 currentTargetPosition;
        private Action onAnimationComplete;

        private static readonly int IdleHash = Animator.StringToHash("Idle");
        private static readonly int BasicHash = Animator.StringToHash("Basic");
        private static readonly int NormalHash = Animator.StringToHash("Normal");
        private static readonly int SpecialHash = Animator.StringToHash("Special");
        private static readonly int DeathHash = Animator.StringToHash("Death");
        private static readonly int StunHash = Animator.StringToHash("Stun");
        private static readonly int FreezeHash = Animator.StringToHash("Freeze");
        private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");

        private const float PositionTolerance = 0.3f;

        public bool IsAnimating => isAnimating;
        public bool IsDead => isDead;

        public void SetTargetPosition(Vector3 targetPosition)
        {
            currentTargetPosition = targetPosition;
        }

        private void Awake()
        {
            if (animator == null)
            {
                animator = GetComponent<Animator>();
            }

            if (navMeshAgent == null)
            {
                navMeshAgent = GetComponent<NavMeshAgent>();
            }

            if (effectController == null)
            {
                effectController = GetComponent<SkillEffectController>();
                if (effectController == null)
                {
                    effectController = gameObject.AddComponent<SkillEffectController>();
                }
            }

            spawnPosition = transform.position;
            spawnRotation = transform.rotation;
        }

        private void Start()
        {
            if (navMeshAgent != null)
            {
                navMeshAgent.speed = movementSpeed;
                navMeshAgent.enabled = false;
            }
        }

        public void Initialize(CombatantController combatantController)
        {
            combatant = combatantController;
            spawnPosition = transform.position;
            spawnRotation = transform.rotation;
            isDead = false;
            isAnimating = false;

            SetIdleState();
        }

        public void SetIdleState()
        {
            if (animator == null || isDead) return;

            animator.SetTrigger(IdleHash);
            isAnimating = false;
        }

        public IEnumerator PlayAttackAnimation(SkillData skill, Vector3? targetPosition = null, Action onAnimationComplete = null)
        {
            if (animator == null || isDead)
            {
                onAnimationComplete?.Invoke();
                yield break;
            }

            isAnimating = true;
            currentSkill = skill;
            currentTargetPosition = targetPosition ?? transform.position;

            if (skill.RangeType == SkillRangeType.Melee && targetPosition.HasValue)
            {
                yield return StartCoroutine(MoveToTarget(targetPosition.Value));
                yield return new WaitForSeconds(0.15f);
            }

            yield return StartCoroutine(ExecuteAttackAnimation(skill));

            if (skill.RangeType == SkillRangeType.Melee)
            {
                yield return new WaitForSeconds(0.2f);
                yield return StartCoroutine(ReturnToSpawnPosition());
            }

            currentSkill = null;
            isAnimating = false;
            onAnimationComplete?.Invoke();
        }

        public IEnumerator MoveToTargetCoroutine(Vector3 targetPosition)
        {
            isAnimating = true;
            yield return StartCoroutine(MoveToTarget(targetPosition));
        }

        public IEnumerator ExecuteAttackAnimationCoroutine(SkillData skill)
        {
            currentSkill = skill;
            
            if (effectController != null)
            {
                effectController.SetCurrentSkill(skill, currentTargetPosition);
            }
            
            yield return StartCoroutine(ExecuteAttackAnimation(skill));
            
            if (effectController != null)
            {
                effectController.ClearCurrentSkill();
            }
            
            currentSkill = null;
        }

        public IEnumerator ReturnToSpawnPositionCoroutine()
        {
            yield return StartCoroutine(ReturnToSpawnPosition());
            isAnimating = false;
        }

        private IEnumerator MoveToTarget(Vector3 targetPosition)
        {
            animator.SetBool(IsMovingHash, true);
            
            Vector3 attackPosition = targetPosition + (transform.position - targetPosition).normalized * attackDistance;
            
            if (navMeshAgent == null)
            {
                yield return StartCoroutine(MoveToPositionSimple(attackPosition));
                animator.SetBool(IsMovingHash, false);
                yield break;
            }

            navMeshAgent.enabled = true;
            navMeshAgent.SetDestination(attackPosition);

            while (navMeshAgent.enabled && navMeshAgent.pathPending)
            {
                yield return null;
            }

            while (navMeshAgent.enabled && navMeshAgent.remainingDistance > PositionTolerance)
            {
                yield return null;
            }

            navMeshAgent.ResetPath();
            navMeshAgent.enabled = false;
            
            animator.SetBool(IsMovingHash, false);
            yield return new WaitForSeconds(0.1f);
        }

        private IEnumerator ReturnToSpawnPosition()
        {
            animator.SetBool(IsMovingHash, true);
            
            if (navMeshAgent == null)
            {
                yield return StartCoroutine(MoveToPositionSimple(spawnPosition));
                transform.rotation = spawnRotation;
                animator.SetBool(IsMovingHash, false);
                yield return new WaitForSeconds(0.1f);
                yield break;
            }

            navMeshAgent.enabled = true;
            navMeshAgent.SetDestination(spawnPosition);

            while (navMeshAgent.enabled && navMeshAgent.pathPending)
            {
                yield return null;
            }

            while (navMeshAgent.enabled && navMeshAgent.remainingDistance > PositionTolerance)
            {
                yield return null;
            }

            navMeshAgent.ResetPath();
            navMeshAgent.enabled = false;
            
            transform.position = spawnPosition;
            transform.rotation = spawnRotation;
            
            animator.SetBool(IsMovingHash, false);
            yield return new WaitForSeconds(0.15f);
        }

        private IEnumerator MoveToPositionSimple(Vector3 targetPosition)
        {
            while (Vector3.Distance(transform.position, targetPosition) > PositionTolerance)
            {
                transform.position = Vector3.MoveTowards(transform.position, targetPosition, movementSpeed * Time.deltaTime);
                
                Vector3 direction = (targetPosition - transform.position).normalized;
                if (direction != Vector3.zero)
                {
                    transform.rotation = Quaternion.Slerp(
                        transform.rotation,
                        Quaternion.LookRotation(direction),
                        10f * Time.deltaTime
                    );
                }
                
                yield return null;
            }
        }

        private IEnumerator ExecuteAttackAnimation()
        {
            animator.SetTrigger(IdleHash);
            
            yield return new WaitForSeconds(0.1f);

            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            float animationLength = stateInfo.length;

            yield return new WaitForSeconds(animationLength);
        }

        private IEnumerator ExecuteAttackAnimation(SkillData skill)
        {
            int triggerHash = GetAnimationTriggerForSkill(skill);
            animator.SetTrigger(triggerHash);
            
            yield return new WaitForSeconds(0.1f);

            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            float animationLength = stateInfo.length;

            yield return new WaitForSeconds(animationLength);
        }

        private int GetAnimationTriggerForSkill(SkillData skill)
        {
            return skill.SkillType switch
            {
                SkillType.Basic => BasicHash,
                SkillType.Normal => NormalHash,
                SkillType.Special => SpecialHash,
                _ => BasicHash
            };
        }

        public IEnumerator PlayDeathAnimation(Action onAnimationComplete = null)
        {
            if (animator == null || isDead)
            {
                onAnimationComplete?.Invoke();
                yield break;
            }

            isDead = true;
            isAnimating = true;

            animator.SetTrigger(DeathHash);

            yield return new WaitForSeconds(0.1f);

            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            float animationLength = stateInfo.length;

            yield return new WaitForSeconds(animationLength);

            gameObject.SetActive(false);

            if (combatant != null)
            {
                combatant.HideHealthBar();
            }

            isAnimating = false;
            onAnimationComplete?.Invoke();
        }

        public void Revive()
        {
            isDead = false;
            gameObject.SetActive(true);
            SetIdleState();
        }

        public void UpdateStatusEffectAnimations()
        {
            if (animator == null || isDead || combatant == null) return;

            bool hasStun = combatant.Monster.HasStatusEffect(StatusEffectType.Stun);
            bool hasFreeze = combatant.Monster.HasStatusEffect(StatusEffectType.Freeze);

            animator.SetBool(StunHash, hasStun);
            animator.SetBool(FreezeHash, hasFreeze);

            if (hasFreeze)
            {
                animator.speed = 0f;
            }
            else
            {
                animator.speed = 1f;
            }
        }

        public void ResetSpawnPosition()
        {
            spawnPosition = transform.position;
            spawnRotation = transform.rotation;
        }

        public Vector3 GetSpawnPosition()
        {
            return spawnPosition;
        }

        private void OnDestroy()
        {
            if (navMeshAgent != null)
            {
                navMeshAgent.enabled = false;
            }
        }

        public void OnSkillEffectEvent()
        {
            if (currentSkill != null && effectController != null)
            {
                effectController.SpawnSkillEffect(currentSkill, currentTargetPosition);
            }
        }

        public void OnCastSoundEvent()
        {
            if (currentSkill != null && effectController != null)
            {
                effectController.PlayCastSound(currentSkill);
            }
        }

        public void OnImpactSoundEvent()
        {
            if (currentSkill != null && effectController != null)
            {
                effectController.PlayImpactSound(currentSkill);
            }
        }

        public void SetAnimationCompleteCallback(Action callback)
        {
            onAnimationComplete = callback;
        }

        public void StartAttackAnimationWithCallback(SkillData skill)
        {
            StartCoroutine(ExecuteAttackAnimationWithCallback(skill));
        }

        private IEnumerator ExecuteAttackAnimationWithCallback(SkillData skill)
        {
            currentSkill = skill;
            
            if (effectController != null)
            {
                effectController.SetCurrentSkill(skill, currentTargetPosition);
            }
            
            int triggerHash = GetAnimationTriggerForSkill(skill);
            animator.SetTrigger(triggerHash);
            
            yield return new WaitForSeconds(0.1f);

            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            float animationLength = stateInfo.length;

            yield return new WaitForSeconds(animationLength);
            
            if (effectController != null)
            {
                effectController.ClearCurrentSkill();
            }
            
            currentSkill = null;
            
            onAnimationComplete?.Invoke();
            onAnimationComplete = null;
        }
    }
}

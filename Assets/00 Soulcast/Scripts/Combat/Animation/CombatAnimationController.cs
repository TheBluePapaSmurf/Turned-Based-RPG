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
        [SerializeField] private float rotationSpeed = 10f;
        [SerializeField] private bool rotateToTargetForRangedAttacks = true;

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
        public CombatantController Combatant => combatant;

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
            else if (skill.RangeType == SkillRangeType.Ranged && targetPosition.HasValue && rotateToTargetForRangedAttacks)
            {
                yield return StartCoroutine(RotateTowardsTarget(targetPosition.Value));
            }

            yield return StartCoroutine(ExecuteAttackAnimation(skill));

            bool shouldReturnHere = !skill.RequiresQTE;
            
            Debug.Log($"[PlayAttackAnimation] Animation complete for {skill.SkillName}. RequiresQTE: {skill.RequiresQTE}, ShouldReturnHere: {shouldReturnHere}");
            
            if (shouldReturnHere)
            {
                if (skill.RangeType == SkillRangeType.Melee)
                {
                    yield return new WaitForSeconds(0.2f);
                    yield return StartCoroutine(ReturnToSpawnPosition());
                }
                else if (skill.RangeType == SkillRangeType.Ranged && rotateToTargetForRangedAttacks)
                {
                    yield return StartCoroutine(RotateToSpawnRotation());
                }
            }
            else
            {
                Debug.Log($"[PlayAttackAnimation] Skipping return-to-spawn, will be handled by CombatManager for QTE skill");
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

        public IEnumerator RotateTowardsTargetCoroutine(Vector3 targetPosition)
        {
            yield return StartCoroutine(RotateTowardsTarget(targetPosition));
        }

        public IEnumerator RotateBackToSpawnRotationCoroutine()
        {
            yield return StartCoroutine(RotateToSpawnRotation());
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
            Debug.Log($"[CombatAnimationController] ReturnToSpawnPosition START - Current pos: {transform.position}, Spawn pos: {spawnPosition}, TimeScale: {Time.timeScale:F3}");
            animator.SetBool(IsMovingHash, true);
            
            if (navMeshAgent == null)
            {
                Debug.Log($"[CombatAnimationController] No NavMeshAgent, using simple movement");
                yield return StartCoroutine(MoveToPositionSimple(spawnPosition));
                transform.rotation = spawnRotation;
                animator.SetBool(IsMovingHash, false);
                yield return new WaitForSeconds(0.1f);
                Debug.Log($"[CombatAnimationController] ReturnToSpawnPosition COMPLETE (simple)");
                yield break;
            }

            Debug.Log($"[CombatAnimationController] Using NavMeshAgent for return");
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
            Debug.Log($"[CombatAnimationController] ReturnToSpawnPosition COMPLETE (NavMeshAgent)");
        }

        private IEnumerator MoveToPositionSimple(Vector3 targetPosition)
        {
            Debug.Log($"[MoveToPositionSimple] START - Current pos: {transform.position}, Target: {targetPosition}, Distance: {Vector3.Distance(transform.position, targetPosition):F2}");
            
            float startTime = Time.time;
            float timeout = 10f;
            int frameCount = 0;
            
            while (Vector3.Distance(transform.position, targetPosition) > PositionTolerance)
            {
                if (Time.time - startTime > timeout)
                {
                    Debug.LogWarning($"[MoveToPositionSimple] TIMEOUT after {timeout}s! Forcing position. Frames: {frameCount}");
                    transform.position = targetPosition;
                    break;
                }
                
                frameCount++;
                if (frameCount % 30 == 0)
                {
                    Debug.Log($"[MoveToPositionSimple] Moving... Distance remaining: {Vector3.Distance(transform.position, targetPosition):F2}, TimeScale: {Time.timeScale:F3}, DeltaTime: {Time.deltaTime:F4}");
                }
                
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
            
            Debug.Log($"[MoveToPositionSimple] COMPLETE - Final distance: {Vector3.Distance(transform.position, targetPosition):F2}, Frames: {frameCount}");
        }

        private IEnumerator RotateTowardsTarget(Vector3 targetPosition)
        {
            Vector3 direction = (targetPosition - transform.position).normalized;
            direction.y = 0;

            if (direction == Vector3.zero)
            {
                yield break;
            }

            Quaternion targetRotation = Quaternion.LookRotation(direction);
            float rotationProgress = 0f;

            while (rotationProgress < 1f)
            {
                rotationProgress += Time.deltaTime * rotationSpeed;
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationProgress);
                yield return null;
            }

            transform.rotation = targetRotation;
        }

        private IEnumerator RotateToSpawnRotation()
        {
            float rotationProgress = 0f;

            while (rotationProgress < 1f)
            {
                rotationProgress += Time.deltaTime * rotationSpeed;
                transform.rotation = Quaternion.Slerp(transform.rotation, spawnRotation, rotationProgress);
                yield return null;
            }

            transform.rotation = spawnRotation;
        }

        private IEnumerator ExecuteAttackAnimation()
        {
            animator.SetTrigger(IdleHash);
            
            yield return null;

            while (!animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"))
            {
                yield return null;
            }

            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            float animationLength = stateInfo.length;

            while (animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1.0f)
            {
                yield return null;
            }

            yield return new WaitForSeconds(0.1f);
        }

        private IEnumerator ExecuteAttackAnimation(SkillData skill)
        {
            int triggerHash = GetAnimationTriggerForSkill(skill);
            animator.SetTrigger(triggerHash);
            
            yield return null;

            while (!animator.GetCurrentAnimatorStateInfo(0).IsName("Basic") && 
                   !animator.GetCurrentAnimatorStateInfo(0).IsName("Normal") && 
                   !animator.GetCurrentAnimatorStateInfo(0).IsName("Special"))
            {
                yield return null;
            }

            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            float animationLength = stateInfo.length;

            if (skill.RequiresQTE)
            {
                Debug.Log($"[ExecuteAttackAnimation] QTE skill detected - waiting for animation clip length: {animationLength}s");
                yield return new WaitForSeconds(animationLength + 0.1f);
            }
            else
            {
                while (animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1.0f)
                {
                    yield return null;
                }

                yield return new WaitForSeconds(0.1f);
            }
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
            
            yield return null;

            int safetyCounter = 0;
            while (!animator.GetCurrentAnimatorStateInfo(0).IsName("Basic") && 
                   !animator.GetCurrentAnimatorStateInfo(0).IsName("Normal") && 
                   !animator.GetCurrentAnimatorStateInfo(0).IsName("Special"))
            {
                if (safetyCounter++ > 300)
                {
                    Debug.LogError($"[CombatAnimation] Animation state timeout for skill '{skill.SkillName}' - State hash: {animator.GetCurrentAnimatorStateInfo(0).fullPathHash}");
                    break;
                }
                yield return null;
            }

            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            float animationLength = stateInfo.length;

            safetyCounter = 0;
            while (animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1.0f)
            {
                if (safetyCounter++ > 1000)
                {
                    Debug.LogError($"[CombatAnimation] Animation completion timeout for skill '{skill.SkillName}' - NormalizedTime: {animator.GetCurrentAnimatorStateInfo(0).normalizedTime:F2}");
                    break;
                }
                yield return null;
            }

            yield return new WaitForSeconds(0.1f);
            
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

using System;
using System.Collections;
using Soulcast.Combat.Core;
using Soulcast.Combat.Data;
using Soulcast.Combat.Effects;
using Soulcast.Combat.VFX;
using UnityEngine;
using Soulcast.Combat.Parry;

using UnityEngine.AI;

namespace Soulcast.Combat.Animation
{
    public class CombatAnimationController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Animator animator;
        [SerializeField] private NavMeshAgent navMeshAgent;
        [SerializeField] private SkillEffectController effectController;
        [SerializeField] private VFXAnimationEventReceiver vfxEventReceiver;

        [Header("Settings")]
        [SerializeField] private float movementSpeed = 5f;
        [SerializeField] private float attackDistance = 1.5f;
        [SerializeField] private float rotationSpeed = 15f;
        [SerializeField] private bool rotateToTargetForRangedAttacks = true;

        private CombatantController combatant;
        private Vector3 spawnPosition;
        private Quaternion spawnRotation;
        private bool isDead;
        private bool isAnimating;
        private CharacterController characterController;
        
        private SkillData currentSkill;
        private Vector3 currentTargetPosition;
        private Action onAnimationComplete;
        private bool qteAnimationComplete;

        private static readonly int IdleHash = Animator.StringToHash(GameStrings.AnimatorParameters.Idle);
        private static readonly int IsBasicAttackingHash = Animator.StringToHash(GameStrings.AnimatorParameters.IsBasicAttacking);
        private static readonly int IsNormalAttackingHash = Animator.StringToHash(GameStrings.AnimatorParameters.IsNormalAttacking);
        private static readonly int IsSpecialAttackingHash = Animator.StringToHash(GameStrings.AnimatorParameters.IsSpecialAttacking);
        private static readonly int DeathHash = Animator.StringToHash(GameStrings.AnimatorParameters.Death);
        private static readonly int StunHash = Animator.StringToHash(GameStrings.AnimatorParameters.Stun);
        private static readonly int FreezeHash = Animator.StringToHash(GameStrings.AnimatorParameters.Freeze);
        private static readonly int IsMovingHash = Animator.StringToHash(GameStrings.AnimatorParameters.IsMoving);
        private static readonly int HitHash = Animator.StringToHash(GameStrings.AnimatorParameters.Hit);
        private static readonly int ParriedHash = Animator.StringToHash(GameStrings.AnimatorParameters.Parried);

        private const float PositionTolerance = 0.3f;

        private bool isParryPerfect;

        public bool IsAnimating => isAnimating;
        public bool IsDead => isDead;
        public CombatantController Combatant => combatant;

        public void NotifyQTEAnimationComplete()
        {
            qteAnimationComplete = true;
            Debug.Log($"[CombatAnimationController] QTE animation completion notification received");
        }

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

            characterController = GetComponent<CharacterController>();

            if (effectController == null)
            {
                effectController = GetComponent<SkillEffectController>();
                if (effectController == null)
                {
                    Debug.LogWarning($"[CombatAnimationController] SkillEffectController is not assigned on {gameObject.name}.");
                }
            }

            if (vfxEventReceiver == null)
            {
                vfxEventReceiver = GetComponent<VFXAnimationEventReceiver>();
                if (vfxEventReceiver == null)
                {
                    Debug.LogWarning($"[CombatAnimationController] VFXAnimationEventReceiver is not assigned on {gameObject.name}.");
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

        private void OnEnable()
        {
            CombatEvents.OnDamageTaken += HandleDamageTaken;
            CombatEvents.OnParryResolved += HandleParryResolved;
        }

        private void OnDisable()
        {
            CombatEvents.OnDamageTaken -= HandleDamageTaken;
            CombatEvents.OnParryResolved -= HandleParryResolved;
        }

        private void HandleDamageTaken(CombatantController target, int damage)
        {
            if (target == combatant && animator != null && !isDead)
            {
                // If the damage was 0 because of a perfect parry, don't trigger Hit
                if (isParryPerfect)
                {
                    isParryPerfect = false; // Reset for next hit
                    return;
                }
                
                animator.SetTrigger(HitHash);
            }
        }

        private void HandleParryResolved(CombatantController target, SkillData skill, ParryResult result)
        {
            // Only play parry animation if THIS combatant parried successfully (Perfect)
            if (target == combatant && result == ParryResult.Perfect && animator != null && !isDead)
            {
                isParryPerfect = true;
                animator.SetTrigger(ParriedHash);
            }
            else if (target == combatant)
            {
                isParryPerfect = false;
            }
        }

        public void Initialize(CombatantController combatantController)
        {
            combatant = combatantController;
            spawnPosition = transform.position;
            spawnRotation = transform.rotation;
            isDead = false;
            isAnimating = false;

            if (navMeshAgent != null)
            {
                navMeshAgent.enabled = false;
            }

            // Initialize VFX Event Receiver with the combatant
            if (vfxEventReceiver != null)
            {
                vfxEventReceiver.Initialize(combatant);
                Debug.Log($"[CombatAnimationController] VFXAnimationEventReceiver initialized with caster: {combatant.Name}");
            }
            else
            {
                Debug.LogWarning($"[CombatAnimationController] VFXAnimationEventReceiver is null for {combatant.Name}!");
            }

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

            // Set current skill on VFX Event Receiver
            if (vfxEventReceiver != null)
            {
                vfxEventReceiver.SetCurrentSkill(skill);
            }

            if (skill.RangeType == SkillRangeType.Melee && targetPosition.HasValue)
            {
                yield return StartCoroutine(MoveToTarget(targetPosition.Value));
                yield return new WaitForSeconds(0.05f);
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
                    yield return new WaitForSeconds(0.1f);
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

            if (vfxEventReceiver != null)
            {
                vfxEventReceiver.SetCurrentSkill(skill);
            }
            
            yield return StartCoroutine(ExecuteAttackAnimation(skill));
            
            if (effectController != null)
            {
                effectController.ClearCurrentSkill();
            }

            if (vfxEventReceiver != null)
            {
                vfxEventReceiver.SetCurrentSkill(null);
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
            
            yield return StartCoroutine(MoveToPositionSimple(attackPosition));
            animator.SetBool(IsMovingHash, false);
        }

        private IEnumerator ReturnToSpawnPosition()
        {
            Debug.Log($"[CombatAnimationController] ReturnToSpawnPosition START - Current pos: {transform.position}, Spawn pos: {spawnPosition}, TimeScale: {Time.timeScale:F3}");
            animator.SetBool(IsMovingHash, true);
            
            yield return StartCoroutine(MoveToPositionSimple(spawnPosition));
            
            transform.rotation = spawnRotation;
            animator.SetBool(IsMovingHash, false);
            yield return new WaitForSeconds(0.05f);
            
            Debug.Log($"[CombatAnimationController] ReturnToSpawnPosition COMPLETE - Final pos: {transform.position}");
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
                    if (characterController != null)
                    {
                        characterController.enabled = false;
                        transform.position = targetPosition;
                        characterController.enabled = true;
                    }
                    else
                    {
                        transform.position = targetPosition;
                    }
                    break;
                }
                
                frameCount++;
                if (frameCount % 30 == 0)
                {
                    Debug.Log($"[MoveToPositionSimple] Moving... Distance remaining: {Vector3.Distance(transform.position, targetPosition):F2}, TimeScale: {Time.timeScale:F3}, DeltaTime: {Time.deltaTime:F4}");
                }
                
                Vector3 direction = (targetPosition - transform.position).normalized;
                float moveDistance = movementSpeed * Time.deltaTime;
                
                if (characterController != null && characterController.enabled)
                {
                    characterController.Move(direction * moveDistance);
                }
                else
                {
                    transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveDistance);
                }
                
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
        }

        private IEnumerator ExecuteAttackAnimation(SkillData skill)
        {
            qteAnimationComplete = false;
            
            int attackBoolHash = GetAnimationBoolHashForSkill(skill);
            animator.SetBool(attackBoolHash, true);
            if (ShouldUseTimedBeamVFXFallback(skill))
            {
                StartCoroutine(SpawnBeamVFXFallback(skill));
            }
            
            Debug.Log($"[ExecuteAttackAnimation] START - Skill: {skill.SkillName}, RequiresQTE: {skill.RequiresQTE}, SkillType: {skill.SkillType}, Bool set to true");
            
            yield return null;
            
            if (skill.RequiresQTE)
            {
                float maxQteTimeout = 5f;
                float elapsedTime = 0f;
                
                Debug.Log($"[ExecuteAttackAnimation] QTE skill - waiting for QTE_COMPLETE event OR bool reset (max {maxQteTimeout}s)");
                
                while (!qteAnimationComplete && animator.GetBool(attackBoolHash) && elapsedTime < maxQteTimeout)
                {
                    elapsedTime += Time.deltaTime;
                    yield return null;
                }
                
                if (elapsedTime >= maxQteTimeout)
                {
                    Debug.LogWarning($"[ExecuteAttackAnimation] QTE animation timeout! Elapsed: {elapsedTime:F2}s. QTE complete: {qteAnimationComplete}, Bool: {animator.GetBool(attackBoolHash)}");
                }
                else
                {
                    string completionMethod = qteAnimationComplete ? "QTE event" : "Bool reset";
                    Debug.Log($"[ExecuteAttackAnimation] QTE animation complete via {completionMethod} - Elapsed: {elapsedTime:F2}s");
                }
            }
            else
            {
                float timeout = 5f;
                float elapsedTime = 0f;
                
                Debug.Log($"[ExecuteAttackAnimation] Non-QTE skill - waiting for attack bool to become false (timeout: {timeout}s)");

                while (animator.GetBool(attackBoolHash) && elapsedTime < timeout)
                {
                    elapsedTime += Time.deltaTime;
                    yield return null;
                }

                if (elapsedTime >= timeout)
                {
                    Debug.LogWarning($"[ExecuteAttackAnimation] Animation timeout for skill: {skill.SkillName}. Elapsed: {elapsedTime:F2}s. Bool still true: {animator.GetBool(attackBoolHash)}");
                }
                else
                {
                    Debug.Log($"[ExecuteAttackAnimation] Animation complete - Elapsed: {elapsedTime:F2}s");
                }
            }
            
            animator.SetBool(attackBoolHash, false);
            
            Debug.Log($"[ExecuteAttackAnimation] COMPLETE - Skill: {skill.SkillName}, Bool reset to false");
        }

        private bool ShouldUseTimedBeamVFXFallback(SkillData skill)
        {
            if (skill == null || vfxEventReceiver == null)
                return false;

            ElementType casterElement = combatant?.Monster != null
                ? combatant.Monster.Element
                : ElementType.Neutral;

            VFXConfigurationData vfxConfig = skill.GetVFXConfiguration(casterElement);
            return vfxConfig?.Configuration != null && vfxConfig.Configuration.vfxType == VFXType.Beam;
        }

        private IEnumerator SpawnBeamVFXFallback(SkillData skill)
        {
            yield return new WaitForSeconds(0.15f);

            if (currentSkill == skill && vfxEventReceiver != null)
            {
                vfxEventReceiver.SpawnCurrentSkillVFXIfNeeded();
            }
        }

        private int GetAnimationBoolHashForSkill(SkillData skill)
        {
            return skill.SkillType switch
            {
                SkillType.Basic => IsBasicAttackingHash,
                SkillType.Normal => IsNormalAttackingHash,
                SkillType.Special => IsSpecialAttackingHash,
                _ => IsBasicAttackingHash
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

            animator.speed = 1f;
            
            animator.SetBool(FreezeHash, false);
            animator.SetBool(StunHash, false);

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

            // Ensure SKILL_HIT animation events know which skill is active
            if (vfxEventReceiver != null)
            {
                vfxEventReceiver.SetCurrentSkill(skill);
            }
            
            int attackBoolHash = GetAnimationBoolHashForSkill(skill);
            animator.SetBool(attackBoolHash, true);
            
            yield return null;

            int safetyCounter = 0;
            while (animator.GetBool(attackBoolHash))
            {
                if (safetyCounter++ > 1000)
                {
                    Debug.LogError($"[CombatAnimation] Animation timeout for skill '{skill.SkillName}' - Bool still true after 1000 frames");
                    break;
                }
                yield return null;
            }

            animator.SetBool(attackBoolHash, false);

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

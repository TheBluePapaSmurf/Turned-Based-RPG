using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;
using Soulcast.Combat.Managers;
using Soulcast.Combat.Monsters;
using Soulcast.Combat.Core;

namespace Soulcast.Enemy
{
    [RequireComponent(typeof(NavMeshAgent))]
    [RequireComponent(typeof(EnemyFieldOfView))]
    [RequireComponent(typeof(EnemyPatrolBehaviour))]
    public class EnemyChaseController : MonoBehaviour
    {
        [Header("Chase Settings")]
        [SerializeField] private float chaseSpeed = 4f;
        [SerializeField] private float chaseStopDistance = 1.5f;
        [SerializeField] private float loseTargetTime = 3f;
        [SerializeField] private float updatePathInterval = 0.25f;
        
        [Header("Attack Settings")]
        [SerializeField] private float attackDistance = 2f;
        [SerializeField] private float attackCooldown = 1.5f;
        [SerializeField] private EnemyWeaponCollision weaponCollision;
        
        [Header("Animation Settings")]
        [SerializeField] private Animator animator;
        [SerializeField] private bool useAnimations = true;
        [SerializeField] private bool debugMode = true;
        
        private NavMeshAgent navMeshAgent;
        private EnemyFieldOfView fieldOfView;
        private EnemyPatrolBehaviour patrolBehaviour;
        
        private Transform currentTarget;
        private float timeSinceLastSeen;
        private float lastPathUpdateTime;
        private float lastAttackTime;
        private bool isChasing;
        private bool isAttacking;
        
        private static readonly int SpeedHash = Animator.StringToHash("Speed");
        private static readonly int AttackTriggerHash = Animator.StringToHash("Attack");

        public bool IsChasing => isChasing;
        public Transform CurrentTarget => currentTarget;

        private void Awake()
        {
            navMeshAgent = GetComponent<NavMeshAgent>();
            fieldOfView = GetComponent<EnemyFieldOfView>();
            patrolBehaviour = GetComponent<EnemyPatrolBehaviour>();
            
            if (animator == null)
            {
                animator = GetComponent<Animator>();
            }
            
            if (weaponCollision == null)
            {
                weaponCollision = GetComponentInChildren<EnemyWeaponCollision>();
            }
        }

        private void Update()
        {
            HandleTargetDetection();
            
            if (isChasing)
            {
                ChaseTarget();
            }
            
            UpdateAnimations();
        }

        private void HandleTargetDetection()
        {
            if (fieldOfView.HasDetectedTarget)
            {
                if (!isChasing)
                {
                    StartChasing(fieldOfView.DetectedTarget);
                }
                
                currentTarget = fieldOfView.DetectedTarget;
                timeSinceLastSeen = 0f;
            }
            else if (isChasing)
            {
                timeSinceLastSeen += Time.deltaTime;
                
                if (timeSinceLastSeen >= loseTargetTime)
                {
                    StopChasing();
                }
            }
        }

        private void ChaseTarget()
        {
            if (currentTarget == null)
            {
                StopChasing();
                return;
            }

            float distanceToTarget = Vector3.Distance(transform.position, currentTarget.position);

            if (distanceToTarget <= attackDistance)
            {
                navMeshAgent.isStopped = true;
                navMeshAgent.velocity = Vector3.zero;
                
                RotateTowardsTarget();
                TryAttack();
                return;
            }

            if (distanceToTarget <= chaseStopDistance)
            {
                navMeshAgent.isStopped = true;
                navMeshAgent.velocity = Vector3.zero;
                RotateTowardsTarget();
                return;
            }

            if (navMeshAgent.isStopped)
            {
                navMeshAgent.isStopped = false;
            }

            if (Time.time - lastPathUpdateTime >= updatePathInterval)
            {
                navMeshAgent.SetDestination(currentTarget.position);
                lastPathUpdateTime = Time.time;
            }
        }

        private void RotateTowardsTarget()
        {
            if (currentTarget == null)
                return;

            Vector3 directionToTarget = (currentTarget.position - transform.position);
            directionToTarget.y = 0f;

            if (directionToTarget.sqrMagnitude > 0.01f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(directionToTarget);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 10f);
            }
        }

        private void TryAttack()
        {
            if (isAttacking)
                return;

            if (Time.time - lastAttackTime < attackCooldown)
                return;

            PerformAttack();
        }

        private void PerformAttack()
        {
            isAttacking = true;
            lastAttackTime = Time.time;

            if (useAnimations && animator != null)
            {
                animator.SetTrigger(AttackTriggerHash);
            }
        }

        public void OnAttackAnimationComplete()
        {
            isAttacking = false;
            
            if (weaponCollision != null)
            {
                weaponCollision.DeactivateWeapon();
            }
            
            if (debugMode)
            {
                Debug.Log("[EnemyChaseController] Attack animation complete - ready for next attack");
            }
        }

        public void OnWeaponSwingStart()
        {
            if (weaponCollision != null)
            {
                weaponCollision.ActivateWeapon();
            }
            
            if (debugMode)
            {
                Debug.Log("[EnemyChaseController] Weapon swing started - collision detection active");
            }
        }

        public void OnWeaponHitTarget(GameObject target)
        {
            if (debugMode)
            {
                Debug.Log($"<color=green>[COMBAT SEQUENCE]</color> Enemy hit target: {target.name} - Starting combat sequence!");
            }
            
            StartCombatWithPlayer();
        }
        
        private void StartCombatWithPlayer()
        {
            EnemyTeamManager enemyTeamManager = GetComponent<EnemyTeamManager>();
            
            if (enemyTeamManager == null)
            {
                Debug.LogError("[EnemyChaseController] Geen EnemyTeamManager gevonden op deze enemy!");
                return;
            }
            
            if (PlayerTeamManager.Instance == null)
            {
                Debug.LogError("[EnemyChaseController] PlayerTeamManager instance niet gevonden!");
                return;
            }
            
            List<MonsterInstance> playerTeam = PlayerTeamManager.Instance.GetActiveTeam();
            
            if (playerTeam == null || playerTeam.Count == 0)
            {
                Debug.LogError("[EnemyChaseController] Player heeft geen actief team!");
                return;
            }
            
            List<MonsterInstance> enemyMonsters = enemyTeamManager.GetTeam();
            
            if (enemyMonsters == null || enemyMonsters.Count == 0)
            {
                Debug.LogError("[EnemyChaseController] Enemy heeft geen team!");
                return;
            }
            
            string enemyId = GetComponent<Soulcast.Core.UniqueIdentifier>()?.UniqueId;
            
            Debug.Log($"<color=red>[COMBAT START]</color> Enemy ({enemyMonsters.Count} monsters) vs Player ({playerTeam.Count} monsters)");
            
            CombatTransitionManager.Instance.InitiateCombat(
                playerTeam,
                enemyMonsters,
                enemyTeamManager.Rewards,
                enemyId,
                enemyTeamManager.IsBossBattle,
                enemyTeamManager.BossMonsterIndex
            );
        }

        private void StartChasing(Transform target)
        {
            isChasing = true;
            currentTarget = target;
            timeSinceLastSeen = 0f;
            lastPathUpdateTime = 0f;
            isAttacking = false;
            
            navMeshAgent.speed = chaseSpeed;
            navMeshAgent.stoppingDistance = chaseStopDistance;
            navMeshAgent.isStopped = false;
            
            patrolBehaviour.StopPatrolling();
        }

        private void StopChasing()
        {
            isChasing = false;
            currentTarget = null;
            timeSinceLastSeen = 0f;
            isAttacking = false;
            
            navMeshAgent.isStopped = true;
            navMeshAgent.velocity = Vector3.zero;
            
            patrolBehaviour.ReturnToPatrol();
        }

        private void UpdateAnimations()
        {
            if (!useAnimations || animator == null)
                return;

            float currentSpeed = 0f;
            
            if (isChasing)
            {
                currentSpeed = navMeshAgent.velocity.magnitude;
            }
            else if (patrolBehaviour.IsPatrolling)
            {
                currentSpeed = patrolBehaviour.CurrentSpeed;
            }

            animator.SetFloat(SpeedHash, currentSpeed);
        }

        private void OnDrawGizmos()
        {
            if (isChasing && currentTarget != null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawLine(transform.position + Vector3.up, currentTarget.position + Vector3.up);
                
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(transform.position, chaseStopDistance);
                
                Gizmos.color = Color.magenta;
                Gizmos.DrawWireSphere(transform.position, attackDistance);
            }
        }
    }
}

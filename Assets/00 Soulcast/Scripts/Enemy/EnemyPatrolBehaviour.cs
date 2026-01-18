using UnityEngine;
using UnityEngine.AI;

namespace Soulcast.Enemy
{
    [RequireComponent(typeof(NavMeshAgent))]
    public class EnemyPatrolBehaviour : MonoBehaviour
    {
        [Header("Patrol Settings")]
        [SerializeField] private LinearPathBehaviour pathBehaviour;
        [SerializeField] private float patrolSpeed = 2f;
        [SerializeField] private float waypointReachedDistance = 0.5f;
        [SerializeField] private float waitTimeAtWaypoint = 1f;
        
        [Header("Return to Patrol")]
        [SerializeField] private float returnToPatrolSpeed = 3f;
        
        private NavMeshAgent navMeshAgent;
        private Transform currentWaypoint;
        private float waitTimer;
        private bool isWaiting;
        private bool isPatrolling = true;
        private bool isReturningToPath;

        public bool IsPatrolling => isPatrolling;
        public float CurrentSpeed => navMeshAgent != null ? navMeshAgent.velocity.magnitude : 0f;

        private void Awake()
        {
            navMeshAgent = GetComponent<NavMeshAgent>();
        }

        private void Start()
        {
            if (pathBehaviour != null && pathBehaviour.transform.childCount > 0)
            {
                currentWaypoint = pathBehaviour.GetClosestPoint(transform.position);
                SetupNavMeshForPatrol();
            }
        }

        private void Update()
        {
            if (!isPatrolling || pathBehaviour == null || currentWaypoint == null)
                return;

            if (isWaiting)
            {
                HandleWaiting();
            }
            else if (isReturningToPath)
            {
                HandleReturningToPath();
            }
            else
            {
                MoveTowardsWaypoint();
            }
        }

        private void MoveTowardsWaypoint()
        {
            if (navMeshAgent.isStopped)
            {
                navMeshAgent.isStopped = false;
            }

            float distanceToWaypoint = Vector3.Distance(transform.position, currentWaypoint.position);

            if (distanceToWaypoint <= waypointReachedDistance)
            {
                OnWaypointReached();
                return;
            }

            if (!navMeshAgent.pathPending && navMeshAgent.remainingDistance <= navMeshAgent.stoppingDistance)
            {
                navMeshAgent.SetDestination(currentWaypoint.position);
            }
        }

        private void HandleReturningToPath()
        {
            float distanceToWaypoint = Vector3.Distance(transform.position, currentWaypoint.position);

            if (distanceToWaypoint <= waypointReachedDistance * 2f)
            {
                isReturningToPath = false;
                SetupNavMeshForPatrol();
                navMeshAgent.SetDestination(currentWaypoint.position);
            }
        }

        private void SetupNavMeshForPatrol()
        {
            navMeshAgent.speed = patrolSpeed;
            navMeshAgent.stoppingDistance = waypointReachedDistance;
            navMeshAgent.isStopped = false;
        }

        private void OnWaypointReached()
        {
            navMeshAgent.isStopped = true;
            navMeshAgent.velocity = Vector3.zero;
            
            currentWaypoint = pathBehaviour.GetNextPoint(currentWaypoint);
            
            if (waitTimeAtWaypoint > 0f)
            {
                isWaiting = true;
                waitTimer = 0f;
            }
            else
            {
                navMeshAgent.SetDestination(currentWaypoint.position);
                navMeshAgent.isStopped = false;
            }
        }

        private void HandleWaiting()
        {
            waitTimer += Time.deltaTime;
            
            if (waitTimer >= waitTimeAtWaypoint)
            {
                isWaiting = false;
                navMeshAgent.SetDestination(currentWaypoint.position);
                navMeshAgent.isStopped = false;
            }
        }

        public void StartPatrolling()
        {
            isPatrolling = true;
            
            if (currentWaypoint == null && pathBehaviour != null)
            {
                currentWaypoint = pathBehaviour.GetClosestPoint(transform.position);
            }
            
            SetupNavMeshForPatrol();
        }

        public void StopPatrolling()
        {
            isPatrolling = false;
            isWaiting = false;
            isReturningToPath = false;
        }

        public void ReturnToPatrol()
        {
            if (pathBehaviour != null)
            {
                currentWaypoint = pathBehaviour.GetClosestPoint(transform.position);
                isPatrolling = true;
                isReturningToPath = true;
                isWaiting = false;
                
                navMeshAgent.speed = returnToPatrolSpeed;
                navMeshAgent.stoppingDistance = waypointReachedDistance * 2f;
                navMeshAgent.isStopped = false;
                navMeshAgent.SetDestination(currentWaypoint.position);
            }
        }
    }
}

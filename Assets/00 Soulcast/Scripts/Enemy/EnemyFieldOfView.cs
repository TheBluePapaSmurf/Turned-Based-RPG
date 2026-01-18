using UnityEngine;

namespace Soulcast.Enemy
{
    public class EnemyFieldOfView : MonoBehaviour
    {
        [Header("Field of View Settings")]
        [SerializeField] private float viewRadius = 10f;
        [SerializeField] private float viewAngle = 90f;
        [SerializeField] private float viewHeight = 2f;
        
        [Header("Detection Settings")]
        [SerializeField] private LayerMask targetMask;
        [SerializeField] private LayerMask obstacleMask;
        [SerializeField] private float detectionDelay = 0.2f;
        
        [Header("Gizmos Settings")]
        [SerializeField] private bool showGizmos = true;
        [SerializeField] private Color gizmosColor = Color.red;
        [SerializeField] private Color detectedColor = Color.green;
        
        private Transform detectedTarget;
        private float lastDetectionCheck;

        public Transform DetectedTarget => detectedTarget;
        public bool HasDetectedTarget => detectedTarget != null;
        public float ViewRadius => viewRadius;

        private void Update()
        {
            if (Time.time - lastDetectionCheck >= detectionDelay)
            {
                lastDetectionCheck = Time.time;
                PerformFieldOfViewCheck();
            }
        }

        private void PerformFieldOfViewCheck()
        {
            detectedTarget = null;
            
            Collider[] targetsInViewRadius = Physics.OverlapSphere(transform.position, viewRadius, targetMask);

            foreach (Collider target in targetsInViewRadius)
            {
                Vector3 directionToTarget = (target.transform.position - transform.position).normalized;
                
                float angleToTarget = Vector3.Angle(transform.forward, directionToTarget);
                
                if (angleToTarget < viewAngle / 2f)
                {
                    float distanceToTarget = Vector3.Distance(transform.position, target.transform.position);
                    
                    Vector3 rayStartPosition = transform.position + Vector3.up * 0.5f;
                    Vector3 targetPosition = target.transform.position + Vector3.up * 0.5f;
                    
                    if (!Physics.Raycast(rayStartPosition, (targetPosition - rayStartPosition).normalized, distanceToTarget, obstacleMask))
                    {
                        detectedTarget = target.transform;
                        return;
                    }
                }
            }
        }

        public Vector3 DirectionFromAngle(float angleInDegrees, bool angleIsGlobal)
        {
            if (!angleIsGlobal)
            {
                angleInDegrees += transform.eulerAngles.y;
            }
            
            return new Vector3(Mathf.Sin(angleInDegrees * Mathf.Deg2Rad), 0, Mathf.Cos(angleInDegrees * Mathf.Deg2Rad));
        }

        private void OnDrawGizmos()
        {
            if (!showGizmos)
                return;

            Vector3 startPosition = transform.position + Vector3.up * 0.1f;
            
            Gizmos.color = HasDetectedTarget ? detectedColor : gizmosColor;
            Gizmos.DrawWireSphere(startPosition, viewRadius);

            Vector3 viewAngleLeft = DirectionFromAngle(-viewAngle / 2f, false);
            Vector3 viewAngleRight = DirectionFromAngle(viewAngle / 2f, false);

            Gizmos.DrawLine(startPosition, startPosition + viewAngleLeft * viewRadius);
            Gizmos.DrawLine(startPosition, startPosition + viewAngleRight * viewRadius);

            if (HasDetectedTarget)
            {
                Gizmos.color = detectedColor;
                Gizmos.DrawLine(startPosition, detectedTarget.position + Vector3.up * 0.5f);
            }
        }
    }
}

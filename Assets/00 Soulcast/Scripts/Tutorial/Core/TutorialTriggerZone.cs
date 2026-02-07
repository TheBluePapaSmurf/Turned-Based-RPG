using UnityEngine;

namespace Soulcast.Tutorial
{
    [RequireComponent(typeof(Collider))]
    public class TutorialTriggerZone : MonoBehaviour
    {
        [Header("Zone Settings")]
        [SerializeField] private string zoneId;
        [SerializeField] private TutorialTriggerType triggerType = TutorialTriggerType.OnEnterZone;
        [SerializeField] private string playerTag = "Player";
        
        [Header("Trigger Once")]
        [SerializeField] private bool triggerOnce = true;
        private bool hasTriggered;
        
        [Header("Debug")]
        [SerializeField] private bool showDebugLogs = true;
        [SerializeField] private bool visualizeZone = true;
        
        private Collider triggerCollider;
        
        private void Awake()
        {
            triggerCollider = GetComponent<Collider>();
            
            if (triggerCollider != null)
            {
                triggerCollider.isTrigger = true;
            }
            
            if (string.IsNullOrEmpty(zoneId))
            {
                zoneId = gameObject.name;
            }
        }
        
        private void OnTriggerEnter(Collider other)
        {
            if (!enabled || (triggerOnce && hasTriggered))
                return;
            
            if (!other.CompareTag(playerTag))
                return;
            
            if (triggerType == TutorialTriggerType.OnEnterZone)
            {
                TriggerTutorial();
            }
        }
        
        private void OnTriggerExit(Collider other)
        {
            if (!enabled || (triggerOnce && hasTriggered))
                return;
            
            if (!other.CompareTag(playerTag))
                return;
            
            if (triggerType == TutorialTriggerType.OnLeaveZone)
            {
                TriggerTutorial();
            }
        }
        
        private void TriggerTutorial()
        {
            if (TutorialManager.Instance == null)
            {
                LogDebug("TutorialManager niet gevonden!");
                return;
            }
            
            LogDebug($"Zone trigger: {zoneId} ({triggerType})");
            
            TutorialManager.Instance.TriggerStepByType(triggerType, zoneId);
            
            if (triggerOnce)
            {
                hasTriggered = true;
            }
        }
        
        public void ResetTrigger()
        {
            hasTriggered = false;
        }
        
        private void OnDrawGizmos()
        {
            if (!visualizeZone)
                return;
            
            Collider col = GetComponent<Collider>();
            if (col == null)
                return;
            
            Color gizmoColor = hasTriggered ? Color.gray : Color.yellow;
            gizmoColor.a = 0.3f;
            Gizmos.color = gizmoColor;
            
            if (col is BoxCollider boxCollider)
            {
                Matrix4x4 oldMatrix = Gizmos.matrix;
                Gizmos.matrix = transform.localToWorldMatrix;
                Gizmos.DrawCube(boxCollider.center, boxCollider.size);
                Gizmos.matrix = oldMatrix;
            }
            else if (col is SphereCollider sphereCollider)
            {
                Gizmos.DrawSphere(transform.position + sphereCollider.center, sphereCollider.radius * transform.lossyScale.x);
            }
        }
        
        private void LogDebug(string message)
        {
            if (showDebugLogs)
            {
                Debug.Log($"[TutorialTriggerZone:{zoneId}] {message}");
            }
        }
    }
}

using UnityEngine;

namespace Soulcast.Tutorial
{
    public class TutorialPlayerSpawnTrigger : MonoBehaviour
    {
        [Header("Trigger Settings")]
        [SerializeField] private bool triggerOnStart = true;
        [SerializeField] private float triggerDelay = 1f;
        [SerializeField] private bool showDebugLogs = false;
        
        private bool hasTriggered = false;
        
        private void Start()
        {
            if (triggerOnStart && !hasTriggered)
            {
                Invoke(nameof(TriggerTutorial), triggerDelay);
            }
        }
        
        private void TriggerTutorial()
        {
            if (hasTriggered)
                return;
                
            if (TutorialManager.Instance == null)
            {
                if (showDebugLogs)
                    Debug.LogWarning("[TutorialPlayerSpawnTrigger] TutorialManager niet gevonden!");
                return;
            }
            
            hasTriggered = true;
            
            if (showDebugLogs)
                Debug.Log("[TutorialPlayerSpawnTrigger] Player spawn tutorial trigger geactiveerd.");
            
            TutorialManager.Instance.TriggerStepByType(TutorialTriggerType.OnPlayerSpawn);
        }
        
        public void ManualTrigger()
        {
            TriggerTutorial();
        }
        
        public void ResetTrigger()
        {
            hasTriggered = false;
        }
    }
}

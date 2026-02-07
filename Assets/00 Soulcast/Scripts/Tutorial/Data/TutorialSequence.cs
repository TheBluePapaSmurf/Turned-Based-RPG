using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Soulcast.Tutorial
{
    [CreateAssetMenu(fileName = "New Tutorial Sequence", menuName = "Tutorial System/Tutorial Sequence")]
    public class TutorialSequence : ScriptableObject
    {
        [Header("Tutorial Info")]
        public string tutorialId;
        public string tutorialName;
        
        [Header("Steps")]
        public List<TutorialStepData> steps = new List<TutorialStepData>();
        
        public TutorialStepData GetStepById(string stepId)
        {
            return steps.FirstOrDefault(s => s.stepId == stepId);
        }
        
        public TutorialStepData GetNextStep(TutorialProgressData progressData)
        {
            foreach (var step in steps.OrderBy(s => s.stepOrder))
            {
                if (!progressData.completedSteps.Contains(step.stepId))
                {
                    return step;
                }
            }
            
            return null;
        }
        
        public TutorialStepData GetNextStepByTrigger(TutorialTriggerType triggerType, TutorialProgressData progressData, string zoneId = "")
        {
            foreach (var step in steps.OrderBy(s => s.stepOrder))
            {
                if (progressData.completedSteps.Contains(step.stepId))
                    continue;
                
                if (step.triggerType != triggerType)
                    continue;
                
                if (triggerType == TutorialTriggerType.OnEnterZone || triggerType == TutorialTriggerType.OnLeaveZone)
                {
                    if (!string.IsNullOrEmpty(zoneId) && step.stepId != zoneId)
                        continue;
                }
                
                return step;
            }
            
            return null;
        }
        
        public bool AreAllStepsCompleted(TutorialProgressData progressData)
        {
            return steps.All(s => progressData.completedSteps.Contains(s.stepId));
        }
        
        public int GetCompletedStepCount(TutorialProgressData progressData)
        {
            return progressData.completedSteps.Count;
        }
        
        public int GetTotalStepCount()
        {
            return steps.Count;
        }
    }
}

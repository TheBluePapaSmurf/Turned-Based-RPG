using System;
using System.Collections.Generic;
using UnityEngine;

namespace Soulcast.Tutorial
{
    [Serializable]
    public class TutorialStepData
    {
        [Header("Step Info")]
        public string stepId;
        public string stepName;
        public int stepOrder;
        
        [Header("Trigger Settings")]
        public TutorialTriggerType triggerType;
        public float triggerDelay;
        
        [Header("Dialogue")]
        public DialogueSystem.Dialogue dialogue;
        public bool dialogueRequired;
        
        [Header("UI Highlight")]
        public List<TutorialUIHighlight> uiHighlights = new List<TutorialUIHighlight>();
        
        [Header("Completion Conditions")]
        public List<TutorialCondition> completionConditions = new List<TutorialCondition>();
        public bool requireAllConditions = true;
        public float conditionCheckInterval = 0.5f;
        
        [Header("Next Step")]
        public string nextStepId;
        public bool autoProgressToNext;
    }
    
    [Serializable]
    public enum TutorialTriggerType
    {
        OnPlayerSpawn,
        OnEnterZone,
        OnLeaveZone,
        OnPreviousStepComplete,
        Manual
    }
    
    [Serializable]
    public class TutorialUIHighlight
    {
        public string uiElementPath;
        public TutorialHighlightType highlightType;
        public Vector2 arrowOffset = new Vector2(50, 50);
        public string customText;
        public bool pulseEffect = true;
        public bool disableAfterClick;
    }
    
    [Serializable]
    public enum TutorialHighlightType
    {
        Arrow,
        Outline,
        Pulse,
        ArrowAndPulse
    }
    
    [Serializable]
    public class TutorialCondition
    {
        public TutorialConditionType conditionType;
        public string targetParameter;
        public int requiredCount = 1;
        
        [Header("Custom Condition")]
        public string customFlag;
        public string customValue;
    }
    
    [Serializable]
    public enum TutorialConditionType
    {
        OpenInventory,
        OpenRunePanel,
        OpenTeamPanel,
        EquipRune,
        CollectItem,
        DefeatEnemy,
        ReachPosition,
        CustomFlag
    }
}

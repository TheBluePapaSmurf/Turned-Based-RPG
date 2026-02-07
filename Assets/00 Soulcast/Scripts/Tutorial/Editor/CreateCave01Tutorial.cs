using UnityEngine;
using UnityEditor;
using Soulcast.DialogueSystem;

namespace Soulcast.Tutorial.Editor
{
    public static class CreateCave01Tutorial
    {
        [MenuItem("Tools/Tutorial/Create Cave 01 Tutorial Asset")]
        public static void CreateAsset()
        {
            string path = "Assets/00 Soulcast/Resources/Tutorial/Cave01_TutorialSequence.asset";
            string dir = System.IO.Path.GetDirectoryName(path);
            
            if (!System.IO.Directory.Exists(dir))
            {
                System.IO.Directory.CreateDirectory(dir);
            }
            
            TutorialSequence seq = ScriptableObject.CreateInstance<TutorialSequence>();
            seq.tutorialId = "cave01_tutorial";
            seq.tutorialName = "Cave 01 Tutorial";
            seq.steps = new System.Collections.Generic.List<TutorialStepData>
            {
                new TutorialStepData
                {
                    stepId = "cave01_welcome",
                    stepName = "Welkom Dialoog",
                    stepOrder = 0,
                    triggerType = TutorialTriggerType.OnPlayerSpawn,
                    triggerDelay = 1f,
                    dialogue = UnityEditor.AssetDatabase.LoadAssetAtPath<DialogueSystem.Dialogue>("Assets/00 Soulcast/Resources/Tutorial/TutorialDialogue.asset"),
                    dialogueRequired = true,
                    autoProgressToNext = true,
                    nextStepId = "cave01_open_inventory"
                },
                
                new TutorialStepData
                {
                    stepId = "cave01_open_inventory",
                    stepName = "Open Inventory",
                    stepOrder = 1,
                    triggerType = TutorialTriggerType.OnPreviousStepComplete,
                    triggerDelay = 0.5f,
                    dialogueRequired = false,
                    uiHighlights = new System.Collections.Generic.List<TutorialUIHighlight>
                    {
                        new TutorialUIHighlight
                        {
                            uiElementPath = "HUDCanvas/ControllPanel/EscButton",
                            highlightType = TutorialHighlightType.ArrowAndPulse,
                            arrowOffset = new Vector2(0, -100),
                            customText = "▼ Open je Inventory",
                            pulseEffect = true,
                            disableAfterClick = true
                        }
                    },
                    completionConditions = new System.Collections.Generic.List<TutorialCondition>
                    {
                        new TutorialCondition
                        {
                            conditionType = TutorialConditionType.OpenInventory,
                            requiredCount = 1
                        }
                    },
                    requireAllConditions = true,
                    conditionCheckInterval = 0.5f,
                    autoProgressToNext = true,
                    nextStepId = "cave01_check_runes"
                },
                
                new TutorialStepData
                {
                    stepId = "cave01_check_runes",
                    stepName = "Bekijk Rune Panel",
                    stepOrder = 2,
                    triggerType = TutorialTriggerType.OnPreviousStepComplete,
                    triggerDelay = 0.5f,
                    dialogueRequired = false,
                    uiHighlights = new System.Collections.Generic.List<TutorialUIHighlight>
                    {
                        new TutorialUIHighlight
                        {
                            uiElementPath = "InventoryCanvas/InventoryUI/TabButtons/RunesTab",
                            highlightType = TutorialHighlightType.ArrowAndPulse,
                            arrowOffset = new Vector2(0, 50),
                            customText = "▲ Bekijk je Runes",
                            pulseEffect = true,
                            disableAfterClick = true
                        }
                    },
                    completionConditions = new System.Collections.Generic.List<TutorialCondition>
                    {
                        new TutorialCondition
                        {
                            conditionType = TutorialConditionType.OpenRunePanel,
                            requiredCount = 1
                        }
                    },
                    requireAllConditions = true,
                    conditionCheckInterval = 0.5f,
                    autoProgressToNext = true,
                    nextStepId = "cave01_check_team"
                },
                
                new TutorialStepData
                {
                    stepId = "cave01_check_team",
                    stepName = "Bekijk Team Panel",
                    stepOrder = 3,
                    triggerType = TutorialTriggerType.OnPreviousStepComplete,
                    triggerDelay = 0.5f,
                    dialogueRequired = false,
                    uiHighlights = new System.Collections.Generic.List<TutorialUIHighlight>
                    {
                        new TutorialUIHighlight
                        {
                            uiElementPath = "InventoryCanvas/InventoryUI/TabButtons/TeamTab",
                            highlightType = TutorialHighlightType.ArrowAndPulse,
                            arrowOffset = new Vector2(0, 50),
                            customText = "▲ Bekijk je Team",
                            pulseEffect = true,
                            disableAfterClick = true
                        }
                    },
                    completionConditions = new System.Collections.Generic.List<TutorialCondition>
                    {
                        new TutorialCondition
                        {
                            conditionType = TutorialConditionType.OpenTeamPanel,
                            requiredCount = 1
                        }
                    },
                    requireAllConditions = true,
                    conditionCheckInterval = 0.5f,
                    autoProgressToNext = false,
                    nextStepId = ""
                }
            };
            
            AssetDatabase.CreateAsset(seq, path);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            
            EditorUtility.FocusProjectWindow();
            Selection.activeObject = seq;
            
            Debug.Log($"Cave 01 Tutorial Sequence aangemaakt: {path}");
        }
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Soulcast.SaveSystem;

namespace Soulcast.Tutorial
{
    public class TutorialManager : MonoBehaviour
    {
        public static TutorialManager Instance { get; private set; }
        
        [Header("Tutorial Configuration")]
        [SerializeField] private TutorialSequence tutorialSequence;
        [SerializeField] private bool enableTutorial = true;
        [SerializeField] private bool resetTutorialOnNewGame;
        
        [Header("Debug")]
        [SerializeField] private bool showDebugLogs = true;
        
        private TutorialProgressData progressData;
        private TutorialStepData currentStep;
        private Dictionary<string, TutorialConditionTracker> conditionTrackers = new Dictionary<string, TutorialConditionTracker>();
        private bool isCheckingConditions;
        
        public static event Action<TutorialStepData> OnStepStarted;
        public static event Action<TutorialStepData> OnStepCompleted;
        public static event Action OnTutorialCompleted;
        
        public bool IsTutorialActive => enableTutorial && tutorialSequence != null;
        public bool IsStepActive => currentStep != null;
        public TutorialStepData CurrentStep => currentStep;
        
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            Instance = this;
            
            InitializeTutorial();
        }
        
        private void OnEnable()
        {
            if (resetTutorialOnNewGame)
            {
                SaveManager.OnNewGameStarted += HandleNewGame;
            }
            
            DialogueSystem.DialogueManager.OnDialogueEnded += HandleDialogueEnded;
        }
        
        private void OnDisable()
        {
            if (resetTutorialOnNewGame)
            {
                SaveManager.OnNewGameStarted -= HandleNewGame;
            }
            
            DialogueSystem.DialogueManager.OnDialogueEnded -= HandleDialogueEnded;
        }
        
        private void InitializeTutorial()
        {
            if (!IsTutorialActive)
            {
                LogDebug("Tutorial systeem is uitgeschakeld");
                return;
            }
            
            LoadProgress();
            
            if (progressData.isCompleted)
            {
                LogDebug("Tutorial is al voltooid");
                return;
            }
            
            StartNextStep();
        }
        
        private void LoadProgress()
        {
            if (SaveManager.Instance != null && SaveManager.Instance.SaveExists())
            {
                progressData = SaveManager.Instance.GetTutorialProgress();
                
                if (progressData == null)
                {
                    progressData = new TutorialProgressData();
                    LogDebug("Nieuwe tutorial progress aangemaakt");
                }
                else
                {
                    LogDebug($"Tutorial progress geladen: Step {progressData.currentStepId}, {progressData.completedSteps.Count} stappen voltooid");
                }
            }
            else
            {
                progressData = new TutorialProgressData();
            }
        }
        
        private void SaveProgress()
        {
            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.SaveTutorialProgress(progressData);
                LogDebug("Tutorial progress opgeslagen");
            }
        }
        
        private void HandleNewGame()
        {
            LogDebug("New Game detected - resetting tutorial");
            progressData = new TutorialProgressData();
            SaveProgress();
            InitializeTutorial();
        }
        
        public void TriggerStepByType(TutorialTriggerType triggerType, string zoneId = "")
        {
            if (!IsTutorialActive || progressData.isCompleted)
                return;
            
            TutorialStepData step = tutorialSequence.GetNextStepByTrigger(triggerType, progressData, zoneId);
            
            if (step != null && !IsStepCompleted(step.stepId))
            {
                StartStep(step);
            }
        }
        
        public void CompleteCurrentStep()
        {
            if (currentStep == null)
                return;
            
            LogDebug($"Stap voltooid: {currentStep.stepName}");
            
            progressData.completedSteps.Add(currentStep.stepId);
            progressData.currentStepId = currentStep.stepId;
            SaveProgress();
            
            OnStepCompleted?.Invoke(currentStep);
            
            StopConditionChecking();
            
            TutorialStepData completedStep = currentStep;
            currentStep = null;
            
            if (completedStep.autoProgressToNext && !string.IsNullOrEmpty(completedStep.nextStepId))
            {
                StartCoroutine(StartNextStepDelayed(0.5f));
            }
            else
            {
                CheckTutorialCompletion();
            }
        }
        
        private IEnumerator StartNextStepDelayed(float delay)
        {
            yield return new WaitForSeconds(delay);
            StartNextStep();
        }
        
        private void StartNextStep()
        {
            TutorialStepData nextStep = tutorialSequence.GetNextStep(progressData);
            
            if (nextStep != null)
            {
                StartStep(nextStep);
            }
            else
            {
                CheckTutorialCompletion();
            }
        }
        
        private void StartStep(TutorialStepData step)
        {
            if (step == null)
                return;
            
            currentStep = step;
            LogDebug($"Stap gestart: {step.stepName} (ID: {step.stepId})");
            
            OnStepStarted?.Invoke(step);
            
            StartCoroutine(ExecuteStepSequence(step));
        }
        
        private IEnumerator ExecuteStepSequence(TutorialStepData step)
        {
            if (step.triggerDelay > 0)
            {
                yield return new WaitForSeconds(step.triggerDelay);
            }
            
            if (step.dialogue != null && DialogueSystem.DialogueManager.Instance != null)
            {
                DialogueSystem.DialogueManager.Instance.StartDialogue(step.dialogue);
                
                if (step.dialogueRequired)
                {
                    yield break;
                }
            }
            
            if (step.uiHighlights != null && step.uiHighlights.Count > 0)
            {
                ShowUIHighlights(step.uiHighlights);
            }
            
            if (step.completionConditions != null && step.completionConditions.Count > 0)
            {
                StartConditionChecking(step);
            }
            else
            {
                CompleteCurrentStep();
            }
        }
        
        private void HandleDialogueEnded(DialogueSystem.Dialogue dialogue)
        {
            if (currentStep != null && currentStep.dialogue == dialogue)
            {
                LogDebug("Tutorial dialogue beëindigd");
                
                if (currentStep.dialogueRequired)
                {
                    if (currentStep.completionConditions == null || currentStep.completionConditions.Count == 0)
                    {
                        CompleteCurrentStep();
                    }
                    else
                    {
                        if (currentStep.uiHighlights != null && currentStep.uiHighlights.Count > 0)
                        {
                            ShowUIHighlights(currentStep.uiHighlights);
                        }
                        
                        StartConditionChecking(currentStep);
                    }
                }
            }
        }
        
        private void ShowUIHighlights(List<TutorialUIHighlight> highlights)
        {
            foreach (var highlight in highlights)
            {
                TutorialUIManager.Instance?.ShowHighlight(highlight);
            }
        }
        
        private void StartConditionChecking(TutorialStepData step)
        {
            if (isCheckingConditions)
                return;
            
            LogDebug($"Start condition checking voor stap: {step.stepName}");
            isCheckingConditions = true;
            
            conditionTrackers.Clear();
            foreach (var condition in step.completionConditions)
            {
                conditionTrackers[condition.conditionType.ToString()] = new TutorialConditionTracker(condition);
            }
            
            StartCoroutine(CheckConditionsRoutine(step));
        }
        
        private void StopConditionChecking()
        {
            isCheckingConditions = false;
            conditionTrackers.Clear();
        }
        
        private IEnumerator CheckConditionsRoutine(TutorialStepData step)
        {
            while (isCheckingConditions && currentStep == step)
            {
                yield return new WaitForSeconds(step.conditionCheckInterval);
                
                bool allMet = true;
                bool anyMet = false;
                
                foreach (var tracker in conditionTrackers.Values)
                {
                    bool met = CheckCondition(tracker.condition);
                    tracker.isMet = met;
                    
                    if (met)
                    {
                        anyMet = true;
                    }
                    else
                    {
                        allMet = false;
                    }
                }
                
                bool shouldComplete = step.requireAllConditions ? allMet : anyMet;
                
                if (shouldComplete)
                {
                    LogDebug("Alle vereiste condities voldaan!");
                    CompleteCurrentStep();
                    yield break;
                }
            }
        }
        
        private bool CheckCondition(TutorialCondition condition)
        {
            switch (condition.conditionType)
            {
                case TutorialConditionType.OpenInventory:
                    return CheckInventoryOpened();
                
                case TutorialConditionType.OpenRunePanel:
                    return CheckRunePanelOpened();
                
                case TutorialConditionType.OpenTeamPanel:
                    return CheckTeamPanelOpened();
                
                case TutorialConditionType.EquipRune:
                    return CheckRuneEquipped(condition.requiredCount);
                
                case TutorialConditionType.CollectItem:
                    return CheckItemCollected(condition.targetParameter, condition.requiredCount);
                
                case TutorialConditionType.DefeatEnemy:
                    return CheckEnemyDefeated(condition.requiredCount);
                
                case TutorialConditionType.CustomFlag:
                    return CheckCustomFlag(condition.customFlag, condition.customValue);
                
                default:
                    return false;
            }
        }
        
        private bool CheckInventoryOpened()
        {
            return TutorialUITracker.Instance != null && TutorialUITracker.Instance.HasInventoryBeenOpened;
        }
        
        private bool CheckRunePanelOpened()
        {
            return TutorialUITracker.Instance != null && TutorialUITracker.Instance.HasRunePanelBeenOpened;
        }
        
        private bool CheckTeamPanelOpened()
        {
            return TutorialUITracker.Instance != null && TutorialUITracker.Instance.HasTeamPanelBeenOpened;
        }
        
        private bool CheckRuneEquipped(int count)
        {
            if (Inventory.InventoryManager.Instance == null)
                return false;
            
            return progressData.runesEquipped >= count;
        }
        
        private bool CheckItemCollected(string itemId, int count)
        {
            if (string.IsNullOrEmpty(itemId))
                return false;
            
            if (progressData.itemsCollected.TryGetValue(itemId, out int currentCount))
            {
                return currentCount >= count;
            }
            
            return false;
        }
        
        private bool CheckEnemyDefeated(int count)
        {
            return progressData.enemiesDefeated >= count;
        }
        
        private bool CheckCustomFlag(string flag, string expectedValue)
        {
            if (string.IsNullOrEmpty(flag))
                return false;
            
            if (progressData.customFlags.TryGetValue(flag, out string currentValue))
            {
                return string.IsNullOrEmpty(expectedValue) || currentValue == expectedValue;
            }
            
            return false;
        }
        
        public void RecordRuneEquipped()
        {
            progressData.runesEquipped++;
            LogDebug($"Rune equipped tracked: {progressData.runesEquipped}");
        }
        
        public void RecordItemCollected(string itemId, int count = 1)
        {
            if (string.IsNullOrEmpty(itemId))
                return;
            
            if (!progressData.itemsCollected.ContainsKey(itemId))
            {
                progressData.itemsCollected[itemId] = 0;
            }
            
            progressData.itemsCollected[itemId] += count;
            LogDebug($"Item collected: {itemId} x{progressData.itemsCollected[itemId]}");
        }
        
        public void RecordEnemyDefeated()
        {
            progressData.enemiesDefeated++;
            LogDebug($"Enemy defeated tracked: {progressData.enemiesDefeated}");
        }
        
        public void SetCustomFlag(string flag, string value = "true")
        {
            if (string.IsNullOrEmpty(flag))
                return;
            
            progressData.customFlags[flag] = value;
            LogDebug($"Custom flag set: {flag} = {value}");
        }
        
        private bool IsStepCompleted(string stepId)
        {
            return progressData.completedSteps.Contains(stepId);
        }
        
        private void CheckTutorialCompletion()
        {
            if (tutorialSequence.AreAllStepsCompleted(progressData))
            {
                progressData.isCompleted = true;
                SaveProgress();
                
                LogDebug("Tutorial volledig voltooid!");
                OnTutorialCompleted?.Invoke();
            }
        }
        
        public void ResetTutorial()
        {
            LogDebug("Tutorial wordt gereset");
            
            progressData = new TutorialProgressData();
            currentStep = null;
            StopConditionChecking();
            
            SaveProgress();
            InitializeTutorial();
        }
        
        private void LogDebug(string message)
        {
            if (showDebugLogs)
            {
                Debug.Log($"[TutorialManager] {message}");
            }
        }
    }
    
    internal class TutorialConditionTracker
    {
        public TutorialCondition condition;
        public bool isMet;
        
        public TutorialConditionTracker(TutorialCondition condition)
        {
            this.condition = condition;
            this.isMet = false;
        }
    }
}

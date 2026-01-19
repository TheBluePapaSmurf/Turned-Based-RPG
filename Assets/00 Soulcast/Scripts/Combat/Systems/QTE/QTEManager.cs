using System;
using System.Collections;
using UnityEngine;
using Soulcast.Combat.Data;

namespace Soulcast.Combat.QTE
{
    public class QTEManager : MonoBehaviour
    {
        public static QTEManager Instance { get; private set; }

        [Header("Configuration")]
        [SerializeField] private QTEConfigData config;
        [SerializeField] private Transform qteContainer;

        private GameObject currentQTEInstance;
        private IQTEPrefab currentQTEController;
        private Coroutine timeoutCoroutine;
        private Action<QTEOutcome> onQTECompleteCallback;
        private int currentEnergyCost;

        public bool IsQTEActive => currentQTEInstance != null;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                Debug.Log($"✓ QTEManager initialized - Config: {(config != null ? "Assigned" : "Missing!")}, Container: {(qteContainer != null ? "Assigned" : "Missing!")}");
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public void StartQTE(SkillData skill, Action<QTEOutcome> onComplete)
        {
            Debug.Log($"QTEManager.StartQTE called - Skill: {skill.SkillName}, RequiresQTE: {skill.RequiresQTE}, QteType: {skill.QteType}");
            
            if (IsQTEActive)
            {
                Debug.LogWarning("QTE already active!");
                return;
            }

            if (!skill.RequiresQTE || skill.QteType == QTEType.None)
            {
                Debug.Log($"QTE skipped for {skill.SkillName} - RequiresQTE: {skill.RequiresQTE}, Type: {skill.QteType}");
                onComplete?.Invoke(new QTEOutcome(QTEResult.Success, 1f, 1f, 1f, 1f, 0, 1f));
                return;
            }

            QTEType qteType = skill.QteType;

            GameObject prefab = config.GetQTEPrefab(qteType);
            if (prefab == null)
            {
                Debug.LogWarning($"No prefab configured for QTE type: {qteType}");
                onComplete?.Invoke(new QTEOutcome(QTEResult.Success, 1f, 1f, 1f, 1f, 0, 1f));
                return;
            }

            Debug.Log($"Starting QTE: {qteType} - Prefab: {prefab.name}");
            Debug.Log($"QTE Container: {qteContainer.name}, Active: {qteContainer.gameObject.activeInHierarchy}, Canvas: {qteContainer.GetComponent<Canvas>()}");
            
            currentEnergyCost = skill.EnergyCost;
            onQTECompleteCallback = onComplete;

            currentQTEInstance = Instantiate(prefab, qteContainer);
            Debug.Log($"QTE Instance created: {currentQTEInstance.name}, Active: {currentQTEInstance.activeInHierarchy}, Parent: {currentQTEInstance.transform.parent.name}");
            
            currentQTEController = currentQTEInstance.GetComponent<IQTEPrefab>();

            if (currentQTEController == null)
            {
                Debug.LogError($"QTE prefab for {qteType} does not implement IQTEPrefab!");
                Destroy(currentQTEInstance);
                currentQTEInstance = null;
                onComplete?.Invoke(new QTEOutcome(QTEResult.Success, 1f, 1f, 1f, 1f, 0, 1f));
                return;
            }

            Debug.Log($"QTE Controller found: {currentQTEController.GetType().Name}");
            currentQTEController.OnQTECompleted += HandleQTECompleted;

            int difficulty = skill.QteDifficulty > 0 ? skill.QteDifficulty : config.DefaultDifficulty;
            float timeLimit = skill.QteTimeLimit > 0 ? skill.QteTimeLimit : config.DefaultTimeLimit;

            Debug.Log($"Starting QTE controller - Difficulty: {difficulty}, TimeLimit: {timeLimit}");
            currentQTEController.StartQTE(difficulty, timeLimit);
            Debug.Log($"QTE controller StartQTE called");

            timeoutCoroutine = StartCoroutine(TimeoutCoroutine(timeLimit));
            Debug.Log($"Timeout coroutine started for {timeLimit} seconds");
        }

        private void HandleQTECompleted(QTEOutcome outcome)
        {
            if (timeoutCoroutine != null)
            {
                StopCoroutine(timeoutCoroutine);
                timeoutCoroutine = null;
            }

            if (currentQTEController != null)
            {
                currentQTEController.OnQTECompleted -= HandleQTECompleted;
            }

            QTEOutcome finalOutcome = config.CalculateOutcome(
                outcome.Result,
                outcome.PerformanceScore,
                currentEnergyCost
            );

            CleanupQTE();

            onQTECompleteCallback?.Invoke(finalOutcome);
            onQTECompleteCallback = null;
        }

        private IEnumerator TimeoutCoroutine(float timeLimit)
        {
            yield return new WaitForSeconds(timeLimit);

            if (currentQTEController != null)
            {
                currentQTEController.OnTimeout();
            }
        }

        private void CleanupQTE()
        {
            if (currentQTEInstance != null)
            {
                Destroy(currentQTEInstance);
                currentQTEInstance = null;
            }

            currentQTEController = null;
            currentEnergyCost = 0;
        }

        public void CancelCurrentQTE()
        {
            if (!IsQTEActive)
                return;

            if (timeoutCoroutine != null)
            {
                StopCoroutine(timeoutCoroutine);
                timeoutCoroutine = null;
            }

            if (currentQTEController != null)
            {
                currentQTEController.OnQTECompleted -= HandleQTECompleted;
            }

            CleanupQTE();

            onQTECompleteCallback?.Invoke(QTEOutcome.Fail());
            onQTECompleteCallback = null;
        }
    }
}

using System;
using System.Collections;
using UnityEngine;
using Soulcast.Combat.Data;
using Soulcast.Combat.Cinematics;

namespace Soulcast.Combat.QTE
{
    public class QTEManager : MonoBehaviour
    {
        public static QTEManager Instance { get; private set; }

        [Header("Configuration")]
        [SerializeField] private QTEConfigData config;
        [SerializeField] private Transform qteContainer;

        [Header("Animation Event Settings")]
        [SerializeField] private bool useAnimationEvents = true;
        [SerializeField] private bool enableSlowMotion = true;

        private GameObject currentQTEInstance;
        private IQTEPrefab currentQTEController;
        private Coroutine timeoutCoroutine;
        private Action<QTEOutcome> onQTECompleteCallback;
        private int currentEnergyCost;
        private QTESession currentSession;
        private Animator currentAnimator;
        private AnimatorStateInfo animStateAtStart;

        public bool IsQTEActive => currentQTEInstance != null;
        public QTESession CurrentSession => currentSession;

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

        public void StartQTE(SkillData skill, Transform casterTransform, Action<QTEOutcome> onComplete)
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

            if (skill.UseCinematic && CinematicController.Instance != null)
            {
                CinematicController.Instance.PlayCinematic(
                    skill.CinematicId, 
                    casterTransform, 
                    skill.TargetBoneName
                );
                Debug.Log($"Cinematic gestart: {skill.CinematicId}");
            }

            QTEType qteType = skill.QteType;

            GameObject prefab = config.GetQTEPrefab(qteType);
            if (prefab == null)
            {
                Debug.LogWarning($"No prefab configured for QTE type: {qteType}");
                StopCinematicIfActive();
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
                StopCinematicIfActive();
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

            RestoreNormalTime();
            StopCinematicIfActive();
            CleanupQTE();

            Debug.Log($"[QTEManager] QTE Completed by player - Result: {outcome.Result}, Score: {outcome.PerformanceScore:F2}, Multiplier: {finalOutcome.DamageMultiplier:F2}");

            onQTECompleteCallback?.Invoke(finalOutcome);
            onQTECompleteCallback = null;
        }

        private void StopCinematicIfActive()
        {
            if (CinematicController.Instance != null && CinematicController.Instance.IsCinematicActive)
            {
                CinematicController.Instance.StopCinematic();
                Debug.Log("Cinematic gestopt na QTE completion");
            }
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

            RestoreNormalTime();
            StopCinematicIfActive();
            CleanupQTE();

            onQTECompleteCallback?.Invoke(QTEOutcome.Fail());
            onQTECompleteCallback = null;
            currentSession = null;
        }

        public void HandleQTEBegin(string metaId, Transform casterTransform)
        {
            if (!useAnimationEvents)
            {
                Debug.LogWarning("Animation events disabled in QTEManager");
                return;
            }

            Debug.Log($"[QTEManager] QTE_BEGIN received - MetaId: {metaId}");

            if (IsQTEActive || currentSession != null)
            {
                Debug.LogWarning($"[QTEManager] QTE already active (Instance: {currentQTEInstance != null}, Session: {currentSession != null}), ignoring QTE_BEGIN for {metaId}");
                return;
            }

            SkillData skill = FindSkillByMetaId(metaId);
            if (skill == null)
            {
                Debug.LogError($"[QTEManager] No skill found with QTE MetaId: {metaId}");
                return;
            }

            currentAnimator = casterTransform.GetComponentInChildren<Animator>();
            Debug.Log($"[QTEManager] Animator gevonden: {(currentAnimator != null ? currentAnimator.name : "NULL")}");

            AnimationClip currentClip = FindAnimationClipWithMetaId(currentAnimator, metaId);
            if (currentClip == null)
            {
                currentClip = GetCurrentAnimationClip(currentAnimator);
            }
            Debug.Log($"[QTEManager] Current AnimationClip: {(currentClip != null ? currentClip.name : "NULL")}");

            
            float normalAnimationDuration = CalculateAnimationEventDuration(currentClip, metaId);
            float desiredQTEDuration = skill.QteTimeLimit > 0 ? skill.QteTimeLimit : config.DefaultTimeLimit;
            
            Debug.Log($"[QTEManager] DEBUG - normalAnimationDuration: {normalAnimationDuration:F3}s, desiredQTEDuration: {desiredQTEDuration:F3}s");
            
            float calculatedSlowmoFactor = 1f;
            if (enableSlowMotion && normalAnimationDuration > 0.01f)
            {
                calculatedSlowmoFactor = desiredQTEDuration / normalAnimationDuration;
                calculatedSlowmoFactor = Mathf.Clamp(calculatedSlowmoFactor, 1f, 10f);
                
                Debug.Log($"[QTEManager] Calculated Slowmo Factor: {calculatedSlowmoFactor:F2}x (Normal Animation: {normalAnimationDuration:F2}s, Desired QTE: {desiredQTEDuration:F2}s)");
            }
            else
            {
                Debug.LogWarning($"[QTEManager] Slowmotion NIET toegepast - enableSlowMotion: {enableSlowMotion}, normalAnimationDuration: {normalAnimationDuration:F3}s");
            }

            currentSession = new QTESession(
                metaId,
                desiredQTEDuration,
                calculatedSlowmoFactor,
                skill.QteType,
                casterTransform
            );

            if (enableSlowMotion && calculatedSlowmoFactor > 1.01f)
            {
                TimeController.Instance.SetSlowMotion(calculatedSlowmoFactor, false);
                Debug.Log($"[QTEManager] Slowmotion started INSTANT: {calculatedSlowmoFactor:F2}x (timeScale: {1f / calculatedSlowmoFactor:F3})");
            }

            if (skill.UseCinematic && CinematicController.Instance != null)
            {
                CinematicController.Instance.PlayCinematic(
                    skill.CinematicId, 
                    casterTransform, 
                    skill.TargetBoneName
                );
                Debug.Log($"[QTEManager] Cinematic started: {skill.CinematicId}");
            }

            currentEnergyCost = skill.EnergyCost;

            GameObject prefab = config.GetQTEPrefab(skill.QteType);
            if (prefab == null)
            {
                Debug.LogWarning($"[QTEManager] No prefab for QTE type: {skill.QteType}");
                EndQTESession(QTEResult.Success, 1f);
                return;
            }

            currentQTEInstance = Instantiate(prefab, qteContainer);
            currentQTEController = currentQTEInstance.GetComponent<IQTEPrefab>();

            if (currentQTEController == null)
            {
                Debug.LogError($"[QTEManager] QTE prefab missing IQTEPrefab interface!");
                Destroy(currentQTEInstance);
                currentQTEInstance = null;
                EndQTESession(QTEResult.Success, 1f);
                return;
            }

            currentQTEController.OnQTECompleted += HandleQTECompleted;

            int difficulty = skill.QteDifficulty > 0 ? skill.QteDifficulty : config.DefaultDifficulty;
            float baseTimeLimit = desiredQTEDuration;

            currentQTEController.StartQTE(difficulty, baseTimeLimit);
            
            float safetyTimeout = desiredQTEDuration * 1.5f;
            timeoutCoroutine = StartCoroutine(QTETimeoutCoroutine(safetyTimeout));
            
            Debug.Log($"[QTEManager] QTE Session started - MetaId: {metaId}, Duration: {desiredQTEDuration}s with {calculatedSlowmoFactor:F2}x slowmo (Safety timeout: {safetyTimeout:F2}s)");
        }

        public void HandleQTEEnd(string metaId)
        {
            if (!useAnimationEvents)
            {
                return;
            }

            Debug.Log($"[QTEManager] QTE_END received - MetaId: {metaId}");

            if (currentSession == null || currentSession.MetaId != metaId)
            {
                Debug.LogWarning($"[QTEManager] QTE_END metaId mismatch or no active session. Expected: {currentSession?.MetaId}, Got: {metaId}");
                return;
            }

            if (!IsQTEActive)
            {
                Debug.LogWarning($"[QTEManager] QTE_END called but no QTE is active");
                return;
            }

            if (timeoutCoroutine != null)
            {
                StopCoroutine(timeoutCoroutine);
                timeoutCoroutine = null;
            }

            float performanceScore = 0f;
            if (currentQTEController != null)
            {
                performanceScore = currentQTEController.GetCurrentScore();
            }

            QTEResult result = performanceScore >= config.OkThreshold ? QTEResult.Success : QTEResult.Fail;
            
            EndQTESession(result, performanceScore);
        }

        private void EndQTESession(QTEResult result, float performanceScore)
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

            QTEOutcome outcome = config.CalculateOutcome(result, performanceScore, currentEnergyCost);

            RestoreNormalTime();
            StopCinematicIfActive();
            CleanupQTE();

            Debug.Log($"[QTEManager] QTE Session ended - Result: {result}, Score: {performanceScore:F2}, Multiplier: {outcome.DamageMultiplier:F2}");

            onQTECompleteCallback?.Invoke(outcome);
            onQTECompleteCallback = null;
            currentSession = null;
        }

        private void RestoreNormalTime()
        {
            if (enableSlowMotion)
            {
                TimeController.Instance.RestoreNormalTime(true);
                Debug.Log("[QTEManager] Normal time restored");
            }
        }

        private SkillData FindSkillByMetaId(string metaId)
        {
            SkillData[] allSkills = Resources.FindObjectsOfTypeAll<SkillData>();
            
            foreach (var skill in allSkills)
            {
                if (skill.QteMetaId == metaId)
                {
                    return skill;
                }
            }

            Debug.LogWarning($"[QTEManager] No skill found with QteMetaId: {metaId}. Make sure SkillData has QteMetaId field.");
            return null;
        }

        private AnimationClip GetCurrentAnimationClip(Animator animator)
        {
            if (animator == null)
            {
                Debug.LogWarning($"[QTEManager] GetCurrentAnimationClip: Animator is NULL");
                return null;
            }

            Debug.Log($"[QTEManager] GetCurrentAnimationClip: Animator state - isActiveAndEnabled: {animator.isActiveAndEnabled}, layerCount: {animator.layerCount}");
            
            AnimatorClipInfo[] clipInfo = animator.GetCurrentAnimatorClipInfo(0);
            Debug.Log($"[QTEManager] GetCurrentAnimationClip: ClipInfo count: {clipInfo.Length}");
            
            if (clipInfo.Length > 0)
            {
                Debug.Log($"[QTEManager] GetCurrentAnimationClip: Found clip: {clipInfo[0].clip.name}");
                return clipInfo[0].clip;
            }

            Debug.LogWarning($"[QTEManager] GetCurrentAnimationClip: No clips in current animator state");
            return null;
        }

        private float CalculateAnimationEventDuration(AnimationClip clip, string metaId)
        {
            if (clip == null)
            {
                Debug.LogWarning($"[QTEManager] CalculateAnimationEventDuration: Clip is NULL. Using default duration (1s).");
                return 1f;
            }
            
            if (clip.events == null || clip.events.Length == 0)
            {
                Debug.LogWarning($"[QTEManager] CalculateAnimationEventDuration: Clip '{clip.name}' has no events. Using default duration (1s).");
                return 1f;
            }

            Debug.Log($"[QTEManager] CalculateAnimationEventDuration: Searching in clip '{clip.name}' with {clip.events.Length} events for metaId '{metaId}'");

            float beginTime = -1f;
            float endTime = -1f;

            foreach (AnimationEvent evt in clip.events)
            {
                Debug.Log($"[QTEManager]   Event: {evt.functionName} | stringParam: '{evt.stringParameter}' | time: {evt.time:F3}s");
                
                if (evt.functionName == "QTE_BEGIN" && evt.stringParameter == metaId)
                {
                    beginTime = evt.time;
                    Debug.Log($"[QTEManager]   -> QTE_BEGIN MATCH gevonden op {beginTime:F3}s");
                }
                else if (evt.functionName == "QTE_END" && evt.stringParameter == metaId)
                {
                    endTime = evt.time;
                    Debug.Log($"[QTEManager]   -> QTE_END MATCH gevonden op {endTime:F3}s");
                }
            }

            if (beginTime >= 0f && endTime >= 0f && endTime > beginTime)
            {
                float duration = endTime - beginTime;
                Debug.Log($"[QTEManager] ✓ Animation event duration: {duration:F3}s (BEGIN: {beginTime:F3}s, END: {endTime:F3}s)");
                return duration;
            }

            Debug.LogWarning($"[QTEManager] Could not find valid QTE_BEGIN/QTE_END events for '{metaId}'. beginTime: {beginTime}, endTime: {endTime}. Using default duration (1s).");
            return 1f;
        }

        private IEnumerator QTETimeoutCoroutine(float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;

                if (currentQTEController != null && currentSession != null)
                {
                    currentSession.CurrentScore = currentQTEController.GetCurrentScore();
                }

                yield return null;
            }

            Debug.Log($"[QTEManager] QTE timeout reached");
            
            if (IsQTEActive)
            {
                currentQTEController?.OnTimeout();
            }
        }

        private AnimationClip FindAnimationClipWithMetaId(Animator animator, string metaId)
        {
            if (animator == null || animator.runtimeAnimatorController == null)
            {
                return null;
            }

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.events != null && clip.events.Length > 0)
                {
                    foreach (AnimationEvent evt in clip.events)
                    {
                        if ((evt.functionName == "QTE_BEGIN" || evt.functionName == "QTE_END") && 
                            evt.stringParameter == metaId)
                        {
                            Debug.Log($"[QTEManager] Found animation clip '{clip.name}' with metaId '{metaId}'");
                            return clip;
                        }
                    }
                }
            }

            Debug.LogWarning($"[QTEManager] Could not find animation clip with metaId '{metaId}' in animator clips");
            return null;
        }
    }
}

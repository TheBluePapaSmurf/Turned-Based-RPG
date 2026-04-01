using System;
using System.Collections;
using UnityEngine;
using Soulcast.Combat.Data;
using Soulcast.Combat.Cinematics;
using Soulcast.Combat.Systems;
using DG.Tweening;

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
            
            currentEnergyCost = 0;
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

            Debug.Log($"Starting QTE controller - Difficulty: {difficulty}, Initial TimeLimit: {timeLimit}");
            currentQTEController.StartQTE(difficulty, timeLimit);
            
            BaseQTEController baseController = ((MonoBehaviour)currentQTEController).GetComponent<BaseQTEController>();
            float actualTimeLimit = baseController != null ? baseController.AdjustedTimeLimit : timeLimit;
            Debug.Log($"QTE controller StartQTE called - Actual TimeLimit after adjustment: {actualTimeLimit}");

            timeoutCoroutine = StartCoroutine(TimeoutCoroutine(actualTimeLimit));
            Debug.Log($"Timeout coroutine started for {actualTimeLimit} seconds");
        }

        private void HandleQTECompleted(QTEOutcome outcome)
        {
            Debug.Log($"[QTEManager] HandleQTECompleted called - Result: {outcome.Result}, Score: {outcome.PerformanceScore:F2}");
            
            if (currentSession != null)
            {
                Debug.Log($"[QTEManager] Active session detected: {currentSession.MetaId}, NOT ending session (waiting for QTE_END or QTE_COMPLETE)");
                return;
            }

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

            RestoreNormalTimeInstant();
            StopCinematicIfActive();
            CleanupQTE();

            Debug.Log($"[QTEManager] QTE Completed by player - Result: {outcome.Result}, Score: {outcome.PerformanceScore:F2}, Multiplier: {finalOutcome.DamageMultiplier:F2}");

            // Reward momentum for player team attacks based on QTE performance
            if (Soulcast.Combat.Systems.MomentumManager.Instance != null && config != null)
            {
                if (outcome.Result == QTEResult.Success)
                {
                    // Use the thresholds from config for consistency
                    bool isPerfect = outcome.PerformanceScore >= config.PerfectThreshold;
                    bool isGood = outcome.PerformanceScore >= config.GoodThreshold;

                    if (isPerfect || isGood)
                    {
                        Soulcast.Combat.Systems.MomentumManager.Instance.AddAttackTimingReward(isPerfect);
                    }
                }
                else if (outcome.Result == QTEResult.Fail || outcome.Result == QTEResult.Timeout)
                {
                    Soulcast.Combat.Systems.MomentumManager.Instance.ReportAttackMiss();
                }
            }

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

        private void CleanupCurrentQTE()
        {
            if (currentQTEController != null)
            {
                currentQTEController.OnQTECompleted -= HandleQTECompleted;
            }

            if (currentQTEInstance != null)
            {
                currentQTEInstance.transform.DOKill(true);
                
                foreach (Transform child in currentQTEInstance.transform)
                {
                    child.DOKill(true);
                }
                
                GameObject instanceToDestroy = currentQTEInstance;
                currentQTEInstance = null;
                currentQTEController = null;
                
                Destroy(instanceToDestroy);
            }
            else
            {
                currentQTEController = null;
            }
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

            RestoreNormalTimeInstant();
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

            if (IsQTEActive)
            {
                Debug.LogWarning($"[QTEManager] QTE UI already active, ignoring QTE_BEGIN for {metaId}");
                return;
            }
            
            if (currentSession != null && currentSession.MetaId != metaId)
            {
                Debug.LogWarning($"[QTEManager] Different QTE session active (Active: {currentSession.MetaId}, Requested: {metaId}), ignoring QTE_BEGIN");
                return;
            }

            SkillData skill = FindSkillByMetaId(metaId);
            if (skill == null)
            {
                Debug.LogError($"[QTEManager] No skill found with QTE MetaId: {metaId}");
                return;
            }

            bool isFirstHit = currentSession == null;
            
            if (isFirstHit)
            {
                currentAnimator = casterTransform.GetComponentInChildren<Animator>();
                Debug.Log($"[QTEManager] Animator gevonden: {(currentAnimator != null ? currentAnimator.name : "NULL")}");

                AnimationClip currentClip = FindAnimationClipWithMetaId(currentAnimator, metaId);
                if (currentClip == null)
                {
                    currentClip = GetCurrentAnimationClip(currentAnimator);
                }
                Debug.Log($"[QTEManager] Current AnimationClip: {(currentClip != null ? currentClip.name : "NULL")}");

                float desiredQTEDuration = skill.QteTimeLimit > 0 ? skill.QteTimeLimit : config.DefaultTimeLimit;
                
                // Momentum Bonus: 15% larger timing window at Threshold 1
                if (MomentumManager.Instance != null)
                {
                    float momentumMultiplier = MomentumManager.Instance.GetTimingWindowMultiplier();
                    if (momentumMultiplier > 1f)
                    {
                        desiredQTEDuration *= momentumMultiplier;
                        Debug.Log($"[QTEManager] Momentum Bonus Active: Timing window increased by {((momentumMultiplier - 1f) * 100f):F0}% (New: {desiredQTEDuration:F2}s)");
                    }
                }

                float singleWindowDuration = CalculateSingleWindowDuration(currentClip, metaId);
                
                Debug.Log($"[QTEManager] DEBUG - singleWindowDuration: {singleWindowDuration:F3}s, desiredQTEDuration: {desiredQTEDuration:F3}s");
                
                float calculatedSlowmoFactor = 1f;
                if (enableSlowMotion && singleWindowDuration > 0.01f)
                {
                    calculatedSlowmoFactor = desiredQTEDuration / singleWindowDuration;
                    calculatedSlowmoFactor = Mathf.Clamp(calculatedSlowmoFactor, 1f, 10f);
                    
                    Debug.Log($"[QTEManager] Calculated Slowmo Factor per window: {calculatedSlowmoFactor:F2}x (Single window: {singleWindowDuration:F2}s, Desired: {desiredQTEDuration:F2}s)");
                }
                else
                {
                    Debug.LogWarning($"[QTEManager] Slowmotion NIET toegepast - enableSlowMotion: {enableSlowMotion}, singleWindowDuration: {singleWindowDuration:F3}s");
                }

                currentSession = new QTESession(
                    metaId,
                    desiredQTEDuration,
                    calculatedSlowmoFactor,
                    skill.QteType,
                    casterTransform
                );
            }
            else
            {
                Debug.Log($"[QTEManager] Reusing existing session for multi-hit QTE: {metaId}");
            }

            if (enableSlowMotion && currentSession.SlowMoFactor > 1.01f)
            {
                Debug.Log($"[QTEManager] *** SETTING SLOWMOTION *** Current timeScale before: {Time.timeScale:F3}");
                TimeController.Instance.SetSlowMotion(currentSession.SlowMoFactor, false);
                Debug.Log($"[QTEManager] *** SLOWMOTION SET *** Factor: {currentSession.SlowMoFactor:F2}x, timeScale after: {Time.timeScale:F3}");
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

            currentEnergyCost = 0;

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
            float baseTimeLimit = skill.QteTimeLimit > 0 ? skill.QteTimeLimit : config.DefaultTimeLimit;

            currentQTEController.StartQTE(difficulty, baseTimeLimit);
            
            float safetyTimeout = baseTimeLimit * 1.5f;
            timeoutCoroutine = StartCoroutine(QTETimeoutCoroutine(safetyTimeout));
            
            Debug.Log($"[QTEManager] QTE window started - MetaId: {metaId}, Per-hit duration: {baseTimeLimit}s, Session total: {currentSession.Duration}s with {currentSession.SlowMoFactor:F2}x slowmo");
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

            currentSession.CurrentScore = performanceScore;

            QTEResult result = performanceScore >= config.OkThreshold ? QTEResult.Success : QTEResult.Fail;
            
            // Add momentum reward based on QTE performance
            if (Soulcast.Combat.Systems.MomentumManager.Instance != null && config != null)
            {
                if (result == QTEResult.Success)
                {
                    bool isPerfect = performanceScore >= config.PerfectThreshold;
                    bool isGood = performanceScore >= config.GoodThreshold;

                    if (isPerfect || isGood)
                    {
                        Soulcast.Combat.Systems.MomentumManager.Instance.AddAttackTimingReward(isPerfect);
                        Debug.Log($"[QTEManager] Momentum reward added (QTE_END) - Perfect: {isPerfect}, Score: {performanceScore:F2}");
                    }
                    else
                    {
                        Debug.Log($"[QTEManager] QTE_END Success (Score: {performanceScore:F2}) but below Good/Perfect thresholds for momentum.");
                    }
                }
                else
                {
                    Soulcast.Combat.Systems.MomentumManager.Instance.ReportAttackMiss();
                    Debug.Log($"[QTEManager] Momentum missed (QTE_END Fail) - Score: {performanceScore:F2}");
                }
            }

            RestoreNormalTimeInstant();
            
            CleanupCurrentQTE();
            
            Debug.Log($"[QTEManager] QTE window ended - slowmotion restored INSTANT, session kept active. Result: {result}, Score: {performanceScore:F2}");
        }

        public void HandleQTEComplete(string metaId)
        {
            if (!useAnimationEvents)
            {
                return;
            }

            Debug.Log($"[QTEManager] QTE_COMPLETE received - MetaId: {metaId}");

            if (currentSession == null || currentSession.MetaId != metaId)
            {
                Debug.LogWarning($"[QTEManager] QTE_COMPLETE metaId mismatch or no active session. Expected: {currentSession?.MetaId}, Got: {metaId}");
                return;
            }

            float performanceScore = 1f;
            if (currentSession != null)
            {
                performanceScore = currentSession.CurrentScore;
                Debug.Log($"[QTEManager] QTE_COMPLETE PerformanceScore from Session: {performanceScore:F2}");
            }

            QTEResult result = performanceScore >= config.OkThreshold ? QTEResult.Success : QTEResult.Fail;
            
            // Add momentum reward based on QTE performance
            if (Soulcast.Combat.Systems.MomentumManager.Instance != null && config != null)
            {
                if (result == QTEResult.Success)
                {
                    bool isPerfect = performanceScore >= config.PerfectThreshold;
                    bool isGood = performanceScore >= config.GoodThreshold;

                    if (isPerfect || isGood)
                    {
                        Soulcast.Combat.Systems.MomentumManager.Instance.AddAttackTimingReward(isPerfect);
                        Debug.Log($"[QTEManager] Momentum reward added (QTE_COMPLETE) - Perfect: {isPerfect}, Score: {performanceScore:F2}");
                    }
                    else
                    {
                        Debug.Log($"[QTEManager] QTE_COMPLETE Success (Score: {performanceScore:F2}) but below Good/Perfect thresholds for momentum.");
                    }
                }
                else
                {
                    Soulcast.Combat.Systems.MomentumManager.Instance.ReportAttackMiss();
                    Debug.Log($"[QTEManager] Momentum missed (QTE_COMPLETE Fail) - Score: {performanceScore:F2}");
                }
            }
            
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

            RestoreNormalTimeInstant();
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
                Debug.Log($"[QTEManager] *** RestoreNormalTime CALLED *** Current timeScale before: {Time.timeScale:F3}");
                TimeController.Instance.RestoreNormalTime(true);
                Debug.Log($"[QTEManager] *** RestoreNormalTime COMPLETED *** Current timeScale after: {Time.timeScale:F3}");
            }
            else
            {
                Debug.Log($"[QTEManager] RestoreNormalTime skipped - slowmotion disabled");
            }
        }

        private void RestoreNormalTimeInstant()
        {
            if (enableSlowMotion)
            {
                Debug.Log($"[QTEManager] *** RestoreNormalTimeInstant CALLED *** Current timeScale before: {Time.timeScale:F3}");
                TimeController.Instance.RestoreNormalTime(false);
                Debug.Log($"[QTEManager] *** RestoreNormalTimeInstant COMPLETED *** Current timeScale after: {Time.timeScale:F3}");
            }
            else
            {
                Debug.Log($"[QTEManager] RestoreNormalTimeInstant skipped - slowmotion disabled");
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

            float firstBeginTime = -1f;
            float lastEndTime = -1f;

            foreach (AnimationEvent evt in clip.events)
            {
                Debug.Log($"[QTEManager]   Event: {evt.functionName} | stringParam: '{evt.stringParameter}' | time: {evt.time:F3}s");
                
                if (evt.functionName == "QTE_BEGIN" && evt.stringParameter == metaId)
                {
                    if (firstBeginTime < 0f)
                    {
                        firstBeginTime = evt.time;
                        Debug.Log($"[QTEManager]   -> First QTE_BEGIN found at {firstBeginTime:F3}s");
                    }
                }
                else if (evt.functionName == "QTE_END" && evt.stringParameter == metaId)
                {
                    lastEndTime = evt.time;
                    Debug.Log($"[QTEManager]   -> QTE_END found at {lastEndTime:F3}s (updating last)");
                }
            }

            if (firstBeginTime >= 0f && lastEndTime >= 0f && lastEndTime > firstBeginTime)
            {
                float duration = lastEndTime - firstBeginTime;
                Debug.Log($"[QTEManager] ✓ Total animation event duration (multi-hit): {duration:F3}s (First BEGIN: {firstBeginTime:F3}s, Last END: {lastEndTime:F3}s)");
                return duration;
            }

            Debug.LogWarning($"[QTEManager] Could not find valid QTE_BEGIN/QTE_END events for '{metaId}'. firstBeginTime: {firstBeginTime}, lastEndTime: {lastEndTime}. Using default duration (1s).");
            return 1f;
        }

        private float CalculateSingleWindowDuration(AnimationClip clip, string metaId)
        {
            if (clip == null)
            {
                Debug.LogWarning($"[QTEManager] CalculateSingleWindowDuration: Clip is NULL. Using default duration (0.2s).");
                return 0.2f;
            }
            
            if (clip.events == null || clip.events.Length == 0)
            {
                Debug.LogWarning($"[QTEManager] CalculateSingleWindowDuration: Clip '{clip.name}' has no events. Using default duration (0.2s).");
                return 0.2f;
            }

            Debug.Log($"[QTEManager] CalculateSingleWindowDuration: Searching in clip '{clip.name}' for first QTE window duration");

            float firstBeginTime = -1f;
            float firstEndTime = -1f;

            foreach (AnimationEvent evt in clip.events)
            {
                if (evt.stringParameter != metaId) continue;

                if (evt.functionName == "QTE_BEGIN" && firstBeginTime < 0f)
                {
                    firstBeginTime = evt.time;
                    Debug.Log($"[QTEManager]   -> First QTE_BEGIN at {firstBeginTime:F3}s");
                }
                else if (evt.functionName == "QTE_END" && firstBeginTime >= 0f && firstEndTime < 0f)
                {
                    firstEndTime = evt.time;
                    Debug.Log($"[QTEManager]   -> First QTE_END at {firstEndTime:F3}s");
                    break;
                }
            }

            if (firstBeginTime >= 0f && firstEndTime >= 0f && firstEndTime > firstBeginTime)
            {
                float duration = firstEndTime - firstBeginTime;
                Debug.Log($"[QTEManager] ✓ Single QTE window duration: {duration:F3}s (BEGIN: {firstBeginTime:F3}s, END: {firstEndTime:F3}s)");
                return duration;
            }

            Debug.LogWarning($"[QTEManager] Could not find valid first QTE window for '{metaId}'. Using default duration (0.2s).");
            return 0.2f;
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

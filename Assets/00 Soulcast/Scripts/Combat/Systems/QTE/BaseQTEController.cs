using System;
using UnityEngine;

namespace Soulcast.Combat.QTE
{
    public abstract class BaseQTEController : MonoBehaviour, IQTEPrefab
    {
        public event Action<QTEOutcome> OnQTECompleted;

        protected int difficulty;
        protected float timeLimit;
        protected float startTime;
        protected bool isActive;
        
        public float AdjustedTimeLimit => timeLimit;

        public virtual void StartQTE(int difficulty, float timeLimit)
        {
            Debug.Log($"[BaseQTEController] StartQTE called on {GetType().Name} - Difficulty: {difficulty}, TimeLimit: {timeLimit}, GameObject: {gameObject.name}, Active: {gameObject.activeInHierarchy}");
            
            this.difficulty = difficulty;
            this.timeLimit = timeLimit;
            
            float requiredTime = GetRequiredTime();
            if (requiredTime > timeLimit)
            {
                Debug.LogWarning($"[BaseQTEController] Adjusting TimeLimit from {timeLimit:F2}s to {requiredTime:F2}s to accommodate QTE requirements");
                this.timeLimit = requiredTime;
            }
            
            startTime = Time.unscaledTime;
            isActive = true;

            Debug.Log($"[BaseQTEController] About to call OnQTEStart()");
            OnQTEStart();
            Debug.Log($"[BaseQTEController] OnQTEStart() completed");
        }
        
        public virtual float GetRequiredTime()
        {
            return timeLimit;
        }

        public virtual void OnSuccess(float performanceScore)
        {
            if (!isActive) return;

            isActive = false;
            OnQTECompleted?.Invoke(QTEOutcome.Success(performanceScore));
            OnQTEEnd();
        }

        public virtual void OnFail()
        {
            if (!isActive) return;

            isActive = false;
            OnQTECompleted?.Invoke(QTEOutcome.Fail());
            OnQTEEnd();
        }

        public virtual void OnTimeout()
        {
            if (!isActive) return;

            isActive = false;
            OnQTECompleted?.Invoke(QTEOutcome.Timeout(0));
            OnQTEEnd();
        }

        protected float GetElapsedTime()
        {
            return Time.unscaledTime - startTime;
        }

        protected float GetRemainingTime()
        {
            return Mathf.Max(0, timeLimit - GetElapsedTime());
        }

        protected float GetTimeProgress()
        {
            return Mathf.Clamp01(GetElapsedTime() / timeLimit);
        }

        public virtual float GetCurrentScore()
        {
            return 0f;
        }

        protected abstract void OnQTEStart();
        protected abstract void OnQTEEnd();
    }
}

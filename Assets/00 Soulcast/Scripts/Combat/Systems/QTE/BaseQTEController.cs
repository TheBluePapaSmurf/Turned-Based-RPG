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

        public virtual void StartQTE(int difficulty, float timeLimit)
        {
            Debug.Log($"[BaseQTEController] StartQTE called on {GetType().Name} - Difficulty: {difficulty}, TimeLimit: {timeLimit}, GameObject: {gameObject.name}, Active: {gameObject.activeInHierarchy}");
            
            this.difficulty = difficulty;
            this.timeLimit = timeLimit;
            startTime = Time.unscaledTime;
            isActive = true;

            Debug.Log($"[BaseQTEController] About to call OnQTEStart()");
            OnQTEStart();
            Debug.Log($"[BaseQTEController] OnQTEStart() completed");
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

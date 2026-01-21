using System;
using UnityEngine;

namespace Soulcast.Combat.QTE
{
    public interface IQTEPrefab
    {
        event Action<QTEOutcome> OnQTECompleted;
        
        void StartQTE(int difficulty, float timeLimit);
        void OnSuccess(float performanceScore);
        void OnFail();
        void OnTimeout();
        float GetCurrentScore();
    }
}

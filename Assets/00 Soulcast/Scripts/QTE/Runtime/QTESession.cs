using UnityEngine;

namespace Soulcast.Combat.QTE
{
    public class QTESession
    {
        public string MetaId { get; private set; }
        public float StartTime { get; private set; }
        public float Duration { get; private set; }
        public float SlowMoFactor { get; private set; }
        public float CurrentScore { get; set; }
        public bool IsActive { get; set; }
        public QTEType QTEType { get; private set; }
        public Transform CasterTransform { get; private set; }

        public float ElapsedTime => Time.time - StartTime;
        public float NormalizedProgress => Mathf.Clamp01(ElapsedTime / Duration);
        public float RemainingTime => Mathf.Max(0, Duration - ElapsedTime);
        public bool HasExpired => ElapsedTime >= Duration;

        public QTESession(
            string metaId, 
            float duration, 
            float slowMoFactor, 
            QTEType qteType,
            Transform casterTransform = null)
        {
            MetaId = metaId;
            StartTime = Time.time;
            Duration = duration;
            SlowMoFactor = slowMoFactor;
            QTEType = qteType;
            CurrentScore = 0f;
            IsActive = true;
            CasterTransform = casterTransform;
        }

        public static float CalculateDuration(
            AnimationClip clip, 
            int startFrame, 
            int endFrame, 
            float slowMoFactor,
            Animator animator = null)
        {
            if (clip == null)
            {
                Debug.LogWarning("QTESession: AnimationClip is null, using default duration of 3 seconds");
                return 3f;
            }

            float clipFPS = clip.frameRate;
            if (clipFPS <= 0)
            {
                Debug.LogWarning($"QTESession: Invalid clip FPS ({clipFPS}), using 30 FPS");
                clipFPS = 30f;
            }

            int frameInterval = Mathf.Max(1, endFrame - startFrame);
            float normalDuration = frameInterval / clipFPS;

            if (animator != null && animator.updateMode == AnimatorUpdateMode.UnscaledTime)
            {
                return normalDuration;
            }

            float slowedDuration = normalDuration * slowMoFactor;
            return slowedDuration;
        }

        public void Reset()
        {
            StartTime = Time.time;
            CurrentScore = 0f;
            IsActive = true;
        }
    }
}

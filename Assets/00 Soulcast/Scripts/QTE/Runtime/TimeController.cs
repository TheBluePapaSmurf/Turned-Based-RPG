using UnityEngine;

namespace Soulcast.Combat.QTE
{
    public class TimeController : MonoBehaviour
    {
        private static TimeController instance;
        public static TimeController Instance
        {
            get
            {
                if (instance == null)
                {
                    GameObject go = new GameObject("TimeController");
                    instance = go.AddComponent<TimeController>();
                    DontDestroyOnLoad(go);
                }
                return instance;
            }
        }

        [Header("Slowmotion Settings")]
        [SerializeField] private AnimationCurve slowMoBlendCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
        [SerializeField] private float blendDuration = 0.2f;

        private float originalTimeScale = 1f;
        private float targetTimeScale = 1f;
        private float currentBlendTime = 0f;
        private bool isBlending = false;

        public bool IsSlowMotion => Mathf.Abs(Time.timeScale - 1f) > 0.01f;
        public float CurrentTimeScale => Time.timeScale;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);
            originalTimeScale = Time.timeScale;
        }

        private void Update()
        {
            if (isBlending)
            {
                UpdateBlend();
            }
        }

        public void SetSlowMotion(float slowMoFactor, bool useSmoothing = true)
        {
            if (slowMoFactor <= 0)
            {
                Debug.LogWarning($"[TimeController] Invalid slowMoFactor {slowMoFactor}, must be > 0");
                return;
            }

            float newTimeScale = 1f / slowMoFactor;
            Debug.Log($"[TimeController] SetSlowMotion: factor={slowMoFactor:F2}x, timeScale={newTimeScale:F3}, smoothing={useSmoothing}");

            if (useSmoothing)
            {
                StartBlend(Time.timeScale, newTimeScale);
            }
            else
            {
                Time.timeScale = newTimeScale;
                Time.fixedDeltaTime = 0.02f * newTimeScale;
                Debug.Log($"[TimeController] Applied INSTANT: Time.timeScale={Time.timeScale:F3}");
            }
        }

        public void RestoreNormalTime(bool useSmoothing = true)
        {
            Debug.Log($"[TimeController] RestoreNormalTime called: current={Time.timeScale:F3}, target={originalTimeScale:F3}, smoothing={useSmoothing}");
            
            if (useSmoothing)
            {
                StartBlend(Time.timeScale, originalTimeScale);
            }
            else
            {
                Time.timeScale = originalTimeScale;
                Time.fixedDeltaTime = 0.02f * originalTimeScale;
                Debug.Log($"[TimeController] Restored INSTANT: Time.timeScale={Time.timeScale:F3}");
            }
        }

        public void SetTimeScale(float timeScale, bool useSmoothing = true)
        {
            if (useSmoothing)
            {
                StartBlend(Time.timeScale, timeScale);
            }
            else
            {
                Time.timeScale = timeScale;
                Time.fixedDeltaTime = 0.02f * timeScale;
            }
        }

        private void StartBlend(float from, float to)
        {
            originalTimeScale = from;
            targetTimeScale = to;
            currentBlendTime = 0f;
            isBlending = true;
        }

        private void UpdateBlend()
        {
            currentBlendTime += Time.unscaledDeltaTime;
            float normalizedTime = Mathf.Clamp01(currentBlendTime / blendDuration);
            float curveValue = slowMoBlendCurve.Evaluate(normalizedTime);

            Time.timeScale = Mathf.Lerp(originalTimeScale, targetTimeScale, curveValue);
            Time.fixedDeltaTime = 0.02f * Time.timeScale;

            if (normalizedTime >= 1f)
            {
                isBlending = false;
                Time.timeScale = targetTimeScale;
                Time.fixedDeltaTime = 0.02f * targetTimeScale;
            }
        }

        public void PauseGame()
        {
            SetTimeScale(0f, false);
        }

        public void ResumeGame()
        {
            RestoreNormalTime(false);
        }

        private void OnDestroy()
        {
            if (instance == this)
            {
                Time.timeScale = 1f;
                Time.fixedDeltaTime = 0.02f;
            }
        }
    }
}

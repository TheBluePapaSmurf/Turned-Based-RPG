using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

namespace Soulcast.Combat.QTE
{
    public class SmashingQTEController : BaseQTEController
    {
        [Header("UI References")]
        public TextMeshProUGUI instructionText;
        public Image outerCircle;
        public Image innerCircle;
        public Button tapButton;
        
        [Header("Visual Feedback")]
        [SerializeField] private Color outerCircleColor = new Color(1f, 1f, 1f, 0.3f);
        [SerializeField] private Color innerCircleNormalColor = new Color(0.3f, 0.8f, 1f, 0.5f);
        [SerializeField] private Color innerCircleSuccessColor = new Color(0.3f, 1f, 0.3f, 1f);
        [SerializeField] private Color tapFlashColor = new Color(1f, 0.5f, 0f, 1f);
        
        [Header("Circle Growth Settings")]
        [SerializeField] private float growthPerTap = 0.05f;
        [SerializeField] private float baseSizeMultiplier = 0.1f;
        [SerializeField] private float successThreshold = 0.95f;
        [SerializeField] private float tapScaleEffect = 1.15f;
        [SerializeField] private float tapScaleDuration = 0.1f;
        
        [Header("Circle Decay Settings")]
        [SerializeField] private float decayPerSecond = 0.15f;
        [SerializeField] private float minimumCircleScale = 0.05f;
        
        private float currentCircleScale;
        private float targetCircleScale = 1f;
        private bool qteLogicallyEnded;

        protected override void OnQTEStart()
        {
            float difficultyMultiplier = 1f + (difficulty * 0.15f);
            currentCircleScale = baseSizeMultiplier;
            targetCircleScale = 1f;
            qteLogicallyEnded = false;

            growthPerTap = 0.05f / difficultyMultiplier;

            Debug.Log($"[SmashingQTE] Starting QTE - Difficulty: {difficulty}, GrowthPerTap: {growthPerTap:F3}, TimeLimit: {timeLimit}");

            if (instructionText != null)
            {
                instructionText.text = "SMASH AS FAST AS YOU CAN!";
            }

            if (outerCircle != null)
            {
                outerCircle.color = outerCircleColor;
            }

            if (innerCircle != null)
            {
                innerCircle.color = innerCircleNormalColor;
                innerCircle.transform.localScale = Vector3.one * currentCircleScale;
            }

            if (tapButton != null)
            {
                tapButton.onClick.AddListener(OnTapButtonClicked);
            }
        }

        private void Update()
        {
            if (!isActive || qteLogicallyEnded) return;

            float decayAmount = decayPerSecond * Time.unscaledDeltaTime;
            currentCircleScale = Mathf.Max(currentCircleScale - decayAmount, minimumCircleScale);
            
            UpdateCircleSizeImmediate();

            if (currentCircleScale <= minimumCircleScale && !qteLogicallyEnded)
            {
                qteLogicallyEnded = true;
                OnFail();
            }
        }

        private void OnTapButtonClicked()
        {
            if (!isActive || qteLogicallyEnded) return;

            currentCircleScale = Mathf.Min(currentCircleScale + growthPerTap, targetCircleScale);
            
            PlayTapFeedback();
            UpdateCircleSizeAnimated();

            if (currentCircleScale >= (targetCircleScale * successThreshold) && !qteLogicallyEnded)
            {
                qteLogicallyEnded = true;
                
                if (innerCircle != null)
                {
                    innerCircle.DOColor(innerCircleSuccessColor, 0.2f).SetUpdate(true);
                }
                
                float performanceScore = CalculatePerformance();
                OnSuccess(performanceScore);
            }
        }

        private void PlayTapFeedback()
        {
            if (tapButton != null)
            {
                tapButton.transform.DOKill();
                tapButton.transform.localScale = Vector3.one;
                
                Sequence tapSequence = DOTween.Sequence();
                tapSequence.Append(tapButton.transform.DOScale(tapScaleEffect, tapScaleDuration * 0.5f).SetEase(Ease.OutQuad));
                tapSequence.Append(tapButton.transform.DOScale(1f, tapScaleDuration * 0.5f).SetEase(Ease.InQuad));
                tapSequence.SetUpdate(true);
            }

            if (innerCircle != null)
            {
                innerCircle.DOKill();
                Color originalColor = innerCircleNormalColor;
                innerCircle.color = tapFlashColor;
                innerCircle.DOColor(originalColor, tapScaleDuration).SetUpdate(true);
            }
        }

        private void UpdateCircleSizeImmediate()
        {
            if (innerCircle != null)
            {
                innerCircle.transform.localScale = Vector3.one * currentCircleScale;
            }
        }

        private void UpdateCircleSizeAnimated()
        {
            if (innerCircle != null)
            {
                innerCircle.transform.DOKill();
                innerCircle.transform.DOScale(currentCircleScale, 0.1f).SetEase(Ease.OutQuad).SetUpdate(true);
            }
        }

        private float CalculatePerformance()
        {
            float elapsedTime = GetElapsedTime();
            float timeRatio = Mathf.Clamp01(1f - (elapsedTime / timeLimit));
            
            float completionRate = currentCircleScale / targetCircleScale;
            
            float performanceScore = (completionRate * 0.7f) + (timeRatio * 0.3f);
            
            return Mathf.Clamp01(performanceScore);
        }

        public override float GetCurrentScore()
        {
            return Mathf.Clamp01(currentCircleScale / targetCircleScale);
        }

        protected override void OnQTEEnd()
        {
            if (tapButton != null)
            {
                tapButton.onClick.RemoveListener(OnTapButtonClicked);
            }

            DOTween.Kill(this);
            
            if (!qteLogicallyEnded)
            {
                qteLogicallyEnded = true;
                
                if (currentCircleScale >= (targetCircleScale * successThreshold))
                {
                    float performanceScore = CalculatePerformance();
                    OnSuccess(performanceScore);
                }
                else
                {
                    OnTimeout();
                }
            }
        }

        private void OnDestroy()
        {
            if (tapButton != null)
            {
                tapButton.onClick.RemoveListener(OnTapButtonClicked);
            }

            DOTween.Kill(this);
        }
    }
}

using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using System.Collections.Generic;

namespace Soulcast.Combat.QTE
{
    public class TappingQTEController : BaseQTEController
    {
        [Header("UI References")]
        public TextMeshProUGUI instructionText;
        public RectTransform circleContainer;

        [Header("Circle Prefab")]
        [SerializeField] private GameObject circlePrefabTemplate;

        [Header("Visual Feedback")]
        [SerializeField] private Color normalColor = new Color(1f, 1f, 1f, 0.3f);
        [SerializeField] private Color successColor = new Color(0.3f, 0.8f, 1f, 1f);
        [SerializeField] private Color failColor = new Color(1f, 0.3f, 0.3f, 1f);

        [Header("Audio")]
        [SerializeField] private AudioClip successTapSound;
        [SerializeField] private AudioClip failedTapSound;
        [SerializeField][Range(0f, 1f)] private float soundVolume = 1f;

        [Header("Settings")]
        [SerializeField] private float timeBetweenTaps = 0.5f;
        [SerializeField] private float perfectTimingWindow = 0.15f;
        [SerializeField] private float goodTimingWindow = 0.3f;
        [SerializeField] private float circleSize = 150f;
        [SerializeField] private float shrinkDuration = 1f;
        [SerializeField] private float minDistanceBetweenCircles = 200f;

        private int requiredTaps;
        private int currentTapIndex;
        private List<TapCircle> tapCircles = new List<TapCircle>();
        private bool waitingForInput;
        private bool qteLogicallyEnded;

        private class TapCircle
        {
            public GameObject gameObject;
            public RectTransform rectTransform;
            public Image outerCircle;
            public Image innerCircle;
            public Image centerIndicator;
            public Button button;
            public float spawnTime;
            public bool completed;
            public Tween shrinkTween;
        }

        protected override void OnQTEStart()
        {
            requiredTaps = difficulty;
            currentTapIndex = 0;
            waitingForInput = false;
            qteLogicallyEnded = false;

            Debug.Log($"[TappingQTE] Starting QTE - Difficulty: {difficulty}, RequiredTaps: {requiredTaps}, TimeLimit: {timeLimit:F2}s");

            CreateCirclePrefabIfNeeded();
            StartTappingSequence();

            if (instructionText != null)
            {
                instructionText.text = "TAP the circles!";
            }
        }

        private void CreateCirclePrefabIfNeeded()
        {
            if (circlePrefabTemplate == null)
            {
                circlePrefabTemplate = new GameObject("CirclePrefab");
                RectTransform rect = circlePrefabTemplate.AddComponent<RectTransform>();
                rect.sizeDelta = new Vector2(circleSize, circleSize);

                GameObject outer = new GameObject("OuterCircle");
                outer.transform.SetParent(circlePrefabTemplate.transform);
                RectTransform outerRect = outer.AddComponent<RectTransform>();
                outerRect.anchorMin = Vector2.zero;
                outerRect.anchorMax = Vector2.one;
                outerRect.sizeDelta = Vector2.zero;
                outerRect.anchoredPosition = Vector2.zero;
                Image outerImage = outer.AddComponent<Image>();
                outerImage.color = normalColor;
                outerImage.sprite = CreateCircleSprite();
                outerImage.raycastTarget = false;

                GameObject inner = new GameObject("InnerCircle");
                inner.transform.SetParent(circlePrefabTemplate.transform);
                RectTransform innerRect = inner.AddComponent<RectTransform>();
                innerRect.anchorMin = Vector2.zero;
                innerRect.anchorMax = Vector2.one;
                innerRect.sizeDelta = Vector2.zero;
                innerRect.anchoredPosition = Vector2.zero;
                Image innerImage = inner.AddComponent<Image>();
                innerImage.color = new Color(1f, 1f, 1f, 0.8f);
                innerImage.sprite = CreateCircleSprite();
                innerImage.raycastTarget = false;

                GameObject center = new GameObject("CenterIndicator");
                center.transform.SetParent(circlePrefabTemplate.transform);
                RectTransform centerRect = center.AddComponent<RectTransform>();
                centerRect.anchorMin = new Vector2(0.5f, 0.5f);
                centerRect.anchorMax = new Vector2(0.5f, 0.5f);
                centerRect.sizeDelta = new Vector2(20f, 20f);
                centerRect.anchoredPosition = Vector2.zero;
                Image centerImage = center.AddComponent<Image>();
                centerImage.color = Color.white;
                centerImage.sprite = CreateCircleSprite();
                centerImage.raycastTarget = false;

                Button button = circlePrefabTemplate.AddComponent<Button>();
                button.transition = Selectable.Transition.None;
                Image buttonImage = circlePrefabTemplate.AddComponent<Image>();
                buttonImage.color = new Color(0f, 0f, 0f, 0f);

                circlePrefabTemplate.SetActive(false);
            }
        }

        private Sprite CreateCircleSprite()
        {
            Texture2D texture = new Texture2D(256, 256);
            Color[] pixels = new Color[256 * 256];
            Vector2 center = new Vector2(128, 128);

            for (int y = 0; y < 256; y++)
            {
                for (int x = 0; x < 256; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), center);
                    float alpha = distance < 120 ? 1f : 0f;

                    if (distance > 115 && distance < 120)
                    {
                        alpha = 1f - ((distance - 115) / 5f);
                    }

                    pixels[y * 256 + x] = new Color(1f, 1f, 1f, alpha);
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();

            return Sprite.Create(texture, new Rect(0, 0, 256, 256), new Vector2(0.5f, 0.5f));
        }

        private void StartTappingSequence()
        {
            Debug.Log($"[TappingQTE] StartTappingSequence - Will spawn {requiredTaps} circles");

            for (int i = 0; i < requiredTaps; i++)
            {
                float delay = i * timeBetweenTaps;
                int circleIndex = i;
                DOVirtual.DelayedCall(delay, () => {
                    Debug.Log($"[TappingQTE] Spawning circle {circleIndex + 1}/{requiredTaps}, isActive: {isActive}");
                    SpawnTapCircle();
                }, false).SetUpdate(true);
            }
        }

        private void SpawnTapCircle()
        {
            Debug.Log($"[TappingQTE] SpawnTapCircle called - isActive: {isActive}, qteLogicallyEnded: {qteLogicallyEnded}, tapCircles.Count: {tapCircles.Count}");

            if (!isActive || qteLogicallyEnded) return;

            Vector2 randomPos = GetRandomScreenPositionWithSpacing();

            GameObject circleObj = Instantiate(circlePrefabTemplate, circleContainer);
            circleObj.SetActive(true);
            RectTransform rect = circleObj.GetComponent<RectTransform>();
            rect.anchoredPosition = randomPos;

            TapCircle circle = new TapCircle
            {
                gameObject = circleObj,
                rectTransform = rect,
                outerCircle = circleObj.transform.Find("OuterRings")?.GetComponent<Image>() ?? circleObj.transform.Find("OuterCircle")?.GetComponent<Image>(),
                innerCircle = circleObj.transform.Find("QTE_Circle")?.GetComponent<Image>() ?? circleObj.transform.Find("InnerCircle")?.GetComponent<Image>(),
                centerIndicator = circleObj.transform.Find("CenterIndicator").GetComponent<Image>(),
                button = circleObj.GetComponent<Button>(),
                spawnTime = Time.unscaledTime,
                completed = false
            };

            circle.button.onClick.AddListener(() => OnCircleClicked(circle));

            circle.innerCircle.transform.localScale = Vector3.one;
            circle.shrinkTween = circle.innerCircle.transform
                .DOScale(0f, shrinkDuration)
                .SetEase(Ease.Linear)
                .SetUpdate(true)
                .OnComplete(() => OnCircleTimeout(circle));

            tapCircles.Add(circle);

            if (tapCircles.Count == 1)
            {
                waitingForInput = true;
            }
        }

        private Vector2 GetRandomScreenPosition()
        {
            if (circleContainer == null) return Vector2.zero;

            float padding = circleSize * 0.75f;
            float minX = -circleContainer.rect.width / 2f + padding;
            float maxX = circleContainer.rect.width / 2f - padding;
            float minY = -circleContainer.rect.height / 2f + padding;
            float maxY = circleContainer.rect.height / 2f - padding;

            return new Vector2(
                Random.Range(minX, maxX),
                Random.Range(minY, maxY)
            );
        }

        private Vector2 GetRandomScreenPositionWithSpacing()
        {
            if (circleContainer == null) return Vector2.zero;

            const int maxAttempts = 50;
            Vector2 position = Vector2.zero;

            for (int attempt = 0; attempt < maxAttempts; attempt++)
            {
                position = GetRandomScreenPosition();

                if (IsPositionValidWithSpacing(position))
                {
                    return position;
                }
            }

            Debug.LogWarning($"[TappingQTE] Could not find valid position after {maxAttempts} attempts, using last attempt");
            return position;
        }

        private bool IsPositionValidWithSpacing(Vector2 position)
        {
            foreach (var circle in tapCircles)
            {
                if (circle.gameObject == null || circle.completed) continue;

                float distance = Vector2.Distance(position, circle.rectTransform.anchoredPosition);
                if (distance < minDistanceBetweenCircles)
                {
                    return false;
                }
            }

            return true;
        }

        private void OnCircleClicked(TapCircle circle)
        {
            if (!isActive || circle.completed) return;

            if (circle != GetCurrentActiveCircle()) return;

            float timingAccuracy = GetTimingAccuracy(circle);
            OnSuccessfulTap(circle, timingAccuracy);
        }

        private TapCircle GetCurrentActiveCircle()
        {
            for (int i = 0; i < tapCircles.Count; i++)
            {
                if (!tapCircles[i].completed)
                {
                    return tapCircles[i];
                }
            }
            return null;
        }

        private float GetTimingAccuracy(TapCircle circle)
        {
            float outerRingsScale = circle.innerCircle.transform.localScale.x;
            float outerRingsBaseSize = circle.innerCircle.rectTransform.rect.width;
            float outerRingsCurrentSize = outerRingsBaseSize * outerRingsScale;

            float qteCircleSize = circle.outerCircle.rectTransform.rect.width;
            float centerIndicatorSize = circle.centerIndicator.rectTransform.sizeDelta.x;

            if (outerRingsCurrentSize <= centerIndicatorSize)
            {
                return 0.1f;
            }

            if (outerRingsCurrentSize <= qteCircleSize)
            {
                float difference = Mathf.Abs(outerRingsCurrentSize - qteCircleSize);
                float maxPerfectDifference = qteCircleSize * perfectTimingWindow;
                float maxGoodDifference = qteCircleSize * goodTimingWindow;

                if (difference <= maxPerfectDifference)
                {
                    return 1f;
                }
                else if (difference <= maxGoodDifference)
                {
                    return 0.5f + (1f - (difference / maxGoodDifference)) * 0.5f;
                }
                else
                {
                    return 0.3f;
                }
            }

            return 0.2f;
        }

        private void OnSuccessfulTap(TapCircle circle, float accuracy)
        {
            circle.completed = true;
            circle.shrinkTween?.Kill();

            circle.outerCircle.color = successColor;
            circle.innerCircle.color = successColor;

            PlaySuccessSound();

            currentTapIndex++;
            bool isLastTap = currentTapIndex >= requiredTaps;

            Sequence successSequence = DOTween.Sequence();
            successSequence.Append(circle.rectTransform.DOScale(1.3f, 0.15f).SetEase(Ease.OutQuad));
            successSequence.Join(circle.outerCircle.DOFade(0f, 0.3f));
            successSequence.Join(circle.innerCircle.DOFade(0f, 0.3f));
            successSequence.Join(circle.centerIndicator.DOFade(0f, 0.3f));
            successSequence.OnComplete(() => {
                if (circle.gameObject != null)
                    Destroy(circle.gameObject);

                if (isLastTap)
                {
                    Debug.Log("[TappingQTE] Last tap animation completed - ending QTE now");
                    EndQTEImmediately();
                }
                else
                {
                    CheckIfAllAnimationsComplete();
                }
            });
            successSequence.SetUpdate(true);

            if (isLastTap && !qteLogicallyEnded)
            {
                qteLogicallyEnded = true;
                float performanceScore = CalculatePerformance();
                OnSuccess(performanceScore);
                waitingForInput = false;
            }
        }

        private void OnCircleTimeout(TapCircle circle)
        {
            if (circle.completed) return;

            circle.completed = true;
            circle.outerCircle.color = failColor;
            circle.innerCircle.color = failColor;

            PlayFailSound();

            Sequence failSequence = DOTween.Sequence();
            failSequence.Append(circle.rectTransform.DOScale(0.8f, 0.2f).SetEase(Ease.InQuad));
            failSequence.Join(circle.outerCircle.DOFade(0f, 0.3f));
            failSequence.Join(circle.innerCircle.DOFade(0f, 0.3f));
            failSequence.Join(circle.centerIndicator.DOFade(0f, 0.3f));
            failSequence.OnComplete(() => {
                if (circle.gameObject != null)
                    Destroy(circle.gameObject);

                CheckIfAllAnimationsComplete();
            });
            failSequence.SetUpdate(true);

            if (!qteLogicallyEnded)
            {
                qteLogicallyEnded = true;
                OnFail();
                waitingForInput = false;
            }
        }

        private float CalculatePerformance()
        {
            if (requiredTaps == 0) return 0f;
            float successRate = (float)currentTapIndex / requiredTaps;
            return Mathf.Clamp01(successRate);
        }

        private void CheckIfAllAnimationsComplete()
        {
            if (!qteLogicallyEnded) return;

            bool allDestroyed = true;
            foreach (var circle in tapCircles)
            {
                if (circle.gameObject != null)
                {
                    allDestroyed = false;
                    break;
                }
            }

            if (allDestroyed)
            {
                Debug.Log("[TappingQTE] All tap animations complete - cleaning up");
                Destroy(gameObject);
            }
        }

        private void EndQTEImmediately()
        {
            if (QTEManager.Instance != null && QTEManager.Instance.CurrentSession != null)
            {
                QTEManager.Instance.HandleQTEEnd(QTEManager.Instance.CurrentSession.MetaId);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public override float GetRequiredTime()
        {
            int taps = difficulty > 0 ? difficulty : requiredTaps;
            if (taps <= 0) taps = 1;

            float required = (taps - 1) * timeBetweenTaps + shrinkDuration;
            Debug.Log($"[TappingQTE] GetRequiredTime - Taps: {taps}, TimeBetween: {timeBetweenTaps}, ShrinkDuration: {shrinkDuration}, Total: {required:F2}s");
            return required;
        }

        public override float GetCurrentScore()
        {
            if (requiredTaps == 0) return 0f;
            return Mathf.Clamp01((float)currentTapIndex / requiredTaps);
        }

        protected override void OnQTEEnd()
        {
            foreach (var circle in tapCircles)
            {
                if (circle.shrinkTween != null && circle.shrinkTween.IsActive())
                {
                    circle.shrinkTween.Kill();
                }
            }

            DOTween.Kill(this);
        }

        private void OnDestroy()
        {
            foreach (var circle in tapCircles)
            {
                if (circle.shrinkTween != null)
                {
                    circle.shrinkTween.Kill();
                }
            }

            DOTween.Kill(this);
        }

        private void PlaySuccessSound()
        {
            if (successTapSound != null && Audio.AudioManager.Instance != null)
            {
                Audio.AudioManager.Instance.PlayUI(successTapSound, soundVolume);
            }
        }

        private void PlayFailSound()
        {
            if (failedTapSound != null && Audio.AudioManager.Instance != null)
            {
                Audio.AudioManager.Instance.PlayUI(failedTapSound, soundVolume);
            }
        }
    }
}

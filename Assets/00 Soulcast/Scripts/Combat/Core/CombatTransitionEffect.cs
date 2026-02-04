using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System.Collections;

namespace Soulcast.Combat.Core
{
    public class CombatTransitionEffect : MonoBehaviour
    {
        public static CombatTransitionEffect Instance { get; private set; }

        [Header("Effect Settings")]
        [SerializeField] private float freezeDuration = 0.3f;
        [SerializeField] private float zoomDuration = 0.5f;
        [SerializeField] private float flashDuration = 0.3f;
        [SerializeField] private float fadeDuration = 0.4f;
        [SerializeField] private float totalEffectDuration = 1.5f;
        [SerializeField] private float slowMotionScale = 0.3f;

        [Header("Camera Settings")]
        [SerializeField] private float zoomFOVMultiplier = 0.6f;
        [SerializeField] private bool enableCameraShake = true;
        [SerializeField] private float shakeStrength = 0.3f;
        [SerializeField] private float shakeDuration = 0.2f;

        [Header("Audio")]
        [SerializeField] private AudioClip transitionSound;
        [SerializeField] private float soundVolume = 1f;

        [Header("References")]
        [SerializeField] private Canvas effectCanvas;
        [SerializeField] private Image flashImage;
        [SerializeField] private Image fadeImage;

        private UnityEngine.Camera mainCamera;
        private float originalFOV;
        private float originalTimeScale;
        private AudioSource audioSource;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;

            InitializeCanvas();
        }

        void InitializeCanvas()
        {
            if (effectCanvas == null)
            {
                GameObject canvasObj = new GameObject("CombatTransitionCanvas");
                canvasObj.transform.SetParent(transform);
                
                effectCanvas = canvasObj.AddComponent<Canvas>();
                effectCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
                effectCanvas.sortingOrder = 9999;

                CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920, 1080);

                canvasObj.AddComponent<GraphicRaycaster>();

                CreateFlashImage();
                CreateFadeImage();
            }

            effectCanvas.gameObject.SetActive(false);
        }

        void CreateFlashImage()
        {
            GameObject flashObj = new GameObject("FlashImage");
            flashObj.transform.SetParent(effectCanvas.transform, false);

            flashImage = flashObj.AddComponent<Image>();
            flashImage.color = new Color(1f, 1f, 1f, 0f);
            flashImage.raycastTarget = false;

            RectTransform rect = flashImage.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.sizeDelta = Vector2.zero;
            rect.anchoredPosition = Vector2.zero;
        }

        void CreateFadeImage()
        {
            GameObject fadeObj = new GameObject("FadeImage");
            fadeObj.transform.SetParent(effectCanvas.transform, false);

            fadeImage = fadeObj.AddComponent<Image>();
            fadeImage.color = new Color(0f, 0f, 0f, 0f);
            fadeImage.raycastTarget = false;

            RectTransform rect = fadeImage.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.sizeDelta = Vector2.zero;
            rect.anchoredPosition = Vector2.zero;
        }

        public void PlayTransitionEffect(System.Action onComplete)
        {
            StartCoroutine(TransitionSequence(onComplete));
        }

        IEnumerator TransitionSequence(System.Action onComplete)
        {
            effectCanvas.gameObject.SetActive(true);

            mainCamera = UnityEngine.Camera.main;
            if (mainCamera != null)
            {
                originalFOV = mainCamera.fieldOfView;
            }
            originalTimeScale = Time.timeScale;

            Sequence transitionSequence = DOTween.Sequence();

            if (transitionSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(transitionSound, soundVolume);
            }

            Time.timeScale = slowMotionScale;

            yield return new WaitForSecondsRealtime(freezeDuration);

            if (mainCamera != null && enableCameraShake)
            {
                mainCamera.transform.DOShakePosition(shakeDuration, shakeStrength, 10, 90, false, true)
                    .SetUpdate(true);
            }

            if (mainCamera != null)
            {
                transitionSequence.Join(
                    DOTween.To(() => mainCamera.fieldOfView, x => mainCamera.fieldOfView = x, 
                        originalFOV * zoomFOVMultiplier, zoomDuration)
                        .SetEase(Ease.InOutQuad)
                        .SetUpdate(true)
                );
            }

            transitionSequence.Join(
                flashImage.DOFade(1f, flashDuration * 0.5f)
                    .SetEase(Ease.OutQuad)
                    .SetUpdate(true)
            );

            transitionSequence.Append(
                flashImage.DOFade(0f, flashDuration * 0.5f)
                    .SetEase(Ease.InQuad)
                    .SetUpdate(true)
            );

            transitionSequence.Append(
                fadeImage.DOFade(1f, fadeDuration)
                    .SetEase(Ease.InOutQuad)
                    .SetUpdate(true)
            );

            yield return new WaitForSecondsRealtime(totalEffectDuration);

            Time.timeScale = originalTimeScale;

            onComplete?.Invoke();

            yield return new WaitForSecondsRealtime(0.5f);

            ResetEffect();
        }

        void ResetEffect()
        {
            if (mainCamera != null)
            {
                mainCamera.fieldOfView = originalFOV;
            }

            flashImage.color = new Color(1f, 1f, 1f, 0f);
            fadeImage.color = new Color(0f, 0f, 0f, 0f);

            effectCanvas.gameObject.SetActive(false);
        }

        public void FadeIn(float duration = 0.5f)
        {
            effectCanvas.gameObject.SetActive(true);
            fadeImage.DOFade(0f, duration).SetEase(Ease.OutQuad).OnComplete(() =>
            {
                effectCanvas.gameObject.SetActive(false);
            });
        }
        
        public void PlayReturnTransition(System.Action onComplete)
        {
            StartCoroutine(ReturnTransitionSequence(onComplete));
        }
        
        IEnumerator ReturnTransitionSequence(System.Action onComplete)
        {
            if (audioSource != null && audioSource.isPlaying)
            {
                audioSource.Stop();
                Debug.Log("[CombatTransitionEffect] Transition sound gestopt");
            }
            
            Soulcast.Audio.AudioManager audioManager = Soulcast.Audio.AudioManager.Instance;
            if (audioManager != null)
            {
                audioManager.StopMusic();
                Debug.Log("[CombatTransitionEffect] Combat muziek gestopt voor return transition");
            }
            
            effectCanvas.gameObject.SetActive(true);
            
            fadeImage.color = new Color(0f, 0f, 0f, 0f);
            
            fadeImage.DOFade(1f, fadeDuration)
                .SetEase(Ease.InOutQuad)
                .SetUpdate(true);
            
            yield return new WaitForSecondsRealtime(fadeDuration);
            
            onComplete?.Invoke();
            
            yield return new WaitForSecondsRealtime(0.5f);
            
            fadeImage.DOFade(0f, fadeDuration)
                .SetEase(Ease.InOutQuad)
                .SetUpdate(true);
            
            yield return new WaitForSecondsRealtime(fadeDuration);
            
            fadeImage.color = new Color(0f, 0f, 0f, 0f);
            effectCanvas.gameObject.SetActive(false);
        }
    }
}

using UnityEngine;
using UnityEngine.UI;
using System;
using Soulcast.Combat.Monsters;

namespace Soulcast.UI
{
    public class TeamSlotOptionsPanel : MonoBehaviour
    {
        [Header("Buttons")]
        [SerializeField] private Button removeButton;
        [SerializeField] private Button swapButton;
        [SerializeField] private Button cancelButton;
        
        [Header("Panel")]
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private float fadeInDuration = 0.2f;
        
        private int targetSlotIndex = -1;
        private Action<int> onRemoveCallback;
        private Action<int> onSwapCallback;
        
        private void Awake()
        {
            SetupButtons();
            Hide();
        }
        
        private void SetupButtons()
        {
            if (removeButton != null)
            {
                removeButton.onClick.RemoveAllListeners();
                removeButton.onClick.AddListener(OnRemoveClicked);
            }
            
            if (swapButton != null)
            {
                swapButton.onClick.RemoveAllListeners();
                swapButton.onClick.AddListener(OnSwapClicked);
            }
            
            if (cancelButton != null)
            {
                cancelButton.onClick.RemoveAllListeners();
                cancelButton.onClick.AddListener(Hide);
            }
        }
        
        public void Show(int slotIndex, Action<int> onRemove, Action<int> onSwap)
        {
            targetSlotIndex = slotIndex;
            onRemoveCallback = onRemove;
            onSwapCallback = onSwap;
            
            gameObject.SetActive(true);
            
            if (canvasGroup != null)
            {
                StartCoroutine(FadeCanvasGroup(canvasGroup, 0f, 1f, fadeInDuration));
            }
        }
        
        public void Hide()
        {
            if (canvasGroup != null)
            {
                StartCoroutine(FadeCanvasGroup(canvasGroup, 1f, 0f, fadeInDuration, () =>
                {
                    gameObject.SetActive(false);
                }));
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
        
        private System.Collections.IEnumerator FadeCanvasGroup(CanvasGroup canvasGroup, float startAlpha, float endAlpha, float duration, Action onComplete = null)
        {
            float elapsed = 0f;
            canvasGroup.alpha = startAlpha;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                canvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, elapsed / duration);
                yield return null;
            }
            
            canvasGroup.alpha = endAlpha;
            onComplete?.Invoke();
        }
        
        private void OnRemoveClicked()
        {
            onRemoveCallback?.Invoke(targetSlotIndex);
            Hide();
        }
        
        private void OnSwapClicked()
        {
            onSwapCallback?.Invoke(targetSlotIndex);
            Hide();
        }
        
        private void OnDestroy()
        {
            if (removeButton != null)
            {
                removeButton.onClick.RemoveListener(OnRemoveClicked);
            }
            
            if (swapButton != null)
            {
                swapButton.onClick.RemoveListener(OnSwapClicked);
            }
            
            if (cancelButton != null)
            {
                cancelButton.onClick.RemoveListener(Hide);
            }
        }
    }
}

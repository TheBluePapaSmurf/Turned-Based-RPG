using System.Collections.Generic;
using Soulcast.Combat.Core;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

namespace Soulcast.Combat.UI
{
    public class TurnOrderVisualizer : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private RectTransform container;
        [SerializeField] private CanvasGroup canvasGroup;

        [Header("Prefabs")]
        [SerializeField] private GameObject turnItemPrefab;

        [Header("Settings")]
        [SerializeField] private int maxDisplayedTurns = 10;
        [SerializeField] private float itemSpacing = 10f;
        [SerializeField] private float itemHeight = 80f;
        [SerializeField] private float updateAnimationDuration = 0.3f;
        [SerializeField] private Ease updateAnimationEase = Ease.OutCubic;

        [Header("Visual Feedback")]
        [SerializeField] private float currentTurnScale = 1.1f;
        [SerializeField] private Color currentTurnGlow = new Color(1f, 1f, 0.5f, 0.8f);
        [SerializeField] private Color upcomingTurnColor = new Color(1f, 1f, 1f, 0.6f);

        private CombatManager combatManager;
        private List<TurnOrderItem> turnItems = new List<TurnOrderItem>();
        private bool isInitialized = false;

        public void Initialize(CombatManager manager)
        {
            if (isInitialized)
            {
                Debug.LogWarning("[TurnOrderVisualizer] Already initialized");
                return;
            }

            combatManager = manager;
            isInitialized = true;

            if (canvasGroup != null)
            {
                canvasGroup.alpha = 0f;
                canvasGroup.DOFade(1f, 0.5f).SetEase(Ease.OutQuad);
            }

            Debug.Log("[TurnOrderVisualizer] Initialized");
        }

        public void UpdateTurnOrder()
        {
            if (!isInitialized || combatManager == null)
            {
                return;
            }

            var turnQueue = combatManager.GetTurnQueue();
            if (turnQueue == null || turnQueue.Count == 0)
            {
                return;
            }

            int displayCount = Mathf.Min(turnQueue.Count, maxDisplayedTurns);

            while (turnItems.Count < displayCount)
            {
                CreateTurnItem();
            }

            while (turnItems.Count > displayCount)
            {
                RemoveTurnItem(turnItems.Count - 1);
            }

            for (int i = 0; i < displayCount; i++)
            {
                var combatant = turnQueue[i];
                bool isCurrentTurn = i == 0;
                UpdateTurnItem(i, combatant, isCurrentTurn);
            }

            AnimateLayout();
        }

        private void CreateTurnItem()
        {
            if (turnItemPrefab == null || container == null)
            {
                Debug.LogError("[TurnOrderVisualizer] Missing prefab or container reference");
                return;
            }

            GameObject itemObj = Instantiate(turnItemPrefab, container);
            TurnOrderItem item = itemObj.GetComponent<TurnOrderItem>();

            if (item == null)
            {
                item = itemObj.AddComponent<TurnOrderItem>();
            }

            turnItems.Add(item);

            RectTransform rectTransform = itemObj.GetComponent<RectTransform>();
            if (rectTransform != null)
            {
                rectTransform.localScale = Vector3.one;
                
                int index = turnItems.Count - 1;
                float targetY = -index * (itemHeight + itemSpacing);
                rectTransform.anchoredPosition = new Vector2(rectTransform.anchoredPosition.x, targetY);
            }
        }

        private void RemoveTurnItem(int index)
        {
            if (index < 0 || index >= turnItems.Count)
            {
                return;
            }

            TurnOrderItem item = turnItems[index];
            turnItems.RemoveAt(index);

            if (item != null)
            {
                RectTransform rectTransform = item.GetComponent<RectTransform>();
                if (rectTransform != null)
                {
                    rectTransform.DOScale(Vector3.zero, updateAnimationDuration)
                        .SetEase(updateAnimationEase)
                        .OnComplete(() => 
                        {
                            if (item != null && item.gameObject != null)
                            {
                                Destroy(item.gameObject);
                            }
                        });
                }
                else
                {
                    Destroy(item.gameObject);
                }
            }
        }

        private void UpdateTurnItem(int index, CombatantController combatant, bool isCurrentTurn)
        {
            if (index < 0 || index >= turnItems.Count)
            {
                return;
            }

            TurnOrderItem item = turnItems[index];
            if (item != null)
            {
                item.UpdateDisplay(
                    combatant,
                    isCurrentTurn,
                    isCurrentTurn ? currentTurnScale : 1f,
                    isCurrentTurn ? currentTurnGlow : upcomingTurnColor
                );
            }
        }

        private void AnimateLayout()
        {
            for (int i = 0; i < turnItems.Count; i++)
            {
                TurnOrderItem item = turnItems[i];
                if (item == null)
                {
                    continue;
                }

                RectTransform rectTransform = item.GetComponent<RectTransform>();
                if (rectTransform == null)
                {
                    continue;
                }

                float targetY = -i * (itemHeight + itemSpacing);
                Vector2 targetPosition = new Vector2(rectTransform.anchoredPosition.x, targetY);

                rectTransform.DOAnchorPos(targetPosition, updateAnimationDuration)
                    .SetEase(updateAnimationEase);
            }
        }

        public void Show()
        {
            if (canvasGroup != null)
            {
                canvasGroup.DOFade(1f, 0.3f).SetEase(Ease.OutQuad);
            }
        }

        public void Hide()
        {
            if (canvasGroup != null)
            {
                canvasGroup.DOFade(0f, 0.3f).SetEase(Ease.OutQuad);
            }
        }

        private void OnDestroy()
        {
            foreach (var item in turnItems)
            {
                if (item != null && item.gameObject != null)
                {
                    Destroy(item.gameObject);
                }
            }
            turnItems.Clear();
        }
    }
}

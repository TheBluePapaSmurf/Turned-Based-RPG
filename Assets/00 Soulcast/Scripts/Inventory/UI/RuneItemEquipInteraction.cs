using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace Soulcast.Inventory.UI
{
    [RequireComponent(typeof(RuneItem))]
    [RequireComponent(typeof(Button))]
    [RequireComponent(typeof(CanvasGroup))]
    public class RuneItemEquipInteraction : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [Header("Double Click Settings")]
        [SerializeField] private float doubleClickTimeThreshold = 0.3f;

        [Header("Drag Settings")]
        [SerializeField] private float dragAlpha = 0.6f;

        private RuneItem runeItem;
        private Button button;
        private CanvasGroup canvasGroup;
        private float lastClickTime;
        
        private RectTransform dragRectTransform;
        private Canvas dragCanvas;
        private Transform originalParent;
        private int originalSiblingIndex;
        private Vector2 dragOffset;

        private void Awake()
        {
            runeItem = GetComponent<RuneItem>();
            button = GetComponent<Button>();
            canvasGroup = GetComponent<CanvasGroup>();
            dragRectTransform = GetComponent<RectTransform>();

            if (button != null)
            {
                button.onClick.AddListener(OnClick);
            }
        }

        private void Start()
        {
            dragCanvas = GetComponentInParent<Canvas>();
            if (dragCanvas == null)
            {
                Debug.LogWarning("[RuneItemEquipInteraction] No Canvas found in parent hierarchy!");
            }
        }

        private void OnClick()
        {
            if (runeItem == null || runeItem.RuneData == null)
            {
                return;
            }

            float currentTime = Time.realtimeSinceStartup;
            bool isDoubleClick = (currentTime - lastClickTime) < doubleClickTimeThreshold;

            if (isDoubleClick)
            {
                HandleDoubleClick();
                lastClickTime = 0f;
            }
            else
            {
                lastClickTime = currentTime;
            }
        }

        private void HandleDoubleClick()
        {
            Debug.Log($"[RuneItemEquipInteraction] Double click detected on rune: {runeItem.RuneData.RuneName}");

            RuneEquipManager equipManager = FindFirstObjectByType<RuneEquipManager>();
            if (equipManager != null)
            {
                equipManager.HandleRuneItemDoubleClick(runeItem.RuneData, runeItem.RuneInstanceId);
            }
            else
            {
                Debug.LogWarning("[RuneItemEquipInteraction] RuneEquipManager not found in scene. Make sure it exists when using rune equip functionality.");
            }
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (runeItem == null || runeItem.RuneData == null)
            {
                return;
            }

            Debug.Log($"[RuneItemEquipInteraction] Begin drag: {runeItem.RuneData.RuneName}");

            originalParent = dragRectTransform.parent;
            originalSiblingIndex = dragRectTransform.GetSiblingIndex();

            if (dragCanvas != null)
            {
                Vector3 worldPosition = dragRectTransform.position;
                
                dragRectTransform.SetParent(dragCanvas.transform);
                dragRectTransform.position = worldPosition;

                Vector2 localMousePosition;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    dragCanvas.transform as RectTransform,
                    eventData.position,
                    dragCanvas.worldCamera,
                    out localMousePosition
                );

                dragOffset = dragRectTransform.anchoredPosition - localMousePosition;
            }

            dragRectTransform.SetAsLastSibling();

            if (canvasGroup != null)
            {
                canvasGroup.alpha = dragAlpha;
                canvasGroup.blocksRaycasts = false;
            }
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (dragRectTransform != null && dragCanvas != null)
            {
                Vector2 position;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    dragCanvas.transform as RectTransform,
                    eventData.position,
                    dragCanvas.worldCamera,
                    out position
                );

                dragRectTransform.anchoredPosition = position + dragOffset;
            }
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            Debug.Log("[RuneItemEquipInteraction] End drag");

            if (canvasGroup != null)
            {
                canvasGroup.alpha = 1f;
                canvasGroup.blocksRaycasts = true;
            }

            bool droppedOnSlot = false;

            if (eventData.pointerEnter != null)
            {
                MonsterRuneSlot targetSlot = eventData.pointerEnter.GetComponent<MonsterRuneSlot>();
                if (targetSlot == null)
                {
                    targetSlot = eventData.pointerEnter.GetComponentInParent<MonsterRuneSlot>();
                }

                if (targetSlot != null)
                {
                    droppedOnSlot = true;
                    HandleDropOnSlot(targetSlot);
                }
            }

            if (!droppedOnSlot)
            {
                ReturnToOriginalPosition();
            }
        }

        private void HandleDropOnSlot(MonsterRuneSlot targetSlot)
        {
            Debug.Log($"[RuneItemEquipInteraction] Dropped on slot");

            RuneEquipManager equipManager = FindFirstObjectByType<RuneEquipManager>();
            if (equipManager != null)
            {
                equipManager.HandleRuneItemDoubleClick(runeItem.RuneData, runeItem.RuneInstanceId);
                Destroy(gameObject);
            }
            else
            {
                Debug.LogWarning("[RuneItemEquipInteraction] RuneEquipManager not found!");
                ReturnToOriginalPosition();
            }
        }

        private void ReturnToOriginalPosition()
        {
            if (originalParent != null)
            {
                dragRectTransform.SetParent(originalParent);
                dragRectTransform.SetSiblingIndex(originalSiblingIndex);
            }
        }

        private void OnDestroy()
        {
            if (button != null)
            {
                button.onClick.RemoveListener(OnClick);
            }
        }
    }
}

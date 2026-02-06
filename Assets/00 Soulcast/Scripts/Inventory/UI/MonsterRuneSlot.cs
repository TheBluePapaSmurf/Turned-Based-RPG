using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System;
using Soulcast.Combat.Data;
using Soulcast.Combat.Monsters;
using Soulcast.Inventory.Systems;

namespace Soulcast.Inventory.UI
{
    public class MonsterRuneSlot : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
    {
        public event Action OnSlotClicked;

        [Header("UI References")]
        [SerializeField] private Image runeIcon;
        [SerializeField] private Image slotBackground;
        [SerializeField] private TextMeshProUGUI slotNumberText;

        [Header("Databases")]
        [SerializeField] private RuneRarityDatabase rarityDatabase;
        [SerializeField] private RuneIconDatabase iconDatabase;

        [Header("Drag Settings")]
        [SerializeField] private GameObject dragPreviewPrefab;
        [SerializeField] private float dragAlpha = 0.6f;

        private RuneData currentRune;
        private int slotNumber;
        private GameObject dragPreviewInstance;
        private Canvas dragCanvas;
        private CanvasGroup dragPreviewCanvasGroup;
        private Vector2 dragOffset;

        public bool IsEmpty => currentRune == null;
        public RuneData CurrentRune => currentRune;
        public int SlotNumber => slotNumber;

        public void SetDragPreviewPrefab(GameObject prefab)
        {
            dragPreviewPrefab = prefab;
        }

        public void SetRune(RuneData rune, int slot)
        {
            currentRune = rune;
            slotNumber = slot;

            if (slotNumberText != null)
                slotNumberText.text = slot.ToString();

            if (rune == null)
            {
                ShowEmptyState();
            }
            else
            {
                ShowEquippedRune(rune);
            }
        }

        private void ShowEmptyState()
        {
            if (slotBackground != null)
                slotBackground.enabled = false;

            if (runeIcon != null)
                runeIcon.enabled = false;
        }

        private void ShowEquippedRune(RuneData rune)
        {
            if (slotBackground != null)
            {
                Sprite raritySprite = GetRarityBackground(rune.Slot, rune.Rarity);
                if (raritySprite != null)
                {
                    slotBackground.sprite = raritySprite;
                    slotBackground.enabled = true;
                }
                else
                {
                    slotBackground.enabled = false;
                }
            }

            if (runeIcon != null)
            {
                Sprite setIcon = GetRuneIcon(rune.SetType);
                if (setIcon != null)
                {
                    runeIcon.sprite = setIcon;
                    runeIcon.enabled = true;
                }
                else
                {
                    runeIcon.enabled = false;
                }
            }
        }

        private Sprite GetRarityBackground(RuneSlot slot, RuneRarity rarity)
        {
            if (rarityDatabase == null)
            {
                Debug.LogWarning("[MonsterRuneSlot] RuneRarityDatabase is not assigned!");
                return null;
            }

            return rarityDatabase.GetRarityBackground(slot, rarity);
        }

        private Sprite GetRuneIcon(RuneSetType setType)
        {
            if (iconDatabase == null)
            {
                Debug.LogWarning("[MonsterRuneSlot] RuneIconDatabase is not assigned!");
                return null;
            }

            return iconDatabase.GetIconForSet(setType);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!IsEmpty)
            {
                ShowRuneDetails();
            }
            
            OnSlotClicked?.Invoke();
        }

        private void ShowRuneDetails()
        {
            if (RuneDetailsPopup.Instance != null)
            {
                MonsterInstance currentMonster = GetCurrentMonster();
                string runeInstanceId = GetRuneInstanceId(currentRune);
                RuneDetailsPopup.Instance.ShowRuneDetails(currentRune, runeInstanceId, isEquipped: true, currentMonster);
            }
            else
            {
                Debug.LogWarning("[MonsterRuneSlot] RuneDetailsPopup.Instance is null. Make sure RuneDetailsPopup exists in the scene.");
            }
        }

        private string GetRuneInstanceId(RuneData rune)
        {
            if (rune == null || InventoryManager.Instance == null)
            {
                return string.Empty;
            }

            var allRunesWithIds = InventoryManager.Instance.GetAllRunesWithInstanceIds();
            foreach (var kvp in allRunesWithIds)
            {
                if (kvp.Value == rune)
                {
                    return kvp.Key;
                }
            }

            return string.Empty;
        }

        private MonsterInstance GetCurrentMonster()
        {
            RunePanelMonsterSelector selector = FindFirstObjectByType<RunePanelMonsterSelector>();
            
            if (selector != null)
            {
                return selector.GetCurrentlySelectedMonster();
            }

            return null;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (IsEmpty)
            {
                return;
            }

            Debug.Log($"[MonsterRuneSlot] Begin drag from slot {slotNumber}");

            dragCanvas = GetComponentInParent<Canvas>();
            if (dragCanvas == null)
            {
                Debug.LogWarning("[MonsterRuneSlot] No Canvas found!");
                return;
            }

            if (dragPreviewPrefab != null)
            {
                dragPreviewInstance = Instantiate(dragPreviewPrefab, dragCanvas.transform);
                
                dragPreviewCanvasGroup = dragPreviewInstance.GetComponent<CanvasGroup>();
                if (dragPreviewCanvasGroup == null)
                {
                    dragPreviewCanvasGroup = dragPreviewInstance.AddComponent<CanvasGroup>();
                }

                dragPreviewCanvasGroup.alpha = dragAlpha;
                dragPreviewCanvasGroup.blocksRaycasts = false;

                RuneItem previewRuneItem = dragPreviewInstance.GetComponent<RuneItem>();
                if (previewRuneItem != null)
                {
                    previewRuneItem.Setup(currentRune, "");
                }

                RectTransform previewRect = dragPreviewInstance.GetComponent<RectTransform>();
                if (previewRect != null)
                {
                    RectTransform slotRect = GetComponent<RectTransform>();
                    Vector3 worldPosition = slotRect.position;
                    
                    previewRect.position = worldPosition;

                    Vector2 localMousePosition;
                    RectTransformUtility.ScreenPointToLocalPointInRectangle(
                        dragCanvas.transform as RectTransform,
                        eventData.position,
                        dragCanvas.worldCamera,
                        out localMousePosition
                    );

                    dragOffset = previewRect.anchoredPosition - localMousePosition;
                }
            }
            else
            {
                Debug.LogWarning("[MonsterRuneSlot] dragPreviewPrefab is not assigned! Assign the RuneEquipItem prefab in the Inspector.");
            }

            if (slotBackground != null)
            {
                slotBackground.enabled = false;
            }
            if (runeIcon != null)
            {
                runeIcon.enabled = false;
            }
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (dragPreviewInstance != null)
            {
                RectTransform previewRect = dragPreviewInstance.GetComponent<RectTransform>();
                if (previewRect != null)
                {
                    Vector2 position;
                    RectTransformUtility.ScreenPointToLocalPointInRectangle(
                        dragCanvas.transform as RectTransform,
                        eventData.position,
                        dragCanvas.worldCamera,
                        out position
                    );

                    previewRect.anchoredPosition = position + dragOffset;
                }
            }
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (IsEmpty)
            {
                return;
            }

            Debug.Log("[MonsterRuneSlot] End drag");

            bool droppedSuccessfully = false;

            if (eventData.pointerEnter != null)
            {
                Transform dropTarget = eventData.pointerEnter.transform;
                if (IsDroppedOnInventoryArea(dropTarget))
                {
                    droppedSuccessfully = true;
                    UnequipRuneToInventory();
                }
            }

            if (dragPreviewInstance != null)
            {
                Destroy(dragPreviewInstance);
                dragPreviewInstance = null;
            }

            if (!droppedSuccessfully)
            {
                if (!IsEmpty)
                {
                    ShowEquippedRune(currentRune);
                }
            }
        }

        public void OnDrop(PointerEventData eventData)
        {
            Debug.Log($"[MonsterRuneSlot] OnDrop on slot {slotNumber}");

            GameObject draggedObject = eventData.pointerDrag;
            if (draggedObject == null)
            {
                return;
            }

            RuneItemEquipInteraction draggedRuneInteraction = draggedObject.GetComponent<RuneItemEquipInteraction>();
            if (draggedRuneInteraction != null)
            {
                Debug.Log("[MonsterRuneSlot] Dropped RuneItem detected, will be handled by RuneItemEquipInteraction");
            }
        }

        private bool IsDroppedOnInventoryArea(Transform dropTarget)
        {
            Transform current = dropTarget;
            while (current != null)
            {
                if (current.name.Contains("RuneGrid") || current.name.Contains("RuneList") || 
                    current.name.Contains("Inventory") || current.GetComponent<ScrollRect>() != null)
                {
                    return true;
                }
                current = current.parent;
            }
            return false;
        }

        private void UnequipRuneToInventory()
        {
            Debug.Log($"[MonsterRuneSlot] Unequipping rune from slot {slotNumber}");

            RuneEquipManager equipManager = FindFirstObjectByType<RuneEquipManager>();
            if (equipManager != null)
            {
                equipManager.UnequipRuneByDrag(slotNumber - 1);
            }
            else
            {
                Debug.LogWarning("[MonsterRuneSlot] RuneEquipManager not found!");
            }
        }
    }
}

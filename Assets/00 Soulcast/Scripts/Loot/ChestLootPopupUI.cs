using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Soulcast.Loot
{
    /// <summary>
    /// Manages the HUD popup that displays looted items from a chest.
    /// Spawns item rows from a prefab, then fades out after a duration.
    /// Positioned in the top-left corner of the HUD canvas.
    /// </summary>
    public class ChestLootPopupUI : MonoBehaviour
    {
        [Header("Item Display")]
        [Tooltip("Prefab for a single loot item row (must have ChestLootPopupItem component).")]
        [SerializeField] private ChestLootPopupItem itemRowPrefab;

        [Tooltip("Parent transform where item rows are instantiated.")]
        [SerializeField] private Transform itemRowContainer;

        [Header("Timing")]
        [Tooltip("How long the popup stays visible before fading out.")]
        [SerializeField] private float displayDuration = 4f;

        [Tooltip("How long the fade-out transition takes.")]
        [SerializeField] private float fadeOutDuration = 0.5f;

        private CanvasGroup canvasGroup;
        private Coroutine activeDisplayCoroutine;

        private void Awake()
        {
            canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }

            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;
        }

        /// <summary>Shows the loot popup with the given results, replacing any active display.</summary>
        public void ShowLootResults(List<LootResult> results)
        {
            if (results == null || results.Count == 0)
                return;

            // Stop any existing display
            if (activeDisplayCoroutine != null)
            {
                StopCoroutine(activeDisplayCoroutine);
            }

            ClearItemRows();
            SpawnItemRows(results);

            activeDisplayCoroutine = StartCoroutine(DisplayAndFadeCoroutine());
        }

        /// <summary>Clears all existing item rows from the container.</summary>
        private void ClearItemRows()
        {
            if (itemRowContainer == null) return;

            for (int i = itemRowContainer.childCount - 1; i >= 0; i--)
            {
                Destroy(itemRowContainer.GetChild(i).gameObject);
            }
        }

        /// <summary>Instantiates item row prefabs for each loot result.</summary>
        private void SpawnItemRows(List<LootResult> results)
        {
            if (itemRowPrefab == null || itemRowContainer == null)
            {
                Debug.LogWarning("[ChestLootPopupUI] Missing itemRowPrefab or itemRowContainer reference.");
                return;
            }

            foreach (LootResult result in results)
            {
                ChestLootPopupItem row = Instantiate(itemRowPrefab, itemRowContainer);
                row.Setup(result);
            }
        }

        /// <summary>Shows the popup at full alpha, waits, then fades it out.</summary>
        private IEnumerator DisplayAndFadeCoroutine()
        {
            // Fade in instantly
            canvasGroup.alpha = 1f;

            // Wait for display duration
            yield return new WaitForSeconds(displayDuration);

            // Fade out gradually
            float elapsedTime = 0f;
            while (elapsedTime < fadeOutDuration)
            {
                elapsedTime += Time.deltaTime;
                canvasGroup.alpha = 1f - (elapsedTime / fadeOutDuration);
                yield return null;
            }

            canvasGroup.alpha = 0f;
            ClearItemRows();

            activeDisplayCoroutine = null;
        }
    }
}

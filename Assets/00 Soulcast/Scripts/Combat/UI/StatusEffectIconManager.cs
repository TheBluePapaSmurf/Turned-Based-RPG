using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using Soulcast.Combat.Systems;

namespace Soulcast.Combat.UI
{
    public class StatusEffectIconManager : MonoBehaviour
    {
        [Header("Icon Settings")]
        [SerializeField] private GameObject iconPrefab;
        [SerializeField] private Transform iconContainer;
        [SerializeField] private float iconSpacing = 5f;

        [Header("Icon Paths")]
        [SerializeField] private string buffIconPath = "2D/Icons/Buffs/";
        [SerializeField] private string debuffIconPath = "2D/Icons/Debuffs/";

        private Dictionary<StatusEffectType, GameObject> activeIconObjects = new Dictionary<StatusEffectType, GameObject>();
        private Dictionary<StatusEffectType, Sprite> cachedIcons = new Dictionary<StatusEffectType, Sprite>();

        public void UpdateIcons(IReadOnlyList<StatusEffect> effects)
        {
            HashSet<StatusEffectType> currentEffectTypes = new HashSet<StatusEffectType>();

            foreach (var effect in effects)
            {
                currentEffectTypes.Add(effect.Type);

                if (!activeIconObjects.ContainsKey(effect.Type))
                {
                    CreateIconForEffect(effect);
                }
                else
                {
                    UpdateIconForEffect(effect);
                }
            }

            List<StatusEffectType> effectsToRemove = new List<StatusEffectType>();
            foreach (var kvp in activeIconObjects)
            {
                if (!currentEffectTypes.Contains(kvp.Key))
                {
                    effectsToRemove.Add(kvp.Key);
                }
            }

            foreach (var effectType in effectsToRemove)
            {
                RemoveIcon(effectType);
            }
        }

        private void CreateIconForEffect(StatusEffect effect)
        {
            if (iconPrefab == null || iconContainer == null)
            {
                Debug.LogWarning("StatusEffectIconManager: iconPrefab or iconContainer is not assigned");
                return;
            }

            Sprite icon = GetIconForEffect(effect.Type);
            if (icon == null)
            {
                Debug.LogWarning($"StatusEffectIconManager: Could not find icon for {effect.Type}");
                return;
            }

            GameObject iconObject = Instantiate(iconPrefab, iconContainer);
            Image iconImage = iconObject.GetComponent<Image>();
            
            if (iconImage != null)
            {
                iconImage.sprite = icon;
            }

            activeIconObjects[effect.Type] = iconObject;
            
            if (effect.StackCount > 1)
            {
                AddStackCountText(iconObject, effect.StackCount);
            }
        }

        private void UpdateIconForEffect(StatusEffect effect)
        {
            if (!activeIconObjects.TryGetValue(effect.Type, out GameObject iconObject))
                return;

            if (effect.StackCount > 1)
            {
                UpdateStackCountText(iconObject, effect.StackCount);
            }
            else
            {
                RemoveStackCountText(iconObject);
            }
        }

        private void RemoveIcon(StatusEffectType effectType)
        {
            if (activeIconObjects.TryGetValue(effectType, out GameObject iconObject))
            {
                Destroy(iconObject);
                activeIconObjects.Remove(effectType);
            }
        }

        private Sprite GetIconForEffect(StatusEffectType effectType)
        {
            if (cachedIcons.TryGetValue(effectType, out Sprite cachedIcon))
            {
                return cachedIcon;
            }

            string iconPath;
            if (effectType.IsBuff())
            {
                iconPath = buffIconPath + effectType.ToString();
            }
            else if (effectType.IsDebuff())
            {
                iconPath = debuffIconPath + effectType.ToString();
            }
            else
            {
                return null;
            }

            Sprite sprite = Resources.Load<Sprite>(iconPath);
            
            if (sprite != null)
            {
                cachedIcons[effectType] = sprite;
            }

            return sprite;
        }

        private void AddStackCountText(GameObject iconObject, int stackCount)
        {
            TMPro.TextMeshProUGUI stackText = iconObject.GetComponentInChildren<TMPro.TextMeshProUGUI>();
            
            if (stackText == null)
            {
                GameObject textObject = new GameObject("StackCount");
                textObject.transform.SetParent(iconObject.transform, false);
                
                stackText = textObject.AddComponent<TMPro.TextMeshProUGUI>();
                stackText.fontSize = 14;
                stackText.alignment = TMPro.TextAlignmentOptions.BottomRight;
                stackText.color = Color.white;
                
                RectTransform rectTransform = textObject.GetComponent<RectTransform>();
                rectTransform.anchorMin = Vector2.zero;
                rectTransform.anchorMax = Vector2.one;
                rectTransform.offsetMin = Vector2.zero;
                rectTransform.offsetMax = Vector2.zero;
            }

            stackText.text = stackCount.ToString();
        }

        private void UpdateStackCountText(GameObject iconObject, int stackCount)
        {
            TMPro.TextMeshProUGUI stackText = iconObject.GetComponentInChildren<TMPro.TextMeshProUGUI>();
            if (stackText != null)
            {
                stackText.text = stackCount.ToString();
            }
            else
            {
                AddStackCountText(iconObject, stackCount);
            }
        }

        private void RemoveStackCountText(GameObject iconObject)
        {
            TMPro.TextMeshProUGUI stackText = iconObject.GetComponentInChildren<TMPro.TextMeshProUGUI>();
            if (stackText != null)
            {
                Destroy(stackText.gameObject);
            }
        }

        public void ClearAllIcons()
        {
            foreach (var iconObject in activeIconObjects.Values)
            {
                if (iconObject != null)
                {
                    Destroy(iconObject);
                }
            }
            activeIconObjects.Clear();
        }

        private void OnDestroy()
        {
            ClearAllIcons();
        }
    }
}

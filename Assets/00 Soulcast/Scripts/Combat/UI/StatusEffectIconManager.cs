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
        [SerializeField] private string buffIconPath = "2D/Buffs/";
        [SerializeField] private string debuffIconPath = "2D/Debuffs/";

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
            
            UpdateIconText(iconObject, effect);
        }

        private void UpdateIconForEffect(StatusEffect effect)
        {
            if (!activeIconObjects.TryGetValue(effect.Type, out GameObject iconObject))
                return;

            UpdateIconText(iconObject, effect);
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
            if (effectType == StatusEffectType.Status_1 || effectType == StatusEffectType.Status_2 || effectType == StatusEffectType.Status_3)
            {
                // Momentum icons are in the root or a specific folder, based on the name
                iconPath = buffIconPath + effectType.ToString();
            }
            else if (effectType.IsBuff())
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

        private void UpdateIconText(GameObject iconObject, StatusEffect effect)
        {
            TMPro.TextMeshProUGUI durationText = null;
            TMPro.TextMeshProUGUI stackText = null;

            TMPro.TextMeshProUGUI[] texts = iconObject.GetComponentsInChildren<TMPro.TextMeshProUGUI>();
            foreach (var text in texts)
            {
                if (text.gameObject.name == "DurationText")
                {
                    durationText = text;
                }
                else if (text.gameObject.name == "StackText")
                {
                    stackText = text;
                }
            }

            if (durationText == null)
            {
                GameObject durationObject = new GameObject("DurationText");
                durationObject.transform.SetParent(iconObject.transform, false);
                
                durationText = durationObject.AddComponent<TMPro.TextMeshProUGUI>();
                durationText.fontSize = 12;
                durationText.alignment = TMPro.TextAlignmentOptions.TopLeft;
                durationText.color = Color.white;
                durationText.fontStyle = TMPro.FontStyles.Bold;
                
                durationText.fontSharedMaterial = new Material(durationText.fontSharedMaterial);
                durationText.fontSharedMaterial.EnableKeyword("UNDERLAY_ON");
                durationText.fontSharedMaterial.SetColor("_UnderlayColor", Color.black);
                durationText.fontSharedMaterial.SetFloat("_UnderlaySoftness", 0f);
                durationText.fontSharedMaterial.SetFloat("_UnderlayOffsetX", 0.5f);
                durationText.fontSharedMaterial.SetFloat("_UnderlayOffsetY", -0.5f);
                durationText.fontSharedMaterial.SetFloat("_UnderlayDilate", 0f);
                
                RectTransform rectTransform = durationObject.GetComponent<RectTransform>();
                rectTransform.anchorMin = Vector2.zero;
                rectTransform.anchorMax = Vector2.one;
                rectTransform.offsetMin = new Vector2(2, 2);
                rectTransform.offsetMax = new Vector2(-2, -2);
            }

            // Don't show duration for Momentum Status effects (infinite/99 turns)
            if (effect.Type == StatusEffectType.Status_1 || effect.Type == StatusEffectType.Status_2 || effect.Type == StatusEffectType.Status_3)
            {
                if (durationText != null) durationText.text = "";
            }
            else
            {
                if (durationText != null) durationText.text = effect.RemainingTurns.ToString();
            }

            if (effect.StackCount > 1)
            {
                if (stackText == null)
                {
                    GameObject stackObject = new GameObject("StackText");
                    stackObject.transform.SetParent(iconObject.transform, false);
                    
                    stackText = stackObject.AddComponent<TMPro.TextMeshProUGUI>();
                    stackText.fontSize = 12;
                    stackText.alignment = TMPro.TextAlignmentOptions.BottomRight;
                    stackText.color = Color.yellow;
                    stackText.fontStyle = TMPro.FontStyles.Bold;
                    
                    stackText.fontSharedMaterial = new Material(stackText.fontSharedMaterial);
                    stackText.fontSharedMaterial.EnableKeyword("UNDERLAY_ON");
                    stackText.fontSharedMaterial.SetColor("_UnderlayColor", Color.black);
                    stackText.fontSharedMaterial.SetFloat("_UnderlaySoftness", 0f);
                    stackText.fontSharedMaterial.SetFloat("_UnderlayOffsetX", 0.5f);
                    stackText.fontSharedMaterial.SetFloat("_UnderlayOffsetY", -0.5f);
                    stackText.fontSharedMaterial.SetFloat("_UnderlayDilate", 0f);
                    
                    RectTransform rectTransform = stackObject.GetComponent<RectTransform>();
                    rectTransform.anchorMin = Vector2.zero;
                    rectTransform.anchorMax = Vector2.one;
                    rectTransform.offsetMin = new Vector2(2, 2);
                    rectTransform.offsetMax = new Vector2(-2, -2);
                }
                
                stackText.text = $"x{effect.StackCount}";
            }
            else
            {
                if (stackText != null)
                {
                    Destroy(stackText.gameObject);
                }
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

using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Soulcast.UI
{
    public class ResponsiveUIElement : MonoBehaviour
    {
        [Header("Scale Settings")]
        [SerializeField] private Vector3 mobileScale = Vector3.one;
        [SerializeField] private Vector3 tabletScale = Vector3.one;
        [SerializeField] private Vector3 desktopScale = Vector3.one;

        [Header("Font Size Settings (TextMeshPro)")]
        [SerializeField] private bool adjustFontSize = false;
        [SerializeField] private float mobileFontSize = 24f;
        [SerializeField] private float tabletFontSize = 32f;
        [SerializeField] private float desktopFontSize = 40f;

        [Header("Position Offset")]
        [SerializeField] private bool adjustPosition = false;
        [SerializeField] private Vector2 mobilePositionOffset = Vector2.zero;
        [SerializeField] private Vector2 tabletPositionOffset = Vector2.zero;
        [SerializeField] private Vector2 desktopPositionOffset = Vector2.zero;

        [Header("Layout Settings")]
        [SerializeField] private bool adjustSpacing = false;
        [SerializeField] private float mobileSpacing = 10f;
        [SerializeField] private float tabletSpacing = 15f;
        [SerializeField] private float desktopSpacing = 20f;

        private ResponsiveUIScaler responsiveScaler;
        private RectTransform rectTransform;
        private TextMeshProUGUI textMeshPro;
        private Text legacyText;
        private HorizontalOrVerticalLayoutGroup layoutGroup;
        private DeviceType currentDeviceType;
        private Vector2 originalAnchoredPosition;

        private void Awake()
        {
            CacheComponents();
            FindResponsiveScaler();
        }

        private void Start()
        {
            originalAnchoredPosition = rectTransform.anchoredPosition;
            ApplyResponsiveSettings();
        }

        private void Update()
        {
            CheckForDeviceTypeChange();
        }

        private void CacheComponents()
        {
            rectTransform = GetComponent<RectTransform>();
            textMeshPro = GetComponent<TextMeshProUGUI>();
            legacyText = GetComponent<Text>();
            layoutGroup = GetComponent<HorizontalOrVerticalLayoutGroup>();
        }

        private void FindResponsiveScaler()
        {
            Canvas parentCanvas = GetComponentInParent<Canvas>();
            
            if (parentCanvas != null)
            {
                responsiveScaler = parentCanvas.GetComponent<ResponsiveUIScaler>();
            }

            if (responsiveScaler == null)
            {
                Debug.LogWarning($"ResponsiveUIElement on {gameObject.name} could not find ResponsiveUIScaler in parent Canvas. " +
                                 "Please add ResponsiveUIScaler to your Canvas.");
            }
        }

        private void CheckForDeviceTypeChange()
        {
            if (responsiveScaler == null) return;

            DeviceType detectedDeviceType = responsiveScaler.GetCurrentDeviceType();

            if (detectedDeviceType != currentDeviceType)
            {
                currentDeviceType = detectedDeviceType;
                ApplyResponsiveSettings();
            }
        }

        private void ApplyResponsiveSettings()
        {
            if (responsiveScaler == null) return;

            DeviceType deviceType = responsiveScaler.GetCurrentDeviceType();

            ApplyScaleForDeviceType(deviceType);

            if (adjustFontSize)
            {
                ApplyFontSizeForDeviceType(deviceType);
            }

            if (adjustPosition)
            {
                ApplyPositionForDeviceType(deviceType);
            }

            if (adjustSpacing && layoutGroup != null)
            {
                ApplySpacingForDeviceType(deviceType);
            }
        }

        private void ApplyScaleForDeviceType(DeviceType deviceType)
        {
            Vector3 targetScale = deviceType switch
            {
                DeviceType.Mobile => mobileScale,
                DeviceType.Tablet => tabletScale,
                DeviceType.Desktop => desktopScale,
                _ => Vector3.one
            };

            transform.localScale = targetScale;
        }

        private void ApplyFontSizeForDeviceType(DeviceType deviceType)
        {
            float targetFontSize = deviceType switch
            {
                DeviceType.Mobile => mobileFontSize,
                DeviceType.Tablet => tabletFontSize,
                DeviceType.Desktop => desktopFontSize,
                _ => 24f
            };

            if (textMeshPro != null)
            {
                textMeshPro.fontSize = targetFontSize;
            }
            else if (legacyText != null)
            {
                legacyText.fontSize = Mathf.RoundToInt(targetFontSize);
            }
        }

        private void ApplyPositionForDeviceType(DeviceType deviceType)
        {
            Vector2 offset = deviceType switch
            {
                DeviceType.Mobile => mobilePositionOffset,
                DeviceType.Tablet => tabletPositionOffset,
                DeviceType.Desktop => desktopPositionOffset,
                _ => Vector2.zero
            };

            rectTransform.anchoredPosition = originalAnchoredPosition + offset;
        }

        private void ApplySpacingForDeviceType(DeviceType deviceType)
        {
            float spacing = deviceType switch
            {
                DeviceType.Mobile => mobileSpacing,
                DeviceType.Tablet => tabletSpacing,
                DeviceType.Desktop => desktopSpacing,
                _ => 10f
            };

            layoutGroup.spacing = spacing;
        }

        public void SetMobileScale(Vector3 scale)
        {
            mobileScale = scale;
            
            if (currentDeviceType == DeviceType.Mobile)
            {
                ApplyResponsiveSettings();
            }
        }

        public void SetTabletScale(Vector3 scale)
        {
            tabletScale = scale;
            
            if (currentDeviceType == DeviceType.Tablet)
            {
                ApplyResponsiveSettings();
            }
        }

        public void SetDesktopScale(Vector3 scale)
        {
            desktopScale = scale;
            
            if (currentDeviceType == DeviceType.Desktop)
            {
                ApplyResponsiveSettings();
            }
        }
    }
}

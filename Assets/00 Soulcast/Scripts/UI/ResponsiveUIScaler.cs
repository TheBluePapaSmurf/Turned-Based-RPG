using UnityEngine;
using UnityEngine.UI;

namespace Soulcast.UI
{
    public enum DeviceType
    {
        Mobile,
        Tablet,
        Desktop
    }

    [RequireComponent(typeof(CanvasScaler))]
    public class ResponsiveUIScaler : MonoBehaviour
    {
        [Header("Screen Width Breakpoints (Landscape)")]
        [SerializeField] private float mobileMaxWidth = 1024f;
        [SerializeField] private float tabletMaxWidth = 1920f;

        [Header("Reference Resolution per Device")]
        [SerializeField] private Vector2 mobileReferenceResolution = new Vector2(1024f, 576f);
        [SerializeField] private Vector2 tabletReferenceResolution = new Vector2(1920f, 1080f);
        [SerializeField] private Vector2 desktopReferenceResolution = new Vector2(2560f, 1440f);

        [Header("Match Width or Height")]
        [SerializeField] private float mobileMatchValue = 0.5f;
        [SerializeField] private float tabletMatchValue = 0.5f;
        [SerializeField] private float desktopMatchValue = 0.5f;

        [Header("Scale Factors")]
        [SerializeField] private float mobileScaleFactor = 1.0f;
        [SerializeField] private float tabletScaleFactor = 1.0f;
        [SerializeField] private float desktopScaleFactor = 1.0f;

        [Header("Debug")]
        [SerializeField] private bool showDebugInfo = false;

        private CanvasScaler canvasScaler;
        private DeviceType currentDeviceType;
        private Vector2 lastScreenSize;

        private void Awake()
        {
            canvasScaler = GetComponent<CanvasScaler>();
            UpdateCanvasScaler();
        }

        private void Update()
        {
            CheckForScreenSizeChange();
        }

        private void CheckForScreenSizeChange()
        {
            Vector2 currentScreenSize = new Vector2(Screen.width, Screen.height);

            if (currentScreenSize != lastScreenSize)
            {
                lastScreenSize = currentScreenSize;
                UpdateCanvasScaler();
            }
        }

        private void UpdateCanvasScaler()
        {
            DeviceType detectedDeviceType = DetectDeviceType();

            if (detectedDeviceType != currentDeviceType || lastScreenSize == Vector2.zero)
            {
                currentDeviceType = detectedDeviceType;
                ApplyCanvasScalerSettings();

                if (showDebugInfo)
                {
                    LogDeviceInfo();
                }
            }
        }

        private DeviceType DetectDeviceType()
        {
            float screenWidth = Screen.width;

            if (screenWidth <= mobileMaxWidth)
            {
                return DeviceType.Mobile;
            }
            else if (screenWidth <= tabletMaxWidth)
            {
                return DeviceType.Tablet;
            }
            else
            {
                return DeviceType.Desktop;
            }
        }

        private void ApplyCanvasScalerSettings()
        {
            canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;

            switch (currentDeviceType)
            {
                case DeviceType.Mobile:
                    ApplyMobileSettings();
                    break;

                case DeviceType.Tablet:
                    ApplyTabletSettings();
                    break;

                case DeviceType.Desktop:
                    ApplyDesktopSettings();
                    break;
            }
        }

        private void ApplyMobileSettings()
        {
            canvasScaler.referenceResolution = mobileReferenceResolution;
            canvasScaler.matchWidthOrHeight = mobileMatchValue;
            canvasScaler.scaleFactor = mobileScaleFactor;
        }

        private void ApplyTabletSettings()
        {
            canvasScaler.referenceResolution = tabletReferenceResolution;
            canvasScaler.matchWidthOrHeight = tabletMatchValue;
            canvasScaler.scaleFactor = tabletScaleFactor;
        }

        private void ApplyDesktopSettings()
        {
            canvasScaler.referenceResolution = desktopReferenceResolution;
            canvasScaler.matchWidthOrHeight = desktopMatchValue;
            canvasScaler.scaleFactor = desktopScaleFactor;
        }

        private void LogDeviceInfo()
        {
            Debug.Log($"Responsive UI - Device: {currentDeviceType}, " +
                      $"Screen: {Screen.width}x{Screen.height}, " +
                      $"Reference: {canvasScaler.referenceResolution}");
        }

        public DeviceType GetCurrentDeviceType()
        {
            return currentDeviceType;
        }

        public float GetCurrentScaleFactor()
        {
            switch (currentDeviceType)
            {
                case DeviceType.Mobile:
                    return mobileScaleFactor;
                case DeviceType.Tablet:
                    return tabletScaleFactor;
                case DeviceType.Desktop:
                    return desktopScaleFactor;
                default:
                    return 1.0f;
            }
        }
    }
}

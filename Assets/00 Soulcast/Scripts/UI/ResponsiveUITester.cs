using UnityEngine;

namespace Soulcast.UI
{
    public class ResponsiveUITester : MonoBehaviour
    {
        [Header("Test Resolutions (Landscape)")]
        [SerializeField] private Vector2Int mobileResolution = new Vector2Int(1024, 576);
        [SerializeField] private Vector2Int tabletResolution = new Vector2Int(1920, 1080);
        [SerializeField] private Vector2Int desktopResolution = new Vector2Int(2560, 1440);

        [Header("Quick Test Buttons")]
        [SerializeField] private KeyCode testMobileKey = KeyCode.Alpha1;
        [SerializeField] private KeyCode testTabletKey = KeyCode.Alpha2;
        [SerializeField] private KeyCode testDesktopKey = KeyCode.Alpha3;

        [Header("Info")]
        [SerializeField] private bool showCurrentResolution = true;

        private void Update()
        {
            HandleTestInput();

            if (showCurrentResolution && Input.anyKeyDown)
            {
                DisplayCurrentResolution();
            }
        }

        private void HandleTestInput()
        {
            if (Input.GetKeyDown(testMobileKey))
            {
                SetResolution(mobileResolution, "Mobile");
            }
            else if (Input.GetKeyDown(testTabletKey))
            {
                SetResolution(tabletResolution, "Tablet");
            }
            else if (Input.GetKeyDown(testDesktopKey))
            {
                SetResolution(desktopResolution, "Desktop");
            }
        }

        private void SetResolution(Vector2Int resolution, string deviceName)
        {
            Screen.SetResolution(resolution.x, resolution.y, Screen.fullScreenMode);
            Debug.Log($"Resolution changed to {deviceName}: {resolution.x}x{resolution.y}");
        }

        private void DisplayCurrentResolution()
        {
            Debug.Log($"Current Resolution: {Screen.width}x{Screen.height}");
        }

        private void OnGUI()
        {
            if (!showCurrentResolution) return;

            GUIStyle style = new GUIStyle(GUI.skin.label);
            style.fontSize = 14;
            style.normal.textColor = Color.white;
            style.alignment = TextAnchor.UpperLeft;

            string info = $"Resolution: {Screen.width}x{Screen.height}\n" +
                          $"Press {testMobileKey} for Mobile\n" +
                          $"Press {testTabletKey} for Tablet\n" +
                          $"Press {testDesktopKey} for Desktop";

            GUI.Label(new Rect(10, 10, 300, 100), info, style);
        }
    }
}

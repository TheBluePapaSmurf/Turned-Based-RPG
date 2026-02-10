using UnityEngine;
using UnityEngine.Events;
using System.Collections;

namespace Soulcast.CharacterCustomization
{
    public class CharacterPortraitCapture : MonoBehaviour
    {
        [Header("Capture Settings")]
        [SerializeField] private UnityEngine.Camera portraitCamera;
        [SerializeField] private Transform characterTarget;
        [SerializeField] private int portraitWidth = 512;
        [SerializeField] private int portraitHeight = 512;
        
        [Header("Camera Positioning")]
        [SerializeField] private Vector3 cameraOffset = new Vector3(0f, 1.5f, 2f);
        [SerializeField] private Vector3 targetLookOffset = new Vector3(0f, 1.3f, 0f);
        
        [Header("Lighting")]
        [SerializeField] private UnityEngine.Light portraitLight;
        [SerializeField] private bool createTemporaryLight = true;
        
        [Header("Events")]
        public UnityEvent<Sprite> onPortraitCaptured;
        
        private Sprite capturedPortrait;
        private bool isCapturing = false;

        private void OnValidate()
        {
            if (portraitCamera == null)
            {
                portraitCamera = GetComponent<UnityEngine.Camera>();
            }
        }

        public void CapturePortrait()
        {
            if (isCapturing)
            {
                Debug.LogWarning("[CharacterPortraitCapture] Already capturing portrait!");
                return;
            }

            if (characterTarget == null)
            {
                Debug.LogError("[CharacterPortraitCapture] Character target is not assigned!");
                return;
            }

            StartCoroutine(CapturePortraitCoroutine());
        }

        private IEnumerator CapturePortraitCoroutine()
        {
            isCapturing = true;

            if (portraitCamera == null)
            {
                Debug.LogError("[CharacterPortraitCapture] Portrait camera is not assigned!");
                isCapturing = false;
                yield break;
            }

            bool wasEnabled = portraitCamera.enabled;
            Vector3 originalCameraPosition = portraitCamera.transform.position;
            Quaternion originalCameraRotation = portraitCamera.transform.rotation;
            RenderTexture originalTargetTexture = portraitCamera.targetTexture;
            Quaternion originalCharacterRotation = characterTarget.rotation;
            
            UnityEngine.Light tempLight = SetupLighting();

            Vector3 targetPosition = characterTarget.position + targetLookOffset;
            Vector3 cameraPosition = targetPosition + cameraOffset;
            portraitCamera.transform.position = cameraPosition;
            portraitCamera.transform.LookAt(targetPosition);
            
            characterTarget.rotation = Quaternion.Euler(0, 180, 0);
            
            Debug.Log($"[CharacterPortraitCapture] Camera positioned at {cameraPosition}, looking at {targetPosition}");
            Debug.Log($"[CharacterPortraitCapture] Character at {characterTarget.position}, layer: {LayerMask.LayerToName(characterTarget.gameObject.layer)}");
            Debug.Log($"[CharacterPortraitCapture] Character rotated to face camera (Y=180)");
            
            portraitCamera.enabled = true;

            yield return new WaitForEndOfFrame();

            RenderTexture renderTexture = new RenderTexture(portraitWidth, portraitHeight, 24, RenderTextureFormat.ARGB32);
            renderTexture.Create();
            
            Debug.Log($"[CharacterPortraitCapture] RenderTexture created: {renderTexture.width}x{renderTexture.height}");
            
            RenderTexture previousActive = RenderTexture.active;
            
            portraitCamera.targetTexture = renderTexture;
            RenderTexture.active = renderTexture;

            portraitCamera.Render();
            
            Debug.Log("[CharacterPortraitCapture] Camera.Render() called");

            Texture2D portrait = new Texture2D(portraitWidth, portraitHeight, TextureFormat.RGB24, false);
            portrait.ReadPixels(new Rect(0, 0, portraitWidth, portraitHeight), 0, 0);
            portrait.Apply();
            
            Color centerPixel = portrait.GetPixel(portraitWidth / 2, portraitHeight / 2);
            Debug.Log($"[CharacterPortraitCapture] Center pixel color: {centerPixel}");

            portraitCamera.targetTexture = originalTargetTexture;
            RenderTexture.active = previousActive;
            portraitCamera.transform.position = originalCameraPosition;
            portraitCamera.transform.rotation = originalCameraRotation;
            portraitCamera.enabled = wasEnabled;
            characterTarget.rotation = originalCharacterRotation;
            
            renderTexture.Release();
            Destroy(renderTexture);

            capturedPortrait = Sprite.Create(
                portrait,
                new Rect(0, 0, portrait.width, portrait.height),
                new Vector2(0.5f, 0.5f),
                100f
            );
            capturedPortrait.name = "PlayerPortrait";

            if (tempLight != null)
            {
                Destroy(tempLight.gameObject);
            }

            Debug.Log($"[CharacterPortraitCapture] Portrait captured successfully: {portraitWidth}x{portraitHeight}");
            
            onPortraitCaptured?.Invoke(capturedPortrait);
            
            isCapturing = false;
        }

        private UnityEngine.Camera SetupTemporaryCamera()
        {
            GameObject cameraObj = new GameObject("PortraitCamera_Temp");
            UnityEngine.Camera captureCamera = cameraObj.AddComponent<UnityEngine.Camera>();
            captureCamera.clearFlags = CameraClearFlags.SolidColor;
            captureCamera.backgroundColor = new Color(0.1f, 0.1f, 0.15f, 1f);
            captureCamera.cullingMask = -1;
            captureCamera.fieldOfView = 30f;
            captureCamera.nearClipPlane = 0.1f;
            captureCamera.farClipPlane = 100f;
            captureCamera.depth = 100;

            Debug.Log($"[CharacterPortraitCapture] Temporary camera created");

            return captureCamera;
        }

        private UnityEngine.Light SetupLighting()
        {
            if (portraitLight != null)
            {
                return null;
            }

            if (!createTemporaryLight)
            {
                return null;
            }

            GameObject lightObj = new GameObject("PortraitLight_Temp");
            UnityEngine.Light tempLight = lightObj.AddComponent<UnityEngine.Light>();
            tempLight.type = LightType.Directional;
            tempLight.color = Color.white;
            tempLight.intensity = 2f;
            tempLight.shadows = LightShadows.None;
            tempLight.cullingMask = -1;
            
            Vector3 targetPosition = characterTarget.position + targetLookOffset;
            tempLight.transform.position = targetPosition + new Vector3(1f, 2f, 2f);
            tempLight.transform.LookAt(targetPosition);

            Debug.Log($"[CharacterPortraitCapture] Temporary light created at {tempLight.transform.position}");

            return tempLight;
        }

        private void CleanupTemporaryObjects(UnityEngine.Camera captureCamera, UnityEngine.Light tempLight)
        {
            if (portraitCamera == null && captureCamera != null)
            {
                Destroy(captureCamera.gameObject);
            }

            if (tempLight != null)
            {
                Destroy(tempLight.gameObject);
            }
        }

        public Sprite GetCapturedPortrait()
        {
            return capturedPortrait;
        }

        public bool IsCapturing()
        {
            return isCapturing;
        }

        public void SetCharacterTarget(Transform target)
        {
            characterTarget = target;
        }
    }
}

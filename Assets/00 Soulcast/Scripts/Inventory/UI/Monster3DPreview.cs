using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Soulcast.Combat.Monsters;
using Soulcast.CharacterCustomization;
using Soulcast.SaveSystem;

namespace Soulcast.Inventory.UI
{
    public class Monster3DPreview : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
    {
        [Header("Render Setup")]
        [SerializeField] private RawImage previewDisplay;
        [SerializeField] private UnityEngine.Camera previewCamera;
        [SerializeField] private Transform modelSpawnPoint;
        [SerializeField] private RenderTexture renderTexture;
        [SerializeField] private int renderTextureResolution = 1024;

        [Header("Camera Settings")]
        [SerializeField] private Vector3 cameraOffset = new Vector3(0, 1, -3);
        [SerializeField] private float cameraFieldOfView = 30f;
        [SerializeField] private LayerMask previewLayer;

        [Header("Model Settings")]
        [SerializeField] private Vector3 modelRotation = new Vector3(0, 180, 0);
        [SerializeField] private float modelScale = 1f;

        [Header("Mouse Rotation")]
        [SerializeField] private bool enableMouseRotation = true;
        [SerializeField] private float rotationSensitivity = 0.5f;
        [SerializeField] private bool invertRotation = false;

        private GameObject currentModelInstance;
        private MonsterInstance currentMonster;
        private bool isDragging = false;
        private float currentYRotation = 0f;

        private void Start()
        {
            SetupPreviewCamera();
            
            if (previewDisplay != null)
            {
                previewDisplay.raycastTarget = true;
            }
        }

        private void Update()
        {
        }

        private void SetupPreviewCamera()
        {
            if (previewCamera == null)
            {
                Debug.LogError("[Monster3DPreview] Preview camera not assigned!");
                return;
            }

            if (renderTexture == null)
            {
                renderTexture = new RenderTexture(
                    renderTextureResolution, 
                    renderTextureResolution, 
                    16, 
                    RenderTextureFormat.ARGB32
                );
                renderTexture.antiAliasing = 4;
                renderTexture.Create();
            }

            previewCamera.targetTexture = renderTexture;
            previewCamera.fieldOfView = cameraFieldOfView;
            previewCamera.clearFlags = CameraClearFlags.SolidColor;
            previewCamera.backgroundColor = new Color(0f, 0f, 0f, 0f);

            if (previewLayer.value != 0)
            {
                previewCamera.cullingMask = previewLayer;
            }

            if (previewDisplay != null)
            {
                previewDisplay.texture = renderTexture;
            }

            previewCamera.enabled = true;

            Debug.Log($"[Monster3DPreview] Preview camera setup complete ({renderTextureResolution}x{renderTextureResolution})");
        }

        public void ShowMonster(MonsterInstance monster)
        {
            if (monster == null)
            {
                ClearPreview();
                return;
            }

            currentMonster = monster;

            ClearPreview();

            if (monster.MonsterData.ModelPrefab == null)
            {
                Debug.LogWarning($"[Monster3DPreview] No model prefab for {monster.MonsterName}");
                return;
            }

            if (modelSpawnPoint == null)
            {
                Debug.LogError("[Monster3DPreview] Model spawn point not assigned!");
                return;
            }

            currentModelInstance = Instantiate(
                monster.MonsterData.ModelPrefab,
                modelSpawnPoint.position,
                Quaternion.Euler(modelRotation)
            );

            currentModelInstance.transform.SetParent(modelSpawnPoint);
            currentModelInstance.transform.localScale = Vector3.one * modelScale;

            currentYRotation = modelRotation.y;

            if (previewLayer.value != 0)
            {
                SetLayerRecursively(currentModelInstance, LayerMaskToLayer(previewLayer));
            }

            if (monster.IsPlayerCharacter)
            {
                ApplyPlayerCustomization(currentModelInstance);
            }

            Animator animator = currentModelInstance.GetComponent<Animator>();
            if (animator != null)
            {
                animator.updateMode = AnimatorUpdateMode.Normal;
                animator.SetTrigger("Idle");
            }

            Debug.Log($"[Monster3DPreview] Showing 3D model for {monster.MonsterName}");
        }

        private void ApplyPlayerCustomization(GameObject playerModel)
        {
            if (SaveManager.Instance == null)
            {
                Debug.LogWarning("[Monster3DPreview] SaveManager not found, cannot apply player customization");
                return;
            }

            SaveData saveData = SaveManager.Instance.GetCurrentSaveData();
            if (saveData == null || saveData.playerCharacter == null)
            {
                Debug.LogWarning("[Monster3DPreview] No player character data found");
                return;
            }

            CharacterCustomizer customizer = playerModel.GetComponent<CharacterCustomizer>();
            if (customizer != null)
            {
                CharacterAppearanceData appearance = saveData.playerCharacter.ToCharacterAppearanceData();
                customizer.ApplyAppearance(appearance);
                Debug.Log("[Monster3DPreview] Applied player customization to preview model");
            }
            else
            {
                Debug.LogWarning("[Monster3DPreview] CharacterCustomizer component not found on player model");
            }
        }

        public void ClearPreview()
        {
            if (currentModelInstance != null)
            {
                Destroy(currentModelInstance);
                currentModelInstance = null;
            }

            currentMonster = null;
            isDragging = false;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (enableMouseRotation && currentModelInstance != null)
            {
                isDragging = true;
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            isDragging = false;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!enableMouseRotation || !isDragging || currentModelInstance == null)
                return;

            float rotationAmount = eventData.delta.x * rotationSensitivity;
            
            if (invertRotation)
                rotationAmount = -rotationAmount;

            currentYRotation += rotationAmount;

            currentModelInstance.transform.rotation = Quaternion.Euler(
                modelRotation.x, 
                currentYRotation, 
                modelRotation.z
            );
        }

        private void SetLayerRecursively(GameObject obj, int layer)
        {
            obj.layer = layer;
            foreach (Transform child in obj.transform)
            {
                SetLayerRecursively(child.gameObject, layer);
            }
        }

        private int LayerMaskToLayer(LayerMask layerMask)
        {
            int layerNumber = 0;
            int layer = layerMask.value;
            while (layer > 1)
            {
                layer = layer >> 1;
                layerNumber++;
            }
            return layerNumber;
        }

        public void SetRotationSensitivity(float sensitivity)
        {
            rotationSensitivity = sensitivity;
        }

        public void SetMouseRotationEnabled(bool enabled)
        {
            enableMouseRotation = enabled;
        }

        public void ResetRotation()
        {
            currentYRotation = modelRotation.y;
            if (currentModelInstance != null)
            {
                currentModelInstance.transform.rotation = Quaternion.Euler(modelRotation);
            }
        }

        public void SetModelScale(float scale)
        {
            modelScale = scale;
            if (currentModelInstance != null)
            {
                currentModelInstance.transform.localScale = Vector3.one * modelScale;
            }
        }

        private void OnDestroy()
        {
            ClearPreview();

            if (renderTexture != null)
            {
                renderTexture.Release();
                Destroy(renderTexture);
            }
        }

        private void OnDisable()
        {
            ClearPreview();
        }
    }
}

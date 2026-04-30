using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Soulcast.Combat.Data;
using Soulcast.Combat.Monsters;
using Soulcast.CharacterCustomization;
using Soulcast.SaveSystem;

namespace Soulcast.Inventory.UI
{
    public class Monster3DPreview : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler, IScrollHandler
    {
        [Header("Render Setup")]
        [SerializeField] private RawImage previewDisplay;
        [SerializeField] private UnityEngine.Camera previewCamera;
        [SerializeField] private Transform modelSpawnPoint;
        [SerializeField] private RenderTexture renderTexture;
        [SerializeField] private int renderWidth = 1024;
        [SerializeField] private int renderHeight = 1024;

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

        [Header("Scroll Zoom")]
        [SerializeField] private bool enableScrollZoom = true;
        [SerializeField] private float zoomSensitivity = 2f;
        [SerializeField] private float minFieldOfView = 10f;
        [SerializeField] private float maxFieldOfView = 60f;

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
                    renderWidth, 
                    renderHeight, 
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

            Debug.Log($"[Monster3DPreview] Preview camera setup complete ({renderWidth}x{renderHeight})");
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

            GameObject prefabToSpawn = monster.GetCurrentModelPrefab();
            if (prefabToSpawn == null)
            {
                Debug.LogWarning($"[Monster3DPreview] No model prefab for {monster.MonsterName} (evolution stage {monster.CurrentEvolutionStage})");
                return;
            }

            if (modelSpawnPoint == null)
            {
                Debug.LogError("[Monster3DPreview] Model spawn point not assigned!");
                return;
            }

            currentModelInstance = Instantiate(
                prefabToSpawn,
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
                RuntimeAnimatorController overrideController = monster.GetCurrentAnimatorController();
                if (overrideController != null)
                {
                    animator.runtimeAnimatorController = overrideController;
                }

                animator.updateMode = AnimatorUpdateMode.Normal;
                animator.SetTrigger("Idle");
            }

            Debug.Log($"[Monster3DPreview] Showing 3D model for {monster.MonsterName}");
        }

        private void ApplyPlayerCustomization(GameObject playerModel)
        {
            var playerModule = PlayerCharacterSaveModule.Instance;
            if (playerModule == null)
            {
                Debug.LogWarning("[Monster3DPreview] PlayerCharacterSaveModule not found, cannot apply player customization");
                return;
            }

            if (playerModule.CharacterData == null)
            {
                Debug.LogWarning("[Monster3DPreview] No player character data found");
                return;
            }

            CharacterCustomizer customizer = playerModel.GetComponent<CharacterCustomizer>();
            if (customizer != null)
            {
                CharacterAppearanceData appearance = playerModule.CharacterData.ToCharacterAppearanceData();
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

        /// <summary>Spawns the 3D model for a MonsterData asset at the specified evolution stage, without requiring a MonsterInstance.</summary>
        public void ShowMonsterDataAtStage(MonsterData monsterData, int evolutionStage = 0)
        {
            if (monsterData == null)
            {
                ClearPreview();
                return;
            }

            ClearPreview();

            GameObject prefabToSpawn = evolutionStage > 0
                ? monsterData.GetModelPrefabForStage(evolutionStage)
                : monsterData.ModelPrefab;

            if (prefabToSpawn == null)
            {
                Debug.LogWarning($"[Monster3DPreview] No model prefab for {monsterData.MonsterName} at evolution stage {evolutionStage}");
                return;
            }

            if (modelSpawnPoint == null)
            {
                Debug.LogError("[Monster3DPreview] Model spawn point not assigned!");
                return;
            }

            currentModelInstance = Instantiate(prefabToSpawn, modelSpawnPoint.position, Quaternion.Euler(modelRotation));
            currentModelInstance.transform.SetParent(modelSpawnPoint);
            currentModelInstance.transform.localScale = Vector3.one * modelScale;
            currentYRotation = modelRotation.y;

            if (previewLayer.value != 0)
                SetLayerRecursively(currentModelInstance, LayerMaskToLayer(previewLayer));

            RuntimeAnimatorController controller = evolutionStage > 0
                ? monsterData.GetAnimatorControllerForStage(evolutionStage)
                : monsterData.AnimatorController;

            Animator animator = currentModelInstance.GetComponent<Animator>();
            if (animator != null)
            {
                if (controller != null)
                    animator.runtimeAnimatorController = controller;

                animator.updateMode = AnimatorUpdateMode.Normal;
                animator.SetTrigger("Idle");
            }

            Debug.Log($"[Monster3DPreview] Showing 3D model for {monsterData.MonsterName} (evolution stage {evolutionStage})");
        }

        /// <summary>Zooms the preview in or out using the scroll wheel by adjusting the camera's field of view.</summary>
        public void OnScroll(PointerEventData eventData)
        {
            if (!enableScrollZoom || previewCamera == null) return;

            previewCamera.fieldOfView -= eventData.scrollDelta.y * zoomSensitivity;
            previewCamera.fieldOfView = Mathf.Clamp(previewCamera.fieldOfView, minFieldOfView, maxFieldOfView);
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

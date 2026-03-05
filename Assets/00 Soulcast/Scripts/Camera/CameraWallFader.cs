using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Soulcast.Camera
{
    /// <summary>
    /// Fades walls and obstacles that block the camera's line of sight to the player.
    /// Switches URP Lit materials between Opaque and Transparent surface types at runtime.
    /// Attach to the Main Camera alongside CameraFollowController.
    /// </summary>
    [DefaultExecutionOrder(100)]
    public class CameraWallFader : MonoBehaviour
    {
        [Header("Target")]
        [Tooltip("The player transform to track. Auto-detected from CameraFollowController if left empty.")]
        [SerializeField] private Transform playerTarget;

        [Tooltip("Offset from the player's pivot to aim the raycast at (e.g. chest height).")]
        [SerializeField] private Vector3 playerTargetOffset = new Vector3(0f, 1f, 0f);

        [Header("Detection")]
        [Tooltip("Radius of the sphere cast between camera and player.")]
        [SerializeField] private float castRadius = 0.3f;

        [Tooltip("Layers to check for occlusion. Should include walls/environment and exclude Player, UI, etc.")]
        [SerializeField] private LayerMask occlusionLayers = 1;

        [Header("Fade")]
        [Tooltip("Target alpha when a wall is blocking the view.")]
        [SerializeField] [Range(0f, 1f)] private float fadedAlpha = 0.25f;

        [Tooltip("Speed of the fade transition.")]
        [SerializeField] private float fadeSpeed = 8f;

        private static readonly int baseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int surfaceId = Shader.PropertyToID("_Surface");
        private static readonly int blendId = Shader.PropertyToID("_Blend");
        private static readonly int srcBlendId = Shader.PropertyToID("_SrcBlend");
        private static readonly int dstBlendId = Shader.PropertyToID("_DstBlend");
        private static readonly int srcBlendAlphaId = Shader.PropertyToID("_SrcBlendAlpha");
        private static readonly int dstBlendAlphaId = Shader.PropertyToID("_DstBlendAlpha");
        private static readonly int zWriteId = Shader.PropertyToID("_ZWrite");

        private const string transparentKeyword = "_SURFACE_TYPE_TRANSPARENT";

        private readonly Dictionary<Renderer, FadedObjectData> trackedRenderers = new();
        private readonly HashSet<Renderer> currentFrameBlockers = new();
        private readonly List<Renderer> keysToRemove = new();
        private RaycastHit[] hitBuffer = new RaycastHit[32];

        private class FadedObjectData
        {
            public Material[] instancedMaterials;
            public Material[] originalSharedMaterials;
            public Color[] originalColors;
            public float currentAlpha;
            public bool isBlocking;
        }

        private void Awake()
        {
            TryAutoAssignPlayerTarget();
        }

        /// <summary>Attempts to find the player target from CameraFollowController or by tag.</summary>
        private void TryAutoAssignPlayerTarget()
        {
            if (playerTarget != null)
                return;

            CameraFollowController followController = GetComponent<CameraFollowController>();
            if (followController != null && followController.PlayerTarget != null)
            {
                playerTarget = followController.PlayerTarget;
                return;
            }

            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
            {
                playerTarget = playerObject.transform;
            }
        }

        private void LateUpdate()
        {
            if (playerTarget == null)
            {
                TryAutoAssignPlayerTarget();
                return;
            }

            DetectBlockingRenderers();
            UpdateFadeTransitions();
        }

        /// <summary>Casts a sphere from camera to player and marks all blocking renderers.</summary>
        private void DetectBlockingRenderers()
        {
            currentFrameBlockers.Clear();

            Vector3 targetPosition = playerTarget.position + playerTargetOffset;
            Vector3 cameraPosition = transform.position;
            Vector3 direction = targetPosition - cameraPosition;
            float distance = direction.magnitude;

            if (distance < 0.1f)
                return;

            int hitCount = Physics.SphereCastNonAlloc(
                cameraPosition,
                castRadius,
                direction.normalized,
                hitBuffer,
                distance,
                occlusionLayers,
                QueryTriggerInteraction.Ignore
            );

            for (int i = 0; i < hitCount; i++)
            {
                Collider hitCollider = hitBuffer[i].collider;
                Renderer hitRenderer = hitCollider.GetComponent<Renderer>();

                if (hitRenderer == null)
                    hitRenderer = hitCollider.GetComponentInParent<Renderer>();

                if (hitRenderer == null)
                    continue;

                currentFrameBlockers.Add(hitRenderer);
            }

            foreach (KeyValuePair<Renderer, FadedObjectData> entry in trackedRenderers)
            {
                entry.Value.isBlocking = currentFrameBlockers.Contains(entry.Key);
            }

            foreach (Renderer blocker in currentFrameBlockers)
            {
                if (!trackedRenderers.ContainsKey(blocker))
                {
                    BeginTrackingRenderer(blocker);
                }
            }
        }

        /// <summary>Starts tracking a renderer that is blocking the camera view.</summary>
        private void BeginTrackingRenderer(Renderer renderer)
        {
            FadedObjectData data = new FadedObjectData
            {
                originalSharedMaterials = renderer.sharedMaterials,
                currentAlpha = 1f,
                isBlocking = true
            };

            Material[] instances = renderer.materials;
            data.instancedMaterials = instances;
            data.originalColors = new Color[instances.Length];

            for (int i = 0; i < instances.Length; i++)
            {
                data.originalColors[i] = instances[i].HasProperty(baseColorId)
                    ? instances[i].GetColor(baseColorId)
                    : Color.white;
            }

            trackedRenderers.Add(renderer, data);
        }

        /// <summary>Lerps alpha on all tracked renderers toward their target state.</summary>
        private void UpdateFadeTransitions()
        {
            keysToRemove.Clear();

            foreach (KeyValuePair<Renderer, FadedObjectData> entry in trackedRenderers)
            {
                Renderer renderer = entry.Key;
                FadedObjectData data = entry.Value;

                if (renderer == null)
                {
                    keysToRemove.Add(renderer);
                    continue;
                }

                float targetAlpha = data.isBlocking ? fadedAlpha : 1f;
                data.currentAlpha = Mathf.MoveTowards(data.currentAlpha, targetAlpha, fadeSpeed * Time.deltaTime);

                ApplyAlphaToMaterials(data);

                bool isFullyRestored = !data.isBlocking && data.currentAlpha >= 0.999f;
                if (isFullyRestored)
                {
                    RestoreOriginalMaterials(renderer, data);
                    keysToRemove.Add(renderer);
                }
            }

            for (int i = 0; i < keysToRemove.Count; i++)
            {
                trackedRenderers.Remove(keysToRemove[i]);
            }
        }

        /// <summary>Sets the alpha on all instanced materials and toggles surface type as needed.</summary>
        private void ApplyAlphaToMaterials(FadedObjectData data)
        {
            for (int i = 0; i < data.instancedMaterials.Length; i++)
            {
                Material material = data.instancedMaterials[i];

                if (!material.HasProperty(baseColorId))
                    continue;

                Color color = data.originalColors[i];
                color.a = data.currentAlpha;
                material.SetColor(baseColorId, color);

                bool needsTransparency = data.currentAlpha < 0.99f;
                bool isCurrentlyTransparent = material.IsKeywordEnabled(transparentKeyword);

                if (needsTransparency && !isCurrentlyTransparent)
                {
                    SetMaterialTransparent(material);
                }
                else if (!needsTransparency && isCurrentlyTransparent)
                {
                    SetMaterialOpaque(material);
                }
            }
        }

        /// <summary>Switches a URP Lit material to transparent surface type.</summary>
        private void SetMaterialTransparent(Material material)
        {
            material.SetFloat(surfaceId, 1f);
            material.SetFloat(blendId, 0f);
            material.SetOverrideTag("RenderType", "Transparent");
            material.SetFloat(srcBlendId, (float)BlendMode.SrcAlpha);
            material.SetFloat(dstBlendId, (float)BlendMode.OneMinusSrcAlpha);

            if (material.HasProperty(srcBlendAlphaId))
            {
                material.SetFloat(srcBlendAlphaId, (float)BlendMode.One);
                material.SetFloat(dstBlendAlphaId, (float)BlendMode.OneMinusSrcAlpha);
            }

            material.SetFloat(zWriteId, 0f);
            material.EnableKeyword(transparentKeyword);
            material.renderQueue = (int)RenderQueue.Transparent;
        }

        /// <summary>Restores a URP Lit material to opaque surface type.</summary>
        private void SetMaterialOpaque(Material material)
        {
            material.SetFloat(surfaceId, 0f);
            material.SetOverrideTag("RenderType", "Opaque");
            material.SetFloat(srcBlendId, (float)BlendMode.One);
            material.SetFloat(dstBlendId, (float)BlendMode.Zero);

            if (material.HasProperty(srcBlendAlphaId))
            {
                material.SetFloat(srcBlendAlphaId, (float)BlendMode.One);
                material.SetFloat(dstBlendAlphaId, (float)BlendMode.Zero);
            }

            material.SetFloat(zWriteId, 1f);
            material.DisableKeyword(transparentKeyword);
            material.renderQueue = (int)RenderQueue.Geometry;
        }

        /// <summary>Destroys instanced materials and restores original shared materials on the renderer.</summary>
        private void RestoreOriginalMaterials(Renderer renderer, FadedObjectData data)
        {
            for (int i = 0; i < data.instancedMaterials.Length; i++)
            {
                if (data.instancedMaterials[i] != null)
                    Destroy(data.instancedMaterials[i]);
            }

            renderer.sharedMaterials = data.originalSharedMaterials;
        }

        /// <summary>Sets the player target at runtime.</summary>
        public void SetPlayerTarget(Transform target)
        {
            playerTarget = target;
        }

        private void OnDisable()
        {
            RestoreAllTrackedRenderers();
        }

        private void OnDestroy()
        {
            RestoreAllTrackedRenderers();
        }

        /// <summary>Immediately restores all faded renderers to their original state.</summary>
        private void RestoreAllTrackedRenderers()
        {
            foreach (KeyValuePair<Renderer, FadedObjectData> entry in trackedRenderers)
            {
                if (entry.Key != null)
                {
                    RestoreOriginalMaterials(entry.Key, entry.Value);
                }
            }

            trackedRenderers.Clear();
        }
    }
}

using System.Collections;
using UnityEngine;
using Unity.Cinemachine;

namespace Soulcast.Combat.Cinematics
{
    public class CinematicController : MonoBehaviour
    {
        public static CinematicController Instance { get; private set; }

        [Header("Configuration")]
        [SerializeField] private CinematicConfigData config;
        
        [Header("Camera References")]
        [SerializeField] private CinemachineCamera defaultCombatCamera;
        
        [Header("Container")]
        [SerializeField] private Transform cinematicCameraContainer;

        private CinemachineCamera currentCinematicCamera;
        private CinemachineImpulseSource impulseSource;
        private Transform currentTarget;
        private bool isCinematicActive;

        public bool IsCinematicActive => isCinematicActive;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                Debug.Log($"✓ CinematicController initialized - Config: {(config != null ? "Assigned" : "Missing!")}");
            }
            else
            {
                Destroy(gameObject);
                return;
            }

            if (cinematicCameraContainer == null)
            {
                GameObject container = new GameObject("Cinematic Camera Container");
                cinematicCameraContainer = container.transform;
                cinematicCameraContainer.SetParent(transform);
            }

            impulseSource = GetComponent<CinemachineImpulseSource>();
            if (impulseSource == null)
            {
                impulseSource = gameObject.AddComponent<CinemachineImpulseSource>();
            }
        }

        public void PlayCinematic(string cinematicId, Transform target, string boneName = "")
        {
            if (isCinematicActive)
            {
                Debug.LogWarning("Cinematic al actief, stop deze eerst");
                return;
            }

            if (config == null)
            {
                Debug.LogError("CinematicConfigData ontbreekt!");
                return;
            }

            CinematicMapping mapping = config.GetCinematicMapping(cinematicId);
            if (mapping == null)
            {
                Debug.LogWarning($"Geen cinematic gevonden voor ID: {cinematicId}");
                return;
            }

            if (mapping.virtualCameraPrefab == null)
            {
                Debug.LogError($"Cinematic {cinematicId} heeft geen virtual camera prefab!");
                return;
            }

            currentTarget = ResolveTargetBone(target, boneName);
            if (currentTarget == null)
            {
                Debug.LogWarning($"Target niet gevonden, gebruik root transform");
                currentTarget = target;
            }

            StartCinematic(mapping);
        }

        private void StartCinematic(CinematicMapping mapping)
        {
            currentCinematicCamera = Instantiate(
                mapping.virtualCameraPrefab, 
                cinematicCameraContainer
            );

            SetupCameraTarget(currentCinematicCamera, currentTarget);

            if (mapping.fovOverride > 0)
            {
                var lens = currentCinematicCamera.Lens;
                lens.FieldOfView = mapping.fovOverride;
                currentCinematicCamera.Lens = lens;
            }

            currentCinematicCamera.Priority = mapping.cameraPriority;

            if (defaultCombatCamera != null)
            {
                defaultCombatCamera.Priority = config.DefaultCameraPriorityRestore;
            }

            isCinematicActive = true;

            Debug.Log($"Cinematic gestart: {mapping.cinematicId}, Priority: {mapping.cameraPriority}, Target: {currentTarget.name}");
        }

        private void SetupCameraTarget(CinemachineCamera camera, Transform target)
        {
            var cameraTarget = camera.Target;
            cameraTarget.TrackingTarget = target;
            cameraTarget.LookAtTarget = target;
            camera.Target = cameraTarget;
            
            Debug.Log($"Camera target ingesteld: Follow={target.name}, LookAt={target.name}");
        }

        public void StopCinematic()
        {
            if (!isCinematicActive)
                return;

            if (currentCinematicCamera != null)
            {
                currentCinematicCamera.Priority = 0;
                Destroy(currentCinematicCamera.gameObject);
                currentCinematicCamera = null;
            }

            if (defaultCombatCamera != null)
            {
                defaultCombatCamera.Priority = config.DefaultCameraPriority;
            }

            currentTarget = null;
            isCinematicActive = false;

            Debug.Log("Cinematic gestopt");
        }

        public void TriggerCameraShake(float amplitude = 0f, float frequency = 0f)
        {
            if (impulseSource == null)
                return;

            float shakeAmplitude = amplitude > 0 ? amplitude : config.DefaultShakeAmplitude;
            float shakeDuration = config.DefaultShakeDuration;

            impulseSource.ImpulseDefinition.ImpulseDuration = shakeDuration;
            Vector3 shakeVelocity = new Vector3(shakeAmplitude, shakeAmplitude * 0.5f, 0);
            impulseSource.GenerateImpulseWithVelocity(shakeVelocity);

            Debug.Log($"Camera shake: amplitude={shakeAmplitude}, duration={shakeDuration}");
        }

        private Transform ResolveTargetBone(Transform root, string boneName)
        {
            if (root == null)
                return null;

            if (string.IsNullOrEmpty(boneName))
                return root;

            Transform bone = root.Find(boneName);
            if (bone != null)
                return bone;

            bone = FindBoneRecursive(root, boneName);
            if (bone != null)
                return bone;

            foreach (string fallbackName in config.FallbackBoneNames)
            {
                bone = FindBoneRecursive(root, fallbackName);
                if (bone != null)
                {
                    Debug.Log($"Bone '{boneName}' niet gevonden, gebruik fallback: {fallbackName}");
                    return bone;
                }
            }

            return root;
        }

        private Transform FindBoneRecursive(Transform parent, string boneName)
        {
            if (parent.name.Equals(boneName, System.StringComparison.OrdinalIgnoreCase))
                return parent;

            foreach (Transform child in parent)
            {
                Transform found = FindBoneRecursive(child, boneName);
                if (found != null)
                    return found;
            }

            return null;
        }

        public void PlayCinematicWithShake(string cinematicId, Transform target, string boneName = "", float shakeAmplitude = 0f)
        {
            PlayCinematic(cinematicId, target, boneName);
            
            if (shakeAmplitude > 0)
            {
                StartCoroutine(DelayedShake(0.2f, shakeAmplitude));
            }
        }

        private IEnumerator DelayedShake(float delay, float amplitude)
        {
            yield return new WaitForSeconds(delay);
            TriggerCameraShake(amplitude);
        }

        public void UpdateCameraTarget(Transform newTarget, string boneName = "")
        {
            if (!isCinematicActive || currentCinematicCamera == null)
                return;

            currentTarget = ResolveTargetBone(newTarget, boneName);
            SetupCameraTarget(currentCinematicCamera, currentTarget);
        }
    }
}

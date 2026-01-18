using UnityEngine;

namespace Soulcast.Audio
{
    [RequireComponent(typeof(AudioSource))]
    public class FootstepController : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private SurfaceTypeDatabase surfaceDatabase;
        [SerializeField] private FootstepStyle footstepStyle = FootstepStyle.Bare;
        [SerializeField] private FootstepIntensity defaultIntensity = FootstepIntensity.Medium;
        [SerializeField] private FootstepVariant footstepVariant = FootstepVariant.A;

        [Header("Audio Settings")]
        [SerializeField] private float volumeScale = 1f;
        [SerializeField] private float pitchVariation = 0.05f;
        [SerializeField] private bool useRandomVariants = true;

        [Header("Surface Detection")]
        [SerializeField] private LayerMask groundLayers = -1;
        [SerializeField] private float raycastDistance = 0.5f;
        [SerializeField] private Vector3 raycastOffset = Vector3.zero;

        [Header("Fallback Surface")]
        [SerializeField] private SurfaceType fallbackSurface = SurfaceType.Stone;

        private AudioSource audioSource;
        private SurfaceType currentSurfaceType;

        private void Awake()
        {
            audioSource = GetComponent<AudioSource>();
            
            audioSource.spatialBlend = 1f;
            audioSource.rolloffMode = AudioRolloffMode.Linear;
            audioSource.minDistance = 1f;
            audioSource.maxDistance = 15f;
            audioSource.playOnAwake = false;

            if (surfaceDatabase == null)
            {
                Debug.LogError("[FootstepController] Surface Database not assigned! Please assign a SurfaceTypeDatabase in the Inspector.");
            }
        }

        public void PlayFootstep()
        {
            PlayFootstep(defaultIntensity);
        }

        public void PlayFootstep(FootstepIntensity intensity)
        {
            DetectSurface();

            if (surfaceDatabase == null)
            {
                Debug.LogWarning("[FootstepController] No surface database assigned!");
                return;
            }

            SurfaceTypeData surfaceData = surfaceDatabase.GetSurfaceData(currentSurfaceType);
            if (surfaceData == null)
            {
                return;
            }

            AudioClip clip = useRandomVariants
                ? surfaceData.GetRandomFootstepClip(footstepStyle, intensity)
                : surfaceData.GetFootstepClip(footstepStyle, intensity, footstepVariant);

            PlayClip(clip);
        }

        public void PlayJump()
        {
            DetectSurface();

            if (surfaceDatabase == null) return;

            SurfaceTypeData surfaceData = surfaceDatabase.GetSurfaceData(currentSurfaceType);
            if (surfaceData == null) return;

            AudioClip clip = surfaceData.GetRandomJumpClip(footstepStyle);
            PlayClip(clip);
        }

        public void PlayLand()
        {
            DetectSurface();

            if (surfaceDatabase == null) return;

            SurfaceTypeData surfaceData = surfaceDatabase.GetSurfaceData(currentSurfaceType);
            if (surfaceData == null) return;

            AudioClip clip = surfaceData.GetRandomLandClip(footstepStyle);
            PlayClip(clip);
        }

        public void PlayScuff()
        {
            DetectSurface();

            if (surfaceDatabase == null) return;

            SurfaceTypeData surfaceData = surfaceDatabase.GetSurfaceData(currentSurfaceType);
            if (surfaceData == null) return;

            AudioClip clip = surfaceData.GetRandomScuffClip(footstepStyle);
            PlayClip(clip);
        }

        private void DetectSurface()
        {
            Vector3 rayOrigin = transform.position + raycastOffset;
            
            if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, raycastDistance, groundLayers))
            {
                Collider hitCollider = hit.collider;
                PhysicsMaterial material = hitCollider.sharedMaterial;

                if (material != null && surfaceDatabase != null)
                {
                    SurfaceTypeData surfaceData = surfaceDatabase.GetSurfaceDataByPhysicMaterial(material);
                    if (surfaceData != null)
                    {
                        currentSurfaceType = surfaceData.surfaceType;
                        return;
                    }
                }

                Terrain terrain = hit.collider.GetComponent<Terrain>();
                if (terrain != null)
                {
                    currentSurfaceType = DetectTerrainSurface(terrain, hit.point);
                    return;
                }
            }

            currentSurfaceType = fallbackSurface;
        }

        private SurfaceType DetectTerrainSurface(Terrain terrain, Vector3 worldPos)
        {
            TerrainData terrainData = terrain.terrainData;
            Vector3 terrainPos = terrain.transform.position;

            int mapX = Mathf.RoundToInt((worldPos.x - terrainPos.x) / terrainData.size.x * terrainData.alphamapWidth);
            int mapZ = Mathf.RoundToInt((worldPos.z - terrainPos.z) / terrainData.size.z * terrainData.alphamapHeight);

            mapX = Mathf.Clamp(mapX, 0, terrainData.alphamapWidth - 1);
            mapZ = Mathf.Clamp(mapZ, 0, terrainData.alphamapHeight - 1);

            float[,,] splatmapData = terrainData.GetAlphamaps(mapX, mapZ, 1, 1);

            int dominantLayer = 0;
            float maxWeight = 0f;

            for (int i = 0; i < splatmapData.GetLength(2); i++)
            {
                if (splatmapData[0, 0, i] > maxWeight)
                {
                    maxWeight = splatmapData[0, 0, i];
                    dominantLayer = i;
                }
            }

            return fallbackSurface;
        }

        private void PlayClip(AudioClip clip)
        {
            if (clip == null || audioSource == null)
            {
                return;
            }

            audioSource.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
            audioSource.PlayOneShot(clip, volumeScale);
        }

        public void SetFootstepStyle(FootstepStyle style)
        {
            footstepStyle = style;
        }

        public void SetDefaultIntensity(FootstepIntensity intensity)
        {
            defaultIntensity = intensity;
        }

        public void SetFootstepVariant(FootstepVariant variant)
        {
            footstepVariant = variant;
            useRandomVariants = false;
        }

        public void SetUseRandomVariants(bool useRandom)
        {
            useRandomVariants = useRandom;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Vector3 rayOrigin = transform.position + raycastOffset;
            Gizmos.DrawLine(rayOrigin, rayOrigin + Vector3.down * raycastDistance);
            Gizmos.DrawWireSphere(rayOrigin + Vector3.down * raycastDistance, 0.1f);
        }
    }
}

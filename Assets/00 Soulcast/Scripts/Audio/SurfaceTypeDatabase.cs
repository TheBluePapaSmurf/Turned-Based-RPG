using UnityEngine;

namespace Soulcast.Audio
{
    [CreateAssetMenu(fileName = "SurfaceTypeDatabase", menuName = "Soulcast/Audio/Surface Type Database")]
    public class SurfaceTypeDatabase : ScriptableObject
    {
        [SerializeField] private SurfaceTypeData[] surfaceTypes;

        [Header("Fallback")]
        [SerializeField] private SurfaceType defaultSurfaceType = SurfaceType.Stone;

        public SurfaceTypeData GetSurfaceData(SurfaceType surfaceType)
        {
            foreach (SurfaceTypeData data in surfaceTypes)
            {
                if (data != null && data.surfaceType == surfaceType)
                {
                    return data;
                }
            }

            Debug.LogWarning($"[SurfaceTypeDatabase] No data found for surface type: {surfaceType}. Using default.");
            return GetSurfaceData(defaultSurfaceType);
        }

        public SurfaceTypeData GetSurfaceDataByPhysicMaterial(PhysicsMaterial material)
        {
            if (material == null)
            {
                return GetSurfaceData(defaultSurfaceType);
            }

            foreach (SurfaceTypeData data in surfaceTypes)
            {
                if (data != null && data.physicMaterial == material)
                {
                    return data;
                }
            }

            return GetSurfaceData(defaultSurfaceType);
        }
    }
}

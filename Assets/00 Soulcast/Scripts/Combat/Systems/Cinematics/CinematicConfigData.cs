using System;
using UnityEngine;
using Unity.Cinemachine;

namespace Soulcast.Combat.Cinematics
{
    [Serializable]
    public class CinematicMapping
    {
        [Tooltip("Unique identifier voor deze cinematic (bijv. 'DragonBreath_CloseUp')")]
        public string cinematicId;
        
        [Tooltip("Virtual camera prefab die wordt geïnstantieerd voor deze cinematic")]
        public CinemachineCamera virtualCameraPrefab;
        
        [Tooltip("Blend duration wanneer deze camera actief wordt")]
        [Range(0f, 2f)]
        public float blendDuration = 0.5f;
        
        [Tooltip("Camera priority tijdens QTE (hoger = belangrijker)")]
        public int cameraPriority = 100;
        
        [Tooltip("Field of View override (0 = gebruik prefab default)")]
        [Range(0f, 120f)]
        public float fovOverride = 0f;
        
        [Tooltip("Camera shake bij skill impact")]
        public bool useShake = false;
        
        [Range(0f, 5f)]
        public float shakeAmplitude = 1f;
        
        [Range(0f, 10f)]
        public float shakeFrequency = 2f;
    }

    [CreateAssetMenu(fileName = "Cinematic Config", menuName = "Soul Casters/Data/Cinematic Config")]
    public class CinematicConfigData : ScriptableObject
    {
        [Header("Cinematic Camera Mappings")]
        [SerializeField] private CinematicMapping[] cinematicMappings;

        [Header("Default Settings")]
        [SerializeField] private float defaultBlendDuration = 0.5f;
        [SerializeField] private int defaultCameraPriority = 100;
        [SerializeField] private int defaultCameraPriorityRestore = 10;

        [Header("Camera Shake Settings")]
        [SerializeField] private float defaultShakeAmplitude = 1f;
        [SerializeField] private float defaultShakeFrequency = 2f;
        [SerializeField] private float defaultShakeDuration = 0.3f;

        [Header("Bone Targeting")]
        [Tooltip("Fallback bone namen wanneer specifieke bone niet gevonden wordt")]
        [SerializeField] private string[] fallbackBoneNames = { "Head", "Chest", "Spine" };

        public float DefaultBlendDuration => defaultBlendDuration;
        public int DefaultCameraPriority => defaultCameraPriority;
        public int DefaultCameraPriorityRestore => defaultCameraPriorityRestore;
        public float DefaultShakeAmplitude => defaultShakeAmplitude;
        public float DefaultShakeFrequency => defaultShakeFrequency;
        public float DefaultShakeDuration => defaultShakeDuration;
        public string[] FallbackBoneNames => fallbackBoneNames;

        public CinematicMapping GetCinematicMapping(string cinematicId)
        {
            if (string.IsNullOrEmpty(cinematicId))
                return null;

            foreach (var mapping in cinematicMappings)
            {
                if (mapping.cinematicId == cinematicId)
                    return mapping;
            }

            Debug.LogWarning($"Geen cinematic mapping gevonden voor ID: {cinematicId}");
            return null;
        }

        public bool HasCinematic(string cinematicId)
        {
            return GetCinematicMapping(cinematicId) != null;
        }

        private void OnValidate()
        {
            for (int i = 0; i < cinematicMappings.Length; i++)
            {
                if (string.IsNullOrEmpty(cinematicMappings[i].cinematicId))
                {
                    Debug.LogWarning($"Cinematic mapping {i} heeft geen ID!");
                }
            }
        }
    }
}

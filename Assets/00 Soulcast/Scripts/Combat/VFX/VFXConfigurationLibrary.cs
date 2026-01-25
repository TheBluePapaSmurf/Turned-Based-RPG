using System.Collections.Generic;
using UnityEngine;

namespace Soulcast.Combat.VFX
{
    [CreateAssetMenu(fileName = "VFXConfigurationLibrary", menuName = "Soul Casters/VFX/VFX Configuration Library")]
    public class VFXConfigurationLibrary : ScriptableObject
    {
        [Header("VFX Library")]
        [Tooltip("Alle beschikbare VFX configurations in je project")]
        [SerializeField] private List<VFXConfigurationData> vfxConfigurations = new List<VFXConfigurationData>();

        public List<VFXConfigurationData> VFXConfigurations => vfxConfigurations;

        public VFXConfiguration GetVFXConfiguration(string vfxId)
        {
            if (string.IsNullOrEmpty(vfxId))
                return null;

            foreach (var configData in vfxConfigurations)
            {
                if (configData != null && configData.Configuration.vfxId == vfxId)
                {
                    return configData.Configuration;
                }
            }

            return null;
        }

        public bool HasVFX(string vfxId)
        {
            return GetVFXConfiguration(vfxId) != null;
        }

        public void AddConfiguration(VFXConfigurationData configData)
        {
            if (configData != null && !vfxConfigurations.Contains(configData))
            {
                vfxConfigurations.Add(configData);
#if UNITY_EDITOR
                UnityEditor.EditorUtility.SetDirty(this);
#endif
            }
        }

        public void RemoveConfiguration(VFXConfigurationData configData)
        {
            if (vfxConfigurations.Contains(configData))
            {
                vfxConfigurations.Remove(configData);
#if UNITY_EDITOR
                UnityEditor.EditorUtility.SetDirty(this);
#endif
            }
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (vfxConfigurations == null)
                return;

            ValidateDuplicateIds();
        }

        private void ValidateDuplicateIds()
        {
            HashSet<string> usedIds = new HashSet<string>();
            foreach (var configData in vfxConfigurations)
            {
                if (configData != null && configData.Configuration != null)
                {
                    string vfxId = configData.Configuration.vfxId;
                    if (!string.IsNullOrEmpty(vfxId))
                    {
                        if (usedIds.Contains(vfxId))
                        {
                            Debug.LogWarning($"[VFXConfigurationLibrary] Duplicate VFX ID found: '{vfxId}' - Elke ID moet uniek zijn!", this);
                        }
                        else
                        {
                            usedIds.Add(vfxId);
                        }
                    }
                }
            }
        }
#endif
    }
}

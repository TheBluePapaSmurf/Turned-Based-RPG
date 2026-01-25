using UnityEngine;

namespace Soulcast.Combat.VFX
{
    [CreateAssetMenu(fileName = "New VFX Config", menuName = "Soul Casters/VFX/VFX Configuration")]
    public class VFXConfigurationData : ScriptableObject
    {
        [SerializeField] private VFXConfiguration configuration;

        public VFXConfiguration Configuration => configuration;

        private void OnValidate()
        {
            if (configuration != null && string.IsNullOrEmpty(configuration.vfxId))
            {
                configuration.vfxId = name;
#if UNITY_EDITOR
                UnityEditor.EditorUtility.SetDirty(this);
#endif
            }
        }
    }
}

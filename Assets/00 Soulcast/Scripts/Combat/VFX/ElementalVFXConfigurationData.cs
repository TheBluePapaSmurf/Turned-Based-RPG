using System;
using UnityEngine;

namespace Soulcast.Combat.VFX
{
    [Serializable]
    public class ElementalVFXMapping
    {
        [Tooltip("Het element type")]
        public ElementType elementType;
        
        [Tooltip("VFX configuratie voor dit element")]
        public VFXConfigurationData vfxConfiguration;
    }

    [CreateAssetMenu(fileName = "New Elemental VFX Config", menuName = "Soul Casters/VFX/Elemental VFX Configuration")]
    public class ElementalVFXConfigurationData : ScriptableObject
    {
        [Header("Element-Specific VFX")]
        [Tooltip("VFX configuraties per element type")]
        [SerializeField] private ElementalVFXMapping[] elementalMappings;
        
        [Header("Fallback")]
        [Tooltip("Standaard VFX als element niet gevonden wordt")]
        [SerializeField] private VFXConfigurationData defaultVFX;
        
        public VFXConfigurationData GetVFXForElement(ElementType elementType)
        {
            if (elementalMappings != null)
            {
                foreach (var mapping in elementalMappings)
                {
                    if (mapping.elementType == elementType && mapping.vfxConfiguration != null)
                    {
                        return mapping.vfxConfiguration;
                    }
                }
            }
            
            return defaultVFX;
        }
        
        public bool HasVFXForElement(ElementType elementType)
        {
            if (elementalMappings == null)
                return false;
            
            foreach (var mapping in elementalMappings)
            {
                if (mapping.elementType == elementType && mapping.vfxConfiguration != null)
                {
                    return true;
                }
            }
            
            return false;
        }
        
        public VFXConfigurationData GetDefaultVFX()
        {
            return defaultVFX;
        }
    }
}

using System.Collections.Generic;
using UnityEngine;
using Soulcast.Combat.VFX;

namespace Soulcast.Combat.Data
{
    [CreateAssetMenu(fileName = "New Elemental Skill Variants", menuName = "Soul Casters/Data/Elemental Skill Variants")]
    public class ElementalSkillVariantData : ScriptableObject
    {
        [Header("Elemental Variants")]
        [Tooltip("Skill varianten per element type")]
        [SerializeField] private ElementalSkillVariant[] variants;
        
        [Header("Fallback")]
        [Tooltip("Standaard variant als element niet gevonden wordt")]
        [SerializeField] private ElementalSkillVariant defaultVariant;
        
        public ElementalSkillVariant GetVariantForElement(ElementType elementType)
        {
            if (variants != null)
            {
                foreach (var variant in variants)
                {
                    if (variant.elementType == elementType)
                    {
                        return variant;
                    }
                }
            }
            
            return defaultVariant;
        }
        
        public bool HasVariantForElement(ElementType elementType)
        {
            if (variants == null)
                return false;
            
            foreach (var variant in variants)
            {
                if (variant.elementType == elementType)
                {
                    return true;
                }
            }
            
            return false;
        }
        
        public string GetSkillName(ElementType elementType, string defaultName)
        {
            var variant = GetVariantForElement(elementType);
            if (variant != null && !string.IsNullOrEmpty(variant.skillName))
            {
                return variant.skillName;
            }
            return defaultName;
        }
        
        public string GetDescription(ElementType elementType, string defaultDescription)
        {
            var variant = GetVariantForElement(elementType);
            if (variant != null && !string.IsNullOrEmpty(variant.description))
            {
                return variant.description;
            }
            return defaultDescription;
        }
        
        public Sprite GetIcon(ElementType elementType, Sprite defaultIcon)
        {
            var variant = GetVariantForElement(elementType);
            if (variant != null && variant.icon != null)
            {
                return variant.icon;
            }
            return defaultIcon;
        }
        
        public VFXConfigurationData GetVFXConfiguration(ElementType elementType)
        {
            var variant = GetVariantForElement(elementType);
            if (variant != null && variant.vfxConfiguration != null)
            {
                return variant.vfxConfiguration;
            }
            return null;
        }
        
        public List<SkillEffect> GetEffects(ElementType elementType, List<SkillEffect> defaultEffects)
        {
            var variant = GetVariantForElement(elementType);
            if (variant != null && variant.HasCustomEffects)
            {
                return variant.elementalEffects;
            }
            return defaultEffects;
        }

        /// <summary>
        /// Geeft de passive trigger voor het opgegeven element terug.
        /// Valt terug op de default trigger als de variant geen passive override heeft.
        /// </summary>
        public PassiveTriggerType GetPassiveTrigger(ElementType elementType, PassiveTriggerType defaultTrigger)
        {
            var variant = GetVariantForElement(elementType);
            if (variant != null && variant.overridePassiveSettings)
                return variant.passiveTrigger;

            return defaultTrigger;
        }

        /// <summary>
        /// Geeft het target type voor het opgegeven element terug.
        /// Valt terug op het default target type als de variant geen passive override heeft.
        /// </summary>
        public TargetType GetTargetType(ElementType elementType, TargetType defaultTargetType)
        {
            var variant = GetVariantForElement(elementType);
            if (variant != null && variant.overridePassiveSettings)
                return variant.targetType;

            return defaultTargetType;
        }
    }
}

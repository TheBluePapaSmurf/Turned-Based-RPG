using System;
using System.Collections.Generic;
using UnityEngine;
using Soulcast.Combat.VFX;

namespace Soulcast.Combat.Data
{
    [System.Serializable]
    public class ElementalSkillVariant
    {
        [Header("Element Configuration")]
        [Tooltip("Het element type voor deze variant")]
        public ElementType elementType;
        
        [Header("Skill Identity Override")]
        [Tooltip("Naam van de skill voor dit element (bijv. 'Fireball', 'Waterball')")]
        public string skillName;
        
        [Tooltip("Beschrijving van de skill voor dit element")]
        [TextArea(3, 5)]
        public string description;
        
        [Header("Visual Override")]
        [Tooltip("Icon sprite voor dit element")]
        public Sprite icon;
        
        [Header("VFX Override")]
        [Tooltip("VFX configuratie specifiek voor dit element")]
        public VFXConfigurationData vfxConfiguration;
        
        [Header("Effects Override (Optioneel)")]
        [Tooltip("Overschrijf skill effects voor dit element (leeg = gebruik basis effects)")]
        public List<SkillEffect> elementalEffects = new List<SkillEffect>();
        
        public bool HasCustomEffects => elementalEffects != null && elementalEffects.Count > 0;
    }
}

using UnityEngine;
using Soulcast.Combat.Core;
using Soulcast.Combat.Data;
using System.Collections.Generic;

namespace Soulcast.Combat.VFX
{
    public class VFXAnimationEventReceiver : MonoBehaviour
    {
        [Header("VFX Configurations (Optioneel)")]
        [Tooltip("Lokale VFX configurations - fallback als niet in skill of library gevonden")]
        [SerializeField] private VFXConfiguration[] vfxConfigurations;

        [Header("Runtime Info (Read-Only)")]
        [Tooltip("Current caster - wordt runtime ingesteld")]
        private CombatantController currentCaster;
        [Tooltip("Current target - wordt runtime ingesteld")]
        private CombatantController currentTarget;
        [SerializeField] [ReadOnly] private SkillData currentSkill;
        [Tooltip("Current targets list - voor multi-target melee attacks")]
        private List<CombatantController> currentTargets;

        private VFXSpawner vfxSpawner;
        private int meleeImpactIndex = 0;

        public SkillData CurrentSkill => currentSkill;

        private void Awake()
        {
            if (vfxSpawner == null)
            {
                vfxSpawner = gameObject.AddComponent<VFXSpawner>();
            }
        }

        public void Initialize(CombatantController caster)
        {
            this.currentCaster = caster;
            
            if (vfxSpawner == null)
            {
                vfxSpawner = gameObject.GetComponent<VFXSpawner>();
                if (vfxSpawner == null)
                {
                    vfxSpawner = gameObject.AddComponent<VFXSpawner>();
                }
            }
            
            vfxSpawner.Initialize(caster, OnVFXDamageTriggered);
        }

        public void SetCurrentTarget(CombatantController target)
        {
            this.currentTarget = target;
            vfxSpawner?.SetCurrentTarget(target);
        }

        public void SetCurrentTargets(List<CombatantController> targets)
        {
            this.currentTargets = targets;
            this.meleeImpactIndex = 0;
            
            if (targets != null && targets.Count > 0)
            {
                SetCurrentTarget(targets[0]);
            }
        }

        public void SetCurrentSkill(SkillData skill)
        {
            this.currentSkill = skill;
            this.meleeImpactIndex = 0;
        }

        public void OnMeleeImpact()
        {
            if (currentSkill == null)
            {
                Debug.LogWarning($"[VFXAnimationEventReceiver] OnMeleeImpact called but currentSkill is null!");
                return;
            }

            if (currentCaster == null)
            {
                Debug.LogWarning($"[VFXAnimationEventReceiver] OnMeleeImpact called but currentCaster is null!");
                return;
            }

            CombatantController target = GetNextMeleeTarget();
            if (target == null)
            {
                Debug.LogWarning($"[VFXAnimationEventReceiver] OnMeleeImpact called but no valid target!");
                return;
            }

            Debug.Log($"[VFXAnimationEventReceiver] ⚔️ MELEE IMPACT on {target.Name} (Index: {meleeImpactIndex - 1})");

            PlayImpactSoundAtTarget(target);
            CombatEvents.RaiseMeleeImpact(currentCaster, target, currentSkill);
        }

        /// <summary>
        /// Unified animation event that triggers a single hit for the current skill.
        /// Dispatches to melee or ranged impact based on the active skill's range type.
        /// Also plays the impact sound from the skill's VFX configuration if available.
        /// Use this event name in both melee and ranged attack animations.
        /// </summary>
        public void SKILL_HIT()
        {
            if (currentSkill == null)
            {
                Debug.LogWarning($"[VFXAnimationEventReceiver] SKILL_HIT called but currentSkill is null!");
                return;
            }

            if (currentCaster == null)
            {
                Debug.LogWarning($"[VFXAnimationEventReceiver] SKILL_HIT called but currentCaster is null!");
                return;
            }

            if (currentSkill.RangeType == SkillRangeType.Melee)
            {
                // OnMeleeImpact already handles sound playback
                OnMeleeImpact();
                return;
            }

            CombatantController target = GetNextMeleeTarget();
            if (target == null)
            {
                Debug.LogWarning($"[VFXAnimationEventReceiver] SKILL_HIT called but no valid ranged target!");
                return;
            }

            Debug.Log($"[VFXAnimationEventReceiver] 🏹 RANGED HIT on {target.Name} (Index: {meleeImpactIndex - 1})");

            PlayImpactSoundAtTarget(target);
            CombatEvents.RaiseRangedImpact(currentCaster, target, currentSkill);
        }

        /// <summary>
        /// Plays the impact sound from the current skill's VFX configuration via the AudioManager's SFX source.
        /// </summary>
        private void PlayImpactSoundAtTarget(CombatantController target)
        {
            if (CombatVFXManager.Instance == null || currentSkill == null || target == null)
                return;

            ElementType casterElement = currentCaster?.Monster?.Element ?? ElementType.Neutral;

            CombatVFXManager.Instance.PlayImpactSound(currentSkill, casterElement);
        }

        private CombatantController GetNextMeleeTarget()
        {
            if (currentTargets != null && currentTargets.Count > 0)
            {
                int targetIndex = meleeImpactIndex % currentTargets.Count;
                meleeImpactIndex++;
                
                CombatantController target = currentTargets[targetIndex];
                if (target != null && target.IsAlive)
                {
                    SetCurrentTarget(target);
                    return target;
                }
            }
            
            return currentTarget;
        }

        public void SpawnVFXById(string vfxId)
        {
            if (string.IsNullOrEmpty(vfxId))
            {
                Debug.LogWarning($"[VFXAnimationEventReceiver] VFX ID is leeg! Zorg dat animation event een string parameter heeft.");
                return;
            }

            VFXConfiguration config = GetVFXConfiguration(vfxId);
            if (config != null)
            {
                if (vfxSpawner == null)
                {
                    Debug.LogError($"[VFXAnimationEventReceiver] VFXSpawner is null! Call Initialize() first.");
                    return;
                }
                
                if (config.vfxType == VFXType.Blast && ShouldSpawnOnAllTargets())
                {
                    vfxSpawner.SpawnVFX(config);
                    
                    foreach (CombatantController target in currentTargets)
                    {
                        if (target != null && target.IsAlive)
                        {
                            OnVFXDamageTriggered(target);
                        }
                    }
                }
                else if (ShouldSpawnOnAllTargets())
                {
                    foreach (CombatantController target in currentTargets)
                    {
                        if (target != null && target.IsAlive)
                        {
                            vfxSpawner.SetCurrentTarget(target);
                            vfxSpawner.SpawnVFX(config);
                        }
                    }
                }
                else
                {
                    vfxSpawner.SpawnVFX(config);
                }
            }
            else
            {
                ElementType casterElement = currentCaster != null && currentCaster.Monster != null 
                    ? currentCaster.Monster.Element 
                    : ElementType.Neutral;
                
                Debug.LogError($"[VFXAnimationEventReceiver] ✗✗✗ VFX '{vfxId}' niet gevonden!\n" +
                    $"- Caster Element: {casterElement}\n" +
                    $"- Skill: {(currentSkill != null ? currentSkill.SkillName : "None")}\n" +
                    $"- Skill VFX: {(currentSkill?.VFXConfiguration != null ? currentSkill.VFXConfiguration.Configuration.vfxId : "None")}\n" +
                    $"- Elemental Variants: {(currentSkill?.ElementalVariants != null ? "Yes" : "No")}\n" +
                    $"- Library beschikbaar: {(CombatVFXManager.Instance != null ? "Yes" : "No")}\n" +
                    $"- Lokale configs: {(vfxConfigurations != null ? vfxConfigurations.Length.ToString() : "0")}");
            }
        }
        
        private bool ShouldSpawnOnAllTargets()
        {
            if (currentSkill == null || currentTargets == null || currentTargets.Count <= 1)
                return false;
            
            return currentSkill.TargetType == TargetType.AllAllies || 
                   currentSkill.TargetType == TargetType.AllEnemies || 
                   currentSkill.TargetType == TargetType.Everyone;
        }

        private VFXConfiguration GetVFXConfiguration(string vfxId)
        {
            ElementType casterElement = ElementType.Neutral;
            if (currentCaster != null && currentCaster.Monster != null)
            {
                casterElement = currentCaster.Monster.Element;
            }

            if (currentSkill != null && currentSkill.ElementalVariants != null)
            {
                VFXConfigurationData elementalVFX = currentSkill.ElementalVariants.GetVFXConfiguration(casterElement);
                if (elementalVFX != null)
                {
                    return elementalVFX.Configuration;
                }
            }

            if (currentSkill != null)
            {
                VFXConfigurationData vfxConfig = currentSkill.GetVFXConfiguration(casterElement);
                if (vfxConfig != null && vfxConfig.Configuration.vfxId == vfxId)
                {
                    return vfxConfig.Configuration;
                }
            }

            if (CombatVFXManager.Instance != null)
            {
                VFXConfiguration libraryConfig = CombatVFXManager.Instance.GetVFXConfiguration(vfxId);
                if (libraryConfig != null)
                {
                    return libraryConfig;
                }
            }

            if (vfxConfigurations != null && vfxConfigurations.Length > 0)
            {
                foreach (var config in vfxConfigurations)
                {
                    if (config != null && config.vfxId == vfxId)
                    {
                        return config;
                    }
                }
            }

            Debug.LogError($"[VFXAnimationEventReceiver] VFX '{vfxId}' not found!");
            return null;
        }

        private void OnVFXDamageTriggered(CombatantController target)
        {
            if (target == null || !target.IsAlive)
            {
                Debug.LogWarning($"[VFXAnimationEventReceiver] OnVFXDamageTriggered called but target is null or dead!");
                return;
            }

            if (currentSkill == null)
            {
                Debug.LogWarning($"[VFXAnimationEventReceiver] OnVFXDamageTriggered called but currentSkill is null!");
                return;
            }

            if (currentCaster == null)
            {
                Debug.LogWarning($"[VFXAnimationEventReceiver] OnVFXDamageTriggered called but currentCaster is null!");
                return;
            }
            
            CombatEvents.RaiseMeleeImpact(currentCaster, target, currentSkill);
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (vfxConfigurations != null)
            {
                for (int i = 0; i < vfxConfigurations.Length; i++)
                {
                    if (vfxConfigurations[i] != null && string.IsNullOrEmpty(vfxConfigurations[i].vfxId))
                    {
                        vfxConfigurations[i].vfxId = $"VFX_{i}";
                    }
                }
            }
        }
#endif
    }
}

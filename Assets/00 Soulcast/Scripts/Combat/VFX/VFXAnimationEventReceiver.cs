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

            CombatEvents.RaiseMeleeImpact(currentCaster, target, currentSkill);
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

            Debug.Log($"[VFXAnimationEventReceiver] 🎬 SpawnVFXById called with ID: '{vfxId}'");
            Debug.Log($"[VFXAnimationEventReceiver]    Current Skill: {(currentSkill != null ? currentSkill.SkillName : "NULL")}");
            Debug.Log($"[VFXAnimationEventReceiver]    Caster: {(currentCaster != null ? currentCaster.Name : "NULL")}");
            Debug.Log($"[VFXAnimationEventReceiver]    Caster Element: {(currentCaster != null && currentCaster.Monster != null ? currentCaster.Monster.Element.ToString() : "NULL")}");
            Debug.Log($"[VFXAnimationEventReceiver]    Has Elemental Variants: {(currentSkill != null && currentSkill.ElementalVariants != null ? "YES" : "NO")}");

            VFXConfiguration config = GetVFXConfiguration(vfxId);
            if (config != null)
            {
                Debug.Log($"[VFXAnimationEventReceiver] ✓ Spawning VFX: '{vfxId}' (Type: {config.vfxType})");
                
                if (vfxSpawner == null)
                {
                    Debug.LogError($"[VFXAnimationEventReceiver] VFXSpawner is null! Call Initialize() first.");
                    return;
                }
                
                if (ShouldSpawnOnAllTargets())
                {
                    Debug.Log($"[VFXAnimationEventReceiver] Spawning VFX on all {currentTargets.Count} targets");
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

            Debug.Log($"[VFXAnimationEventReceiver] 🔍 GetVFXConfiguration: Looking for VFX ID '{vfxId}' with element {casterElement}");

            // PRIORITY 1: Check elemental variant VFX (ignores vfxId, uses element-specific config)
            if (currentSkill != null && currentSkill.ElementalVariants != null)
            {
                Debug.Log($"[VFXAnimationEventReceiver]    → Priority 1: Checking Elemental Variants...");
                VFXConfigurationData elementalVFX = currentSkill.ElementalVariants.GetVFXConfiguration(casterElement);
                if (elementalVFX != null)
                {
                    Debug.Log($"[VFXAnimationEventReceiver]    ✓ FOUND Elemental VFX for {casterElement} element (VFX ID: {elementalVFX.Configuration.vfxId})");
                    return elementalVFX.Configuration;
                }
                else
                {
                    Debug.LogWarning($"[VFXAnimationEventReceiver]    ✗ Elemental Variants exists but returned NULL for {casterElement}");
                }
            }
            else
            {
                Debug.Log($"[VFXAnimationEventReceiver]    → Priority 1: No Elemental Variants (skill null: {currentSkill == null}, variants null: {currentSkill?.ElementalVariants == null})");
            }

            // PRIORITY 2: Check standard skill VFX (matches vfxId)
            if (currentSkill != null)
            {
                Debug.Log($"[VFXAnimationEventReceiver]    → Priority 2: Checking Standard Skill VFX...");
                VFXConfigurationData vfxConfig = currentSkill.GetVFXConfiguration(casterElement);
                if (vfxConfig != null && vfxConfig.Configuration.vfxId == vfxId)
                {
                    Debug.Log($"[VFXAnimationEventReceiver]    ✓ FOUND Standard Skill VFX (VFX ID: {vfxId})");
                    return vfxConfig.Configuration;
                }
                else if (vfxConfig != null)
                {
                    Debug.LogWarning($"[VFXAnimationEventReceiver]    ✗ Standard VFX exists but ID mismatch: '{vfxConfig.Configuration.vfxId}' != '{vfxId}'");
                }
                else
                {
                    Debug.Log($"[VFXAnimationEventReceiver]    ✗ No Standard Skill VFX");
                }
            }

            // PRIORITY 3: Check VFX Library
            if (CombatVFXManager.Instance != null)
            {
                Debug.Log($"[VFXAnimationEventReceiver]    → Priority 3: Checking VFX Library...");
                VFXConfiguration libraryConfig = CombatVFXManager.Instance.GetVFXConfiguration(vfxId);
                if (libraryConfig != null)
                {
                    Debug.Log($"[VFXAnimationEventReceiver]    ✓ FOUND Library VFX (VFX ID: {vfxId})");
                    return libraryConfig;
                }
                else
                {
                    Debug.Log($"[VFXAnimationEventReceiver]    ✗ Not found in Library");
                }
            }

            // PRIORITY 4: Check local configurations
            if (vfxConfigurations != null && vfxConfigurations.Length > 0)
            {
                Debug.Log($"[VFXAnimationEventReceiver]    → Priority 4: Checking {vfxConfigurations.Length} Local VFX configs...");
                foreach (var config in vfxConfigurations)
                {
                    if (config != null && config.vfxId == vfxId)
                    {
                        Debug.Log($"[VFXAnimationEventReceiver]    ✓ FOUND Local VFX (VFX ID: {vfxId})");
                        return config;
                    }
                }
                Debug.Log($"[VFXAnimationEventReceiver]    ✗ Not found in Local configs");
            }

            Debug.LogError($"[VFXAnimationEventReceiver] ❌ VFX '{vfxId}' NOT FOUND in any source!");
            return null;
        }

        private void OnVFXDamageTriggered(CombatantController target)
        {
            Debug.Log($"[VFXAnimationEventReceiver] VFX damage triggered on target: {target.Name}");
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

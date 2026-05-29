using UnityEngine;
using Soulcast.Combat.Core;
using Soulcast.Combat.Data;
using Soulcast.Combat.Parry;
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
        private bool currentSkillVfxSpawned = false;
        private bool currentBuffImpactSoundPlayed = false;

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
            this.currentSkillVfxSpawned = false;
            this.currentBuffImpactSoundPlayed = false;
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

            if (ShouldSpawnOnAllTargets())
            {
                Debug.Log($"[VFXAnimationEventReceiver] 💥 SKILL_HIT (AOE) for {currentSkill.SkillName}");
                bool playImpactSoundOnce = IsCurrentSkillVFXType(VFXType.Buff);
                bool impactSoundQueuedWithVFX = IsCurrentSkillOneByOneImpact();
                bool impactSoundPlayed = false;

                foreach (CombatantController target in currentTargets)
                {
                    if (target != null && target.IsAlive)
                    {
                        if (!impactSoundQueuedWithVFX && (!playImpactSoundOnce || !impactSoundPlayed))
                        {
                            PlayImpactSoundAtTarget(target);
                            impactSoundPlayed = true;
                        }

                        if (currentSkill.RangeType == SkillRangeType.Melee)
                            CombatEvents.RaiseMeleeImpact(currentCaster, target, currentSkill);
                        else
                            CombatEvents.RaiseRangedImpact(currentCaster, target, currentSkill);
                    }
                }
                return;
            }

            if (currentSkill.RangeType == SkillRangeType.Melee)
            {
                // OnMeleeImpact handles sound and event raising
                OnMeleeImpact();
                return;
            }

            CombatantController targetSingle = GetNextMeleeTarget();
            if (targetSingle == null)
            {
                Debug.LogWarning($"[VFXAnimationEventReceiver] SKILL_HIT called but no valid ranged target!");
                return;
            }

            Debug.Log($"[VFXAnimationEventReceiver] 🏹 RANGED HIT on {targetSingle.Name} (Index: {meleeImpactIndex - 1})");

            PlayImpactSoundAtTarget(targetSingle);
            CombatEvents.RaiseRangedImpact(currentCaster, targetSingle, currentSkill);
        }

        /// <summary>
        /// Animation event to start the parry window and slow motion.
        /// This should be placed on enemy attack animations before the actual hit.
        /// </summary>
        public void StartParryWindow()
        {
            if (currentCaster == null || currentSkill == null) return;

            CombatantController target = currentTarget;
            if (target == null && currentTargets != null && currentTargets.Count > 0)
                target = currentTargets[0];

            if (target == null) return;

            if (currentCaster.Team == CombatTeam.Enemy && target.Team == CombatTeam.Player)
            {
                if (ParryManager.Instance != null)
                {
                    Debug.Log($"[VFXAnimationEventReceiver] StartParryWindow CALLING OpenParryWindow — skill: '{currentSkill.SkillName}', target: {target.Name}");
                    ParryManager.Instance.OpenParryWindow(currentCaster, target, currentSkill);
                }
            }
        }

        /// <summary>
        /// Plays the impact sound from the current skill's VFX configuration via the AudioManager's SFX source.
        /// </summary>
        private void PlayImpactSoundAtTarget(CombatantController target)
        {
            if (CombatVFXManager.Instance == null || currentSkill == null || target == null)
                return;

            ElementType casterElement = currentCaster?.Monster?.Element ?? ElementType.Neutral;

            if (IsCurrentSkillVFXType(VFXType.Buff))
            {
                if (currentBuffImpactSoundPlayed)
                    return;

                currentBuffImpactSoundPlayed = true;
            }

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

        /// <summary>
        /// Parameter-loze animatie event die de VFX van de actieve skill spawnt.
        /// Gebruik dit voor projectile- of magic VFX-aanvallen zonder handmatig een VFX ID te hoeven opgeven.
        /// Voor mixed animaties (melee + projectile in 1 clip): combineer SKILL_HIT op het melee-moment
        /// met SKILL_SPAWN_VFX op het lanceermoment van het projectile.
        /// </summary>
        public void SKILL_SPAWN_VFX()
        {
            if (currentSkill == null)
            {
                Debug.LogWarning("[VFXAnimationEventReceiver] SKILL_SPAWN_VFX called but currentSkill is null!");
                return;
            }

            if (currentSkillVfxSpawned)
            {
                Debug.Log($"[VFXAnimationEventReceiver] SKILL_SPAWN_VFX skipped duplicate spawn for skill '{currentSkill.SkillName}'");
                return;
            }

            ElementType casterElement = currentCaster != null && currentCaster.Monster != null
                ? currentCaster.Monster.Element
                : ElementType.Neutral;

            VFXConfigurationData vfxConfigData = currentSkill.GetVFXConfiguration(casterElement);
            if (vfxConfigData == null || vfxConfigData.Configuration == null)
            {
                Debug.LogWarning($"[VFXAnimationEventReceiver] SKILL_SPAWN_VFX: geen VFX configuration gevonden voor skill '{currentSkill.SkillName}'");
                return;
            }

            string resolvedVfxId = vfxConfigData.Configuration.vfxId;
            currentSkillVfxSpawned = true;
            Debug.Log($"[VFXAnimationEventReceiver] 🎆 SKILL_SPAWN_VFX triggert VFX '{resolvedVfxId}' voor skill '{currentSkill.SkillName}'");
            SpawnVFXById(resolvedVfxId);
        }

        public void SpawnCurrentSkillVFXIfNeeded()
        {
            if (currentSkillVfxSpawned)
                return;

            SKILL_SPAWN_VFX();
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
                
                if (config.vfxType == VFXType.Buff)
                {
                    SpawnBuffVFX(config);
                }
                else if (config.vfxType == VFXType.Blast && ShouldSpawnOnAllTargets())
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
        
        /// <summary>
        /// Animatie event dat één projectile spawnt vanuit een specifiek named spawn point op de caster.
        /// Geef de naam van het spawn point mee als string parameter (bv. VFXSpawn0, VFXSpawn1).
        /// Voeg per projectile een apart event in de animation clip toe op het gewenste keyframe.
        /// De skill's VFX configuratie bepaalt welk projectile prefab wordt gespawnd.
        /// </summary>
        public void SKILL_SPAWN_VFX_FROM(string spawnPointName)
        {
            if (currentSkill == null)
            {
                Debug.LogWarning("[VFXAnimationEventReceiver] SKILL_SPAWN_VFX_FROM: currentSkill is null");
                return;
            }

            if (string.IsNullOrEmpty(spawnPointName))
            {
                Debug.LogWarning("[VFXAnimationEventReceiver] SKILL_SPAWN_VFX_FROM: spawnPointName is leeg");
                return;
            }

            if (vfxSpawner == null)
            {
                Debug.LogError("[VFXAnimationEventReceiver] SKILL_SPAWN_VFX_FROM: VFXSpawner is null, roep Initialize() aan");
                return;
            }

            Transform spawnPoint = FindSpawnPoint(spawnPointName);
            if (spawnPoint == null)
            {
                Debug.LogWarning($"[VFXAnimationEventReceiver] SKILL_SPAWN_VFX_FROM: spawn point '{spawnPointName}' niet gevonden op {gameObject.name}");
                return;
            }

            ElementType casterElement = currentCaster != null && currentCaster.Monster != null
                ? currentCaster.Monster.Element
                : ElementType.Neutral;

            VFXConfigurationData vfxConfigData = currentSkill.GetVFXConfiguration(casterElement);
            if (vfxConfigData == null || vfxConfigData.Configuration == null)
            {
                Debug.LogWarning($"[VFXAnimationEventReceiver] SKILL_SPAWN_VFX_FROM: geen VFX configuration voor skill '{currentSkill.SkillName}'");
                return;
            }

            // Selecteer het volgende target uit de lijst (cycleert bij meerdere targets)
            GetNextMeleeTarget();

            Debug.Log($"[VFXAnimationEventReceiver] 🎆 SKILL_SPAWN_VFX_FROM '{spawnPointName}' → '{vfxConfigData.Configuration.vfxId}' richting {currentTarget?.Name}");
            vfxSpawner.SpawnVFXFromPoint(vfxConfigData.Configuration, spawnPoint);
        }

        /// <summary>
        /// Zoekt een spawn point Transform op naam in de hierarchy van dit GameObject.
        /// Checkt eerst directe children, daarna recursief in de hele hierarchy.
        /// </summary>
        private Transform FindSpawnPoint(string spawnPointName)
        {
            Transform directChild = transform.Find(spawnPointName);
            if (directChild != null)
                return directChild;

            Transform[] allDescendants = GetComponentsInChildren<Transform>(includeInactive: true);
            foreach (Transform descendant in allDescendants)
            {
                if (descendant.name == spawnPointName)
                    return descendant;
            }

            return null;
        }

        private bool ShouldSpawnOnAllTargets()
        {
            if (currentSkill == null || currentTargets == null || currentTargets.Count <= 1)
                return false;
            
            return currentSkill.TargetType == TargetType.AllAllies || 
                   currentSkill.TargetType == TargetType.AllEnemies || 
                   currentSkill.TargetType == TargetType.Everyone;
        }

        private void SpawnBuffVFX(VFXConfiguration config)
        {
            List<CombatantController> buffTargets = GetBuffVFXTargets();
            if (buffTargets.Count == 0)
            {
                vfxSpawner.SpawnVFX(config);
                return;
            }

            bool playImpactSound = true;
            foreach (CombatantController target in buffTargets)
            {
                vfxSpawner.SetCurrentTarget(target);
                vfxSpawner.SpawnVFX(config, playImpactSound);
                if (playImpactSound && config.impactSound != null)
                {
                    currentBuffImpactSoundPlayed = true;
                }

                playImpactSound = false;
            }
        }

        private List<CombatantController> GetBuffVFXTargets()
        {
            var buffTargets = new List<CombatantController>();

            if (currentTargets != null)
            {
                foreach (CombatantController target in currentTargets)
                {
                    if (IsValidBuffTarget(target))
                    {
                        buffTargets.Add(target);
                    }
                }
            }

            if (buffTargets.Count == 0 && IsValidBuffTarget(currentTarget))
            {
                buffTargets.Add(currentTarget);
            }

            if (buffTargets.Count == 0 && currentCaster != null && currentCaster.IsAlive)
            {
                buffTargets.Add(currentCaster);
            }

            return buffTargets;
        }

        private bool IsValidBuffTarget(CombatantController target)
        {
            if (target == null || !target.IsAlive)
                return false;

            return currentCaster == null || target.Team == currentCaster.Team;
        }

        private bool IsCurrentSkillVFXType(VFXType vfxType)
        {
            if (currentSkill == null)
                return false;

            ElementType casterElement = currentCaster != null && currentCaster.Monster != null
                ? currentCaster.Monster.Element
                : ElementType.Neutral;

            VFXConfigurationData vfxConfigData = currentSkill.GetVFXConfiguration(casterElement);
            return vfxConfigData != null &&
                   vfxConfigData.Configuration != null &&
                   vfxConfigData.Configuration.vfxType == vfxType;
        }

        private bool IsCurrentSkillOneByOneImpact()
        {
            if (currentSkill == null)
                return false;

            ElementType casterElement = currentCaster != null && currentCaster.Monster != null
                ? currentCaster.Monster.Element
                : ElementType.Neutral;

            VFXConfigurationData vfxConfigData = currentSkill.GetVFXConfiguration(casterElement);
            return vfxConfigData != null &&
                   vfxConfigData.Configuration != null &&
                   vfxConfigData.Configuration.triggerTiming == VFXTriggerTiming.OneByOne &&
                   ShouldSpawnOnAllTargets();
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
                return;

            if (currentSkill == null || currentCaster == null)
                return;

            if (currentSkill.RangeType == SkillRangeType.Ranged)
            {
                CombatEvents.RaiseRangedImpact(currentCaster, target, currentSkill);
            }
            else
            {
                CombatEvents.RaiseMeleeImpact(currentCaster, target, currentSkill);
            }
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

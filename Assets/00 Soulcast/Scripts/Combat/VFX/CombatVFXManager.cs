using System.Collections.Generic;
using UnityEngine;
using Soulcast.Audio;
using Soulcast.Combat.Core;
using Soulcast.Combat.Data;

namespace Soulcast.Combat.VFX
{
    public class CombatVFXManager : MonoBehaviour
    {
        [Header("VFX Library")]
        [Tooltip("Centrale VFX library met alle beschikbare configurations")]
        [SerializeField] private VFXConfigurationLibrary vfxLibrary;

        [Header("Global VFX Settings")]
        [SerializeField] private bool enableVFX = true;
        [SerializeField] private bool enableAudio = true;
        [Range(0f, 1f)]
        [SerializeField] private float globalVFXVolume = 1f;

        private static CombatVFXManager instance;
        private Dictionary<string, VFXConfiguration> vfxCache = new Dictionary<string, VFXConfiguration>();

        public static CombatVFXManager Instance => instance;

        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
                BuildVFXCache();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void BuildVFXCache()
        {
            vfxCache.Clear();

            if (vfxLibrary == null)
            {
                Debug.LogWarning("[CombatVFXManager] No VFX Library assigned!");
                return;
            }

            foreach (var data in vfxLibrary.VFXConfigurations)
            {
                if (data != null && data.Configuration != null)
                {
                    string id = data.Configuration.vfxId;
                    if (!string.IsNullOrEmpty(id) && !vfxCache.ContainsKey(id))
                    {
                        vfxCache.Add(id, data.Configuration);
                    }
                }
            }

            Debug.Log($"[CombatVFXManager] VFX Library loaded met {vfxCache.Count} configurations");
        }

        public VFXConfiguration GetVFXConfiguration(string vfxId)
        {
            if (vfxCache.TryGetValue(vfxId, out VFXConfiguration config))
            {
                return config;
            }

            Debug.LogWarning($"[CombatVFXManager] VFX configuration '{vfxId}' niet gevonden in library");
            return null;
        }

        public void SpawnVFX(
            string vfxId,
            CombatantController caster,
            CombatantController target,
            System.Action<CombatantController> onDamageCallback = null)
        {
            if (!enableVFX)
                return;

            VFXConfiguration config = GetVFXConfiguration(vfxId);
            if (config == null)
                return;

            if (config.vfxType == VFXType.Buff && !IsValidBuffTarget(caster, target))
            {
                target = caster != null && caster.IsAlive ? caster : null;
            }

            GameObject spawnerObject = new GameObject($"VFXSpawner_{vfxId}");
            VFXSpawner spawner = spawnerObject.AddComponent<VFXSpawner>();
            
            spawner.Initialize(caster, onDamageCallback);
            spawner.SetCurrentTarget(target);
            spawner.SpawnVFX(config);

            Destroy(spawnerObject, 10f);
        }

        public void SpawnSkillVFX(
            SkillData skill,
            CombatantController caster,
            List<CombatantController> targets,
            System.Action<CombatantController> onDamageCallback = null)
        {
            if (!enableVFX || skill == null || targets == null || targets.Count == 0)
                return;

            if (skill.VFXConfiguration != null && skill.VFXConfiguration.Configuration != null)
            {
                List<CombatantController> vfxTargets = GetVFXTargets(skill, caster, targets);
                if (vfxTargets.Count == 0)
                    return;

                if (ShouldSpawnOnAllTargets(skill))
                {
                    bool playImpactSound = true;
                    foreach (CombatantController target in vfxTargets)
                    {
                        if (target != null && target.IsAlive)
                        {
                            SpawnVFXFromConfigurationData(skill.VFXConfiguration, caster, target, onDamageCallback, playImpactSound);
                            if (skill.VFXConfiguration.Configuration.vfxType == VFXType.Buff)
                            {
                                playImpactSound = false;
                            }
                        }
                    }
                }
                else
                {
                    CombatantController primaryTarget = vfxTargets[0];
                    SpawnVFXFromConfigurationData(skill.VFXConfiguration, caster, primaryTarget, onDamageCallback);
                }
            }
            else
            {
                Debug.LogWarning($"[CombatVFXManager] Skill {skill.SkillName} has no VFX configured. Please assign a VFXConfigurationData.");
            }
        }
        
        private bool ShouldSpawnOnAllTargets(SkillData skill)
        {
            return skill.TargetType == TargetType.AllAllies || 
                   skill.TargetType == TargetType.AllEnemies || 
                   skill.TargetType == TargetType.Everyone;
        }

        private bool IsValidBuffTarget(CombatantController caster, CombatantController target)
        {
            if (target == null || !target.IsAlive)
                return false;

            return caster == null || target.Team == caster.Team;
        }

        private List<CombatantController> GetVFXTargets(
            SkillData skill,
            CombatantController caster,
            List<CombatantController> targets)
        {
            if (skill.VFXConfiguration.Configuration.vfxType != VFXType.Buff)
                return targets;

            var buffTargets = new List<CombatantController>();
            foreach (CombatantController target in targets)
            {
                if (IsValidBuffTarget(caster, target))
                {
                    buffTargets.Add(target);
                }
            }

            if (buffTargets.Count == 0 && caster != null && caster.IsAlive)
            {
                buffTargets.Add(caster);
            }

            return buffTargets;
        }

        public void SpawnSkillImpactVFX(
            SkillData skill,
            CombatantController caster,
            CombatantController target,
            System.Action<CombatantController> onDamageCallback = null)
        {
            if (!enableVFX || skill == null)
                return;

            if (skill.VFXConfiguration != null && skill.VFXConfiguration.Configuration != null)
            {
                SpawnVFXFromConfigurationData(skill.VFXConfiguration, caster, target, onDamageCallback);
            }
        }

        public void SpawnSkillHitVFX(
            SkillData skill,
            int hitIndex,
            CombatantController caster,
            CombatantController target,
            System.Action<CombatantController> onDamageCallback = null)
        {
            if (!enableVFX || skill == null)
                return;

            if (skill.VFXConfiguration != null && skill.VFXConfiguration.Configuration != null)
            {
                SpawnVFXFromConfigurationData(skill.VFXConfiguration, caster, target, onDamageCallback);
            }
        }

        private void SpawnVFXFromConfigurationData(
            VFXConfigurationData configData,
            CombatantController caster,
            CombatantController target,
            System.Action<CombatantController> onDamageCallback,
            bool playImpactSound = true)
        {
            if (configData == null || configData.Configuration == null)
                return;

            GameObject spawnerObject = new GameObject($"VFXSpawner_{configData.Configuration.vfxId}");
            VFXSpawner spawner = spawnerObject.AddComponent<VFXSpawner>();
            spawner.Initialize(caster, onDamageCallback);
            spawner.SetCurrentTarget(target);
            spawner.SpawnVFX(configData.Configuration, playImpactSound);
            Destroy(spawnerObject, 10f);
        }

        private void SpawnBasicSkillEffect(
            SkillData skill,
            CombatantController caster,
            CombatantController target,
            System.Action<CombatantController> onDamageCallback)
        {
            Debug.LogWarning($"[CombatVFXManager] Legacy SpawnBasicSkillEffect called for {skill.SkillName}. Use VFX system with VFXConfigurationData instead.");
        }

        /// <summary>
        /// Plays the impact sound from a skill's VFX configuration via the AudioManager's SFX source.
        /// Respects the global audio enabled flag and the VFX configuration's own volume setting.
        /// </summary>
        public void PlayImpactSound(SkillData skill, ElementType casterElement = ElementType.Neutral)
        {
            if (!enableAudio || skill == null)
                return;

            if (AudioManager.Instance == null)
            {
                Debug.LogWarning("[CombatVFXManager] AudioManager not found — cannot play impact sound.");
                return;
            }

            VFXConfigurationData configData = skill.GetVFXConfiguration(casterElement);
            if (configData == null || configData.Configuration == null)
                return;

            AudioClip impactSound = configData.Configuration.impactSound;
            if (impactSound == null)
                return;

            float volumeScale = configData.Configuration.audioVolume * globalVFXVolume;
            AudioManager.Instance.PlaySFX(impactSound, volumeScale);

            Debug.Log($"[CombatVFXManager] 🔊 Impact sound '{impactSound.name}' afgespeeld voor skill '{skill.SkillName}'");
        }

        public bool IsVFXEnabled => enableVFX;
        public bool IsAudioEnabled => enableAudio;
        public float GlobalVolume => globalVFXVolume;
    }
}

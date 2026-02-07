using System.Collections.Generic;
using UnityEngine;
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
                if (ShouldSpawnOnAllTargets(skill))
                {
                    foreach (CombatantController target in targets)
                    {
                        if (target != null && target.IsAlive)
                        {
                            SpawnVFXFromConfigurationData(skill.VFXConfiguration, caster, target, onDamageCallback);
                        }
                    }
                }
                else
                {
                    CombatantController primaryTarget = targets[0];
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
            System.Action<CombatantController> onDamageCallback)
        {
            if (configData == null || configData.Configuration == null)
                return;

            GameObject spawnerObject = new GameObject($"VFXSpawner_{configData.Configuration.vfxId}");
            VFXSpawner spawner = spawnerObject.AddComponent<VFXSpawner>();
            spawner.Initialize(caster, onDamageCallback);
            spawner.SetCurrentTarget(target);
            spawner.SpawnVFX(configData.Configuration);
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

        public bool IsVFXEnabled => enableVFX;
        public bool IsAudioEnabled => enableAudio;
        public float GlobalVolume => globalVFXVolume;
    }
}

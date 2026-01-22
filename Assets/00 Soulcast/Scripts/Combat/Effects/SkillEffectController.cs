using System.Collections;
using Soulcast.Combat.Data;
using UnityEngine;

namespace Soulcast.Combat.Effects
{
    public class SkillEffectController : MonoBehaviour
    {
        [Header("Effect Spawn Points")]
        [SerializeField] private Transform handSpawnPoint;
        [SerializeField] private Transform bodySpawnPoint;

        [Header("Settings")]
        [SerializeField] private float effectLifetime = 5f;
        [SerializeField] private bool autoFindHandBone = true;
        [SerializeField] private bool scaleBlastEffectsToTarget = true;
        [SerializeField] private float blastBaseLength = 5f;

        private Transform effectsParent;
        private SkillData currentSkill;
        private Vector3 currentTargetPosition;

        private void Awake()
        {
            GameObject effectsContainer = GameObject.Find("EffectsContainer");
            if (effectsContainer == null)
            {
                effectsContainer = new GameObject("EffectsContainer");
            }
            effectsParent = effectsContainer.transform;

            if (autoFindHandBone && handSpawnPoint == null)
            {
                FindHandBone();
            }

            if (bodySpawnPoint == null)
            {
                bodySpawnPoint = transform;
            }
        }

        private void FindHandBone()
        {
            Transform[] allChildren = GetComponentsInChildren<Transform>();
            
            foreach (Transform child in allChildren)
            {
                string nameLower = child.name.ToLower();
                if (nameLower.Contains("hand") && nameLower.Contains("r"))
                {
                    handSpawnPoint = child;
                    Debug.Log($"Auto-found right hand bone: {child.name}");
                    return;
                }
            }

            foreach (Transform child in allChildren)
            {
                string nameLower = child.name.ToLower();
                if (nameLower.Contains("hand"))
                {
                    handSpawnPoint = child;
                    Debug.Log($"Auto-found hand bone: {child.name}");
                    return;
                }
            }

            Debug.LogWarning($"Could not auto-find hand bone for {gameObject.name}. Please assign manually.");
            handSpawnPoint = transform;
        }

        public void SetCurrentSkill(SkillData skill, Vector3 targetPosition)
        {
            currentSkill = skill;
            currentTargetPosition = targetPosition;
        }

        public void ClearCurrentSkill()
        {
            currentSkill = null;
        }

        public void OnSkillEffectEvent()
        {
            if (currentSkill != null)
            {
                SpawnSkillEffectFromHand(currentSkill, currentTargetPosition);
            }
        }

        public void OnCastSoundEvent()
        {
            if (currentSkill != null)
            {
                PlayCastSound(currentSkill);
            }
        }

        public void OnImpactSoundEvent()
        {
            if (currentSkill != null)
            {
                PlayImpactSound(currentSkill);
            }
        }

        private void SpawnSkillEffectFromHand(SkillData skill, Vector3 targetPosition)
        {
            if (skill == null || skill.SkillEffectPrefab == null)
            {
                return;
            }

            Transform spawnPoint = handSpawnPoint != null ? handSpawnPoint : bodySpawnPoint;
            Vector3 spawnPosition = spawnPoint.position;
            Quaternion spawnRotation = CalculateEffectRotation(spawnPosition, targetPosition);

            Debug.Log($"[SkillEffectController] Spawning {skill.SkillName} effect:\n" +
                      $"  Spawn Pos: {spawnPosition}\n" +
                      $"  Target Pos: {targetPosition}\n" +
                      $"  Direction: {(targetPosition - spawnPosition).normalized}\n" +
                      $"  Rotation: {spawnRotation.eulerAngles}");

            GameObject effectInstance = Instantiate(
                skill.SkillEffectPrefab,
                spawnPosition,
                spawnRotation,
                effectsParent
            );

            if (scaleBlastEffectsToTarget)
            {
                ScaleEffectToTarget(effectInstance, spawnPosition, targetPosition);
            }

            Destroy(effectInstance, effectLifetime);
        }

        private Quaternion CalculateEffectRotation(Vector3 spawnPosition, Vector3 targetPosition)
        {
            Vector3 direction = (targetPosition - spawnPosition).normalized;
            
            if (direction != Vector3.zero)
            {
                return Quaternion.LookRotation(direction);
            }
            
            return Quaternion.identity;
        }

        private void ScaleEffectToTarget(GameObject effectInstance, Vector3 spawnPosition, Vector3 targetPosition)
        {
            float distanceToTarget = Vector3.Distance(spawnPosition, targetPosition);
            float scaleMultiplier = distanceToTarget / blastBaseLength;

            Vector3 currentScale = effectInstance.transform.localScale;
            effectInstance.transform.localScale = new Vector3(
                currentScale.x,
                currentScale.y,
                currentScale.z * scaleMultiplier
            );

            Debug.Log($"[SkillEffectController] Scaled effect:\n" +
                      $"  Distance: {distanceToTarget:F2}\n" +
                      $"  Base Length: {blastBaseLength:F2}\n" +
                      $"  Scale Multiplier: {scaleMultiplier:F2}\n" +
                      $"  Final Scale: {effectInstance.transform.localScale}");
        }

        public void SpawnSkillEffect(SkillData skill, Vector3 targetPosition)
        {
            if (skill == null || skill.SkillEffectPrefab == null)
            {
                return;
            }

            Transform spawnPoint = handSpawnPoint != null ? handSpawnPoint : bodySpawnPoint;
            Vector3 spawnPosition = spawnPoint.position;
            Quaternion spawnRotation = CalculateEffectRotation(spawnPosition, targetPosition);

            GameObject effectInstance = Instantiate(
                skill.SkillEffectPrefab,
                spawnPosition,
                spawnRotation,
                effectsParent
            );

            if (scaleBlastEffectsToTarget)
            {
                ScaleEffectToTarget(effectInstance, spawnPosition, targetPosition);
            }

            Destroy(effectInstance, effectLifetime);
        }

        public void SpawnSkillEffectAtTransform(SkillData skill, Transform target)
        {
            if (target == null)
            {
                return;
            }

            SpawnSkillEffect(skill, target.position);
        }

        public void PlaySkillSound(SkillData skill, AudioClip soundToPlay)
        {
            if (skill == null || soundToPlay == null)
            {
                return;
            }

            AudioSource.PlayClipAtPoint(soundToPlay, UnityEngine.Camera.main.transform.position);
        }

        public void PlayCastSound(SkillData skill)
        {
            PlaySkillSound(skill, skill.CastSound);
        }

        public void PlayImpactSound(SkillData skill)
        {
            PlaySkillSound(skill, skill.ImpactSound);
        }

        public Coroutine SpawnSkillEffectDelayed(SkillData skill, Vector3 targetPosition, float delay)
        {
            return StartCoroutine(SpawnEffectAfterDelay(skill, targetPosition, delay));
        }

        private IEnumerator SpawnEffectAfterDelay(SkillData skill, Vector3 targetPosition, float delay)
        {
            yield return new WaitForSeconds(delay);
            SpawnSkillEffect(skill, targetPosition);
        }
    }
}

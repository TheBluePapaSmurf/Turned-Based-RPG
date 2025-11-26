using UnityEngine;
using System.Collections;
using Soulcast.MonsterSystem;

public class ModelController : MonoBehaviour
{
    [Header("Animation")]
    public Animator animator;

    [Header("Movement Animation")]
    public bool isMoving = false;

    [Header("Visual Effects")]
    public ParticleSystem elementalEffect;
    public Material damageMaterial;

    [Header("Health Bar")]
    public GameObject healthBarPrefab;

    [Header("Damage Numbers")]
    public DamageNumberController damageNumberController;

    [Header("Model Settings")]
    public bool lookAtCamera = false;
    public bool bobAnimation = false;
    public float bobSpeed = 1f;
    public float bobHeight = 0.1f;

    [Header("Combat Visual Feedback")]
    public float damageFlashDuration = 0.5f;
    public Color damageFlashColor = Color.red;

    [Header("Attack Animation Settings")]
    public Transform attackOriginPoint;
    public bool showAttackEffects = true;

    [Header("Audio")]
    public AudioSource audioSource;

    private Vector3 originalPosition;
    private Camera mainCamera;
    private Monster parentMonster;
    private Renderer[] modelRenderers;
    private Material[] originalMaterials;
    private FloatingHealthBar floatingHealthBar;
    private bool isAnimating = false;

    [Header("Performance Settings")]
    public float updateRate = 30f;
    private float lastUpdateTime = 0f;
    private const float DEFAULT_HEALTH_BAR_HEIGHT = 3f;
    private const float DEFAULT_ATTACK_ORIGIN_HEIGHT = 1.5f;
    private const float DEFAULT_ELEMENT_INDICATOR_HEIGHT = 4f;
    private const float DEFAULT_ELEMENT_INDICATOR_SIZE = 0.3f;
    private const float DEFAULT_GLOW_SCALE = 3f;
    private const float DEFAULT_PROJECTILE_SIZE = 0.3f;
    private const float PROJECTILE_TRAVEL_TIME = 0.8f;
    private const int DAMAGE_FLASH_COUNT = 3;
    private const float DAMAGE_FLASH_DURATION = 0.1f;
    private const float HIT_SHAKE_INTENSITY = 0.1f;
    private const float HIT_SHAKE_DURATION = 0.3f;
    private const float DEATH_FADE_TIME = 2f;

    void Start()
    {
        mainCamera = Camera.main;
        parentMonster = GetComponentInParent<Monster>();
        originalPosition = transform.localPosition;

        modelRenderers = GetComponentsInChildren<Renderer>();
        originalMaterials = new Material[modelRenderers.Length];
        for (int i = 0; i < modelRenderers.Length; i++)
        {
            originalMaterials[i] = modelRenderers[i].material;
        }

        if (animator == null)
            animator = GetComponent<Animator>();

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        SetupAttackPoints();
        SetupElementalEffects();
        CreateFloatingHealthBar();
    }

    void Update()
    {
        if (Time.time - lastUpdateTime < 1f / updateRate) return;
        lastUpdateTime = Time.time;

        if (!ShouldUpdate()) return;

        if (lookAtCamera && mainCamera != null && !isAnimating && !isMoving)
        {
            Vector3 directionToCamera = mainCamera.transform.position - transform.position;
            directionToCamera.y = 0;
            if (directionToCamera != Vector3.zero)
            {
                transform.rotation = Quaternion.LookRotation(directionToCamera);
            }
        }

        if (bobAnimation && !isAnimating && !isMoving)
        {
            float bobOffset = Mathf.Sin(Time.time * bobSpeed) * bobHeight;
            transform.localPosition = originalPosition + Vector3.up * bobOffset;
        }
    }

    private bool ShouldUpdate()
    {
        if (parentMonster != null && !parentMonster.isAlive) return false;

        if (mainCamera != null)
        {
            Plane[] planes = GeometryUtility.CalculateFrustumPlanes(mainCamera);
            Bounds bounds = GetComponent<Collider>()?.bounds ?? new Bounds(transform.position, Vector3.one);
            return GeometryUtility.TestPlanesAABB(planes, bounds);
        }

        return true;
    }

    public void TriggerMovementAnimation(bool moving)
    {
        isMoving = moving;

        if (animator != null)
        {
            animator.SetBool("IsMoving", moving);
        }

        Debug.Log($"{gameObject.name} movement animation: {(moving ? "Started" : "Stopped")}");
    }

    void SetupAttackPoints()
    {
        if (attackOriginPoint == null)
        {
            GameObject originPoint = new GameObject("AttackOrigin");
            originPoint.transform.SetParent(transform);
            originPoint.transform.localPosition = Vector3.up * DEFAULT_ATTACK_ORIGIN_HEIGHT;
            attackOriginPoint = originPoint.transform;
        }
    }

    #region Health Bar Management
    private void CreateFloatingHealthBar()
    {
        if (parentMonster == null) return;

        GameObject healthBarObj;

        if (healthBarPrefab != null)
        {
            healthBarObj = Instantiate(healthBarPrefab, transform);
        }
        else
        {
            Debug.LogWarning($"No health bar prefab assigned for {parentMonster.combatEntityData.entityName}. Please assign healthBarPrefab in the inspector.");
            return;
        }

        healthBarObj.transform.localPosition = Vector3.up * DEFAULT_HEALTH_BAR_HEIGHT;
        healthBarObj.name = "FloatingHealthBar";

        floatingHealthBar = healthBarObj.GetComponent<FloatingHealthBar>();
        if (floatingHealthBar != null)
        {
            floatingHealthBar.SetTarget(parentMonster);
            Debug.Log($"Created floating health bar for {parentMonster.combatEntityData.entityName}");
        }
        else
        {
            Debug.LogError("FloatingHealthBar component not found on health bar prefab!");
        }
    }

    public void OnMonsterHealthChanged()
    {
        if (floatingHealthBar != null)
        {
            floatingHealthBar.OnHealthChanged();
        }
    }
    #endregion

    #region Simple Animation System
    public void TriggerAttackAnimation(MonsterAction action, Monster target = null)
    {
        if (isAnimating) return;

        StartCoroutine(PlayAttackAnimation(action, target));
    }

    private IEnumerator PlayAttackAnimation(MonsterAction action, Monster target)
    {
        isAnimating = true;

        if (target != null && action.IsRangedAttack)
        {
            LookAtTarget(target.transform);
        }

        if (action.soundEffect != null && audioSource != null)
        {
            audioSource.PlayOneShot(action.soundEffect);
        }

        string animationTrigger = GetAnimationTrigger(action);
        if (animator != null && !string.IsNullOrEmpty(animationTrigger))
        {
            animator.SetTrigger(animationTrigger);
        }

        float windupTime = GetWindupTime(action);
        yield return new WaitForSeconds(windupTime);

        if (showAttackEffects)
        {
            SpawnAttackEffects(action, target);
        }

        if (action.IsRangedAttack && target != null)
        {
            yield return StartCoroutine(FireProjectile(action, target));
        }

        float animationDuration = GetAnimationDuration(action);
        yield return new WaitForSeconds(animationDuration - windupTime);

        if (action.IsRangedAttack)
        {
            yield return StartCoroutine(ReturnToIdle());
        }

        isAnimating = false;
        Debug.Log($"Completed attack animation for {action.actionName}");
    }

    private string GetAnimationTrigger(MonsterAction action)
    {
        switch (action.type)
        {
            case ActionType.Attack:
                switch (action.category)
                {
                    case ActionCategory.NormalAttack:
                        return "Attack";
                    case ActionCategory.SpecialAttack:
                        return "SpecialAttack";
                    case ActionCategory.Ultimate:
                        return "Ultimate";
                    default:
                        return "Attack";
                }

            case ActionType.Buff:
            case ActionType.Debuff:
            case ActionType.Heal:
                return "Ability";

            default:
                return "Attack";
        }
    }

    private bool IsRangedAttack(MonsterAction action)
    {
        return action.IsRangedAttack;
    }

    private void LookAtTarget(Transform target)
    {
        if (target == null) return;

        Vector3 direction = target.position - transform.position;
        direction.y = 0;

        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    private void SpawnAttackEffects(MonsterAction action, Monster target)
    {
        if (action.effectPrefab != null)
        {
            Vector3 spawnPosition = attackOriginPoint.position;
            GameObject effect = Instantiate(action.effectPrefab, spawnPosition, Quaternion.identity);

            ParticleSystem[] particleSystems = effect.GetComponentsInChildren<ParticleSystem>();
            foreach (ParticleSystem ps in particleSystems)
            {
                if (!ps.isPlaying)
                {
                    ps.Play();
                }
            }

            if (target != null)
            {
                Vector3 directionToTarget = target.transform.position - spawnPosition;
                effect.transform.LookAt(spawnPosition + directionToTarget);
            }

            Destroy(effect, 3f);

            Debug.Log($"Spawned effect for {action.actionName}");
        }
        else
        {
            SpawnDefaultElementalEffect(action, target);
        }
    }

    private void SpawnDefaultElementalEffect(MonsterAction action, Monster target = null)
    {
        if (parentMonster == null || parentMonster.combatEntityData == null) return;

        ElementType element = parentMonster.combatEntityData.GetCurrentElement();
        Color elementColor = ElementalSystem.GetElementColor(element);

        GameObject effectObj = new GameObject($"{action.actionName}_Effect");
        effectObj.transform.position = attackOriginPoint.position;

        Vector3 directionToTarget = Vector3.forward;
        if (target != null)
        {
            directionToTarget = (target.transform.position - attackOriginPoint.position).normalized;
        }

        ParticleSystem particles = effectObj.AddComponent<ParticleSystem>();

        var main = particles.main;
        main.startColor = elementColor;
        main.startLifetime = 1f;
        main.startSpeed = 5f;
        main.maxParticles = 30;

        var shape = particles.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 25f;
        shape.radius = 0.1f;

        effectObj.transform.LookAt(attackOriginPoint.position + directionToTarget);

        var emission = particles.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new ParticleSystem.Burst[]
        {
            new ParticleSystem.Burst(0.0f, 15)
        });

        Destroy(effectObj, 2f);
    }

    private IEnumerator FireProjectile(MonsterAction action, Monster target)
    {
        if (target == null) yield break;

        GameObject projectile = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        projectile.transform.position = attackOriginPoint.position;
        projectile.transform.localScale = Vector3.one * DEFAULT_PROJECTILE_SIZE;
        projectile.name = $"{action.actionName}_Projectile";

        Destroy(projectile.GetComponent<Collider>());

        Renderer projRenderer = projectile.GetComponent<Renderer>();
        if (parentMonster != null && parentMonster.combatEntityData != null)
        {
            Color elementColor = ElementalSystem.GetElementColor(parentMonster.combatEntityData.GetCurrentElement());
            projRenderer.material.color = elementColor;
            projRenderer.material.SetFloat("_Metallic", 0.8f);
            projRenderer.material.SetFloat("_Smoothness", 0.9f);
        }

        TrailRenderer trail = projectile.AddComponent<TrailRenderer>();
        trail.material = projRenderer.material;
        trail.time = 0.5f;
        trail.startWidth = 0.2f;
        trail.endWidth = 0.05f;

        Vector3 startPos = projectile.transform.position;
        Vector3 targetPos = target.transform.position + Vector3.up * 1.5f;
        float travelTime = PROJECTILE_TRAVEL_TIME;
        float elapsedTime = 0f;

        while (elapsedTime < travelTime)
        {
            float t = elapsedTime / travelTime;
            projectile.transform.position = Vector3.Lerp(startPos, targetPos, t);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        projectile.transform.position = targetPos;

        SpawnImpactEffect(targetPos, action);

        Destroy(projectile);
    }

    private void SpawnImpactEffect(Vector3 position, MonsterAction action)
    {
        if (parentMonster == null || parentMonster.combatEntityData == null) return;

        ElementType element = parentMonster.combatEntityData.GetCurrentElement();
        Color elementColor = ElementalSystem.GetElementColor(element);

        GameObject effectObj = new GameObject($"{action.actionName}_Impact");
        effectObj.transform.position = position;

        ParticleSystem particles = effectObj.AddComponent<ParticleSystem>();
        var main = particles.main;
        main.startColor = elementColor;
        main.startLifetime = 0.5f;
        main.startSpeed = 3f;
        main.maxParticles = 20;

        var emission = particles.emission;
        emission.SetBursts(new ParticleSystem.Burst[]
        {
            new ParticleSystem.Burst(0.0f, 20)
        });
        emission.rateOverTime = 0;

        var shape = particles.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.5f;

        Destroy(effectObj, 1f);
    }

    private IEnumerator ReturnToIdle()
    {
        Monster parentMonster = GetComponentInParent<Monster>();
        if (parentMonster != null)
        {
            Quaternion startRot = transform.rotation;
            Quaternion targetRot = parentMonster.transform.rotation;

            float returnTime = 0.3f;
            float elapsedTime = 0f;

            while (elapsedTime < returnTime)
            {
                float t = elapsedTime / returnTime;
                transform.rotation = Quaternion.Lerp(startRot, targetRot, t);
                elapsedTime += Time.deltaTime;
                yield return null;
            }

            transform.rotation = targetRot;
        }
    }

    private float GetWindupTime(MonsterAction action)
    {
        switch (action.category)
        {
            case ActionCategory.NormalAttack:
                return 0.3f;
            case ActionCategory.SpecialAttack:
                return 0.5f;
            case ActionCategory.Ultimate:
                return 0.8f;
            default:
                return 0.3f;
        }
    }

    private float GetAnimationDuration(MonsterAction action)
    {
        switch (action.category)
        {
            case ActionCategory.NormalAttack:
                return 1f;
            case ActionCategory.SpecialAttack:
                return 1.5f;
            case ActionCategory.Ultimate:
                return 2f;
            default:
                return 1f;
        }
    }

    public void TriggerAttackAnimation()
    {
        if (animator != null)
            animator.SetTrigger("Attack");
        Debug.Log($"Triggered basic attack animation for {gameObject.name}");
    }
    #endregion

    #region Other Animation Methods
    public void TriggerHitAnimation()
    {
        if (animator != null)
        {
            animator.SetTrigger("Hit");
            animator.SetBool("IsMoving", false);
        }

        StartCoroutine(EnhancedDamageFlash());
        StartCoroutine(HitShakeEffect());

        OnMonsterHealthChanged();

        Debug.Log($"Triggered hit animation for {gameObject.name}");
    }

    public void TriggerDeathAnimation()
    {
        if (animator != null)
            animator.SetTrigger("Death");

        StartCoroutine(DeathSequence());

        Debug.Log($"Triggered death animation for {gameObject.name}");
    }

    public void SetActiveIndicator(bool isActive)
    {
        if (isActive)
        {
            CreateActiveGlow();
        }
        else
        {
            RemoveActiveGlow();
        }
    }
    #endregion

    #region Visual Effects
    private void SetupElementalEffects()
    {
        if (parentMonster == null || parentMonster.combatEntityData == null) return;

        ElementType element = parentMonster.combatEntityData.GetCurrentElement();

        GameObject lightObj = new GameObject("Elemental_Light");
        lightObj.transform.SetParent(transform);
        lightObj.transform.localPosition = Vector3.up * 2f;

        Light elementLight = lightObj.AddComponent<Light>();
        elementLight.type = LightType.Point;
        elementLight.color = ElementalSystem.GetElementColor(element);
        elementLight.intensity = 0.3f;
        elementLight.range = 3f;

        CreateElementIndicator(element);
    }

    private void CreateElementIndicator(ElementType element)
    {
        GameObject indicator = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        indicator.transform.SetParent(transform);
        indicator.transform.localPosition = Vector3.up * DEFAULT_ELEMENT_INDICATOR_HEIGHT;
        indicator.transform.localScale = Vector3.one * DEFAULT_ELEMENT_INDICATOR_SIZE;
        indicator.name = "Element_Indicator";

        Destroy(indicator.GetComponent<Collider>());

        Renderer renderer = indicator.GetComponent<Renderer>();
        renderer.material.color = ElementalSystem.GetElementColor(element);
        renderer.material.SetFloat("_Metallic", 0.8f);
        renderer.material.SetFloat("_Smoothness", 0.9f);
    }

    private void CreateActiveGlow()
    {
        GameObject glow = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        glow.transform.SetParent(transform);
        glow.transform.localPosition = Vector3.zero;
        glow.transform.localScale = new Vector3(DEFAULT_GLOW_SCALE, 0.1f, DEFAULT_GLOW_SCALE);
        glow.name = "Active_Glow";

        Destroy(glow.GetComponent<Collider>());

        Renderer renderer = glow.GetComponent<Renderer>();
        renderer.material.color = Color.yellow;
        renderer.material.SetFloat("_Metallic", 0f);
        renderer.material.SetFloat("_Smoothness", 1f);
    }

    public void ShowParticleDamageNumber(int damage, bool isCritical = false)
    {
        if (DamageNumberController.Instance != null)
        {
            Vector3 damagePosition = transform.position;
            DamageNumberController.Instance.ShowDamageNumber(damagePosition, damage, isCritical);
        }
        else
        {
            Debug.LogWarning("DamageNumberController.Instance not found! Make sure DamageNumberManager exists in scene.");
        }
    }

    public void ShowHealNumber(int healAmount)
    {
        if (DamageNumberController.Instance != null)
        {
            Vector3 healPosition = transform.position;
            DamageNumberController.Instance.ShowDamageNumber(healPosition, healAmount, false);
        }
    }

    private void RemoveActiveGlow()
    {
        Transform glow = transform.Find("Active_Glow");
        if (glow != null)
        {
            Destroy(glow.gameObject);
        }
    }

    private IEnumerator EnhancedDamageFlash()
    {
        int flashCount = 3;
        float flashDuration = 0.1f;

        for (int i = 0; i < flashCount; i++)
        {
            for (int j = 0; j < modelRenderers.Length; j++)
            {
                if (modelRenderers[j] != null)
                {
                    modelRenderers[j].material.color = damageFlashColor;
                }
            }

            yield return new WaitForSeconds(flashDuration);

            for (int j = 0; j < modelRenderers.Length; j++)
            {
                if (modelRenderers[j] != null && j < originalMaterials.Length)
                {
                    modelRenderers[j].material.color = originalMaterials[j].color;
                }
            }

            yield return new WaitForSeconds(flashDuration);
        }
    }

    private IEnumerator HitShakeEffect()
    {
        Vector3 originalPos = transform.localPosition;
        float shakeIntensity = HIT_SHAKE_INTENSITY;
        float shakeDuration = HIT_SHAKE_DURATION;
        float elapsedTime = 0f;

        while (elapsedTime < shakeDuration)
        {
            float x = Random.Range(-shakeIntensity, shakeIntensity);
            float z = Random.Range(-shakeIntensity, shakeIntensity);

            transform.localPosition = originalPos + new Vector3(x, 0, z);

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = originalPos;
    }

    private IEnumerator DeathSequence()
    {
        if (floatingHealthBar != null)
        {
            floatingHealthBar.gameObject.SetActive(false);
        }

        float fadeTime = DEATH_FADE_TIME;
        float elapsedTime = 0f;

        while (elapsedTime < fadeTime)
        {
            float alpha = 1f - (elapsedTime / fadeTime);

            for (int i = 0; i < modelRenderers.Length; i++)
            {
                if (modelRenderers[i] != null)
                {
                    Color color = modelRenderers[i].material.color;
                    color.a = alpha;
                    modelRenderers[i].material.color = color;
                }
            }

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        gameObject.SetActive(false);
    }
    #endregion
}

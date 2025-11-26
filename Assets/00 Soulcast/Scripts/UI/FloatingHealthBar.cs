using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Linq;
using Soulcast.MonsterSystem;

public class FloatingHealthBar : MonoBehaviour
{
    [Header("UI Components")]
    public Slider healthSlider;
    public TextMeshProUGUI healthText;
    public Image fillImage;
    public Image backgroundImage;

    [Header("Level Display")]
    public TextMeshProUGUI levelText;
    public Image levelBackgroundImage;

    [Header("Buff/Debuff Icons")]
    public Transform buffDebuffContainer;
    public GameObject buffDebuffIconPrefab;
    public int maxVisibleIcons = 6;
    public float iconSpacing = 30f;

    [Header("Settings")]
    public bool faceCamera = true;
    public Vector3 offset = Vector3.up * 2.5f;
    public float smoothTime = 0.1f;

    [Header("Scale Settings")]
    [Range(0.01f, 2f)]
    public float healthBarScale = 0.2f;

    [Header("Colors")]
    public Color healthyColor = Color.green;
    public Color lowHealthColor = Color.red;
    public Color criticalHealthColor = Color.red;
    [Range(0f, 1f)]
    public float lowHealthThreshold = 0.3f;
    [Range(0f, 1f)]
    public float criticalHealthThreshold = 0.15f;

    private Monster targetMonster;
    private Camera mainCamera;
    private Canvas canvas;
    private Vector3 velocity;
    private float lastScale = -1f;

    private Dictionary<BuffDebuffEffect, GameObject> activeIcons = new Dictionary<BuffDebuffEffect, GameObject>();
    private List<ActiveBuffDebuffEffect> lastKnownEffects = new List<ActiveBuffDebuffEffect>();

    void Start()
    {
        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            mainCamera = FindFirstObjectByType<Camera>();
        }

        targetMonster = GetComponentInParent<Monster>();
        canvas = GetComponent<Canvas>();

        SetupCanvas();
        ApplyScale();

        if (targetMonster != null)
        {
            transform.position = targetMonster.transform.position + offset;
            UpdateHealthBar();
            UpdateBuffDebuffIcons();
        }

        Debug.Log($"FloatingHealthBar initialized for {targetMonster?.combatEntityData?.entityName ?? "Unknown"}");
    }

    void SetupCanvas()
    {
        if (canvas != null)
        {
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = mainCamera;

            RectTransform canvasRect = canvas.GetComponent<RectTransform>();
            canvasRect.sizeDelta = new Vector2(1920, 1080);
        }
    }

    void Update()
    {
        if (targetMonster == null) return;

        Vector3 targetPosition = targetMonster.transform.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);

        if (lastScale != healthBarScale)
        {
            ApplyScale();
        }

        UpdateHealthBar();
        UpdateBuffDebuffIcons();
    }

    void LateUpdate()
    {
        if (faceCamera && mainCamera != null)
        {
            FaceCameraYAxisOnly();
        }
    }

    void FaceCameraYAxisOnly()
    {
        Vector3 directionToCamera = mainCamera.transform.position - transform.position;
        directionToCamera.y = 0;

        if (directionToCamera.sqrMagnitude > 0.001f)
        {
            float yRotation = Mathf.Atan2(directionToCamera.x, directionToCamera.z) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
    }

    void ApplyScale()
    {
        transform.localScale = Vector3.one * healthBarScale;
        lastScale = healthBarScale;
    }

    public void UpdateHealthBar()
    {
        if (targetMonster == null || targetMonster.combatEntityData == null) return;

        int currentHP = targetMonster.currentHP;
        int maxHP = targetMonster.combatEntityData.baseHP;
        float healthPercent = (float)currentHP / maxHP;

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHP;
            healthSlider.value = currentHP;
        }

        if (healthText != null)
        {
            healthText.text = $"{currentHP}/{maxHP}";
        }

        UpdateLevelDisplay();
        UpdateHealthBarColor(healthPercent);

        if (!targetMonster.isAlive)
        {
            gameObject.SetActive(false);
        }
    }

    private void UpdateLevelDisplay()
    {
        if (targetMonster == null || targetMonster.combatEntityData == null) return;

        int monsterLevel = GetMonsterLevel();

        if (levelText != null)
        {
            levelText.text = $"{monsterLevel}";
            levelText.color = Color.white;
        }

        if (levelBackgroundImage != null)
        {
            Color elementColor = GetCustomElementColor(targetMonster.combatEntityData.GetCurrentElement());
            levelBackgroundImage.color = elementColor;
        }

        Debug.Log($"Updated level display: Lv.{monsterLevel} with {targetMonster.combatEntityData.GetCurrentElement()} color");
    }

    private Color GetCustomElementColor(ElementType element)
    {
        return element switch
        {
            ElementType.Fire => Color.red,
            ElementType.Water => Color.blue,
            ElementType.Earth => new Color(0.8f, 0.6f, 0.2f, 0.9f),
            ElementType.Dark => new Color(0.3f, 0.1f, 0.4f, 0.9f),
            ElementType.Light => new Color(0.8f, 0.8f, 0.8f, 0.9f),
            _ => Color.white
        };
    }

    private int GetMonsterLevel()
    {
        string entityName = targetMonster.combatEntityData.entityName;
        if (entityName.Contains("Lv."))
        {
            int lvIndex = entityName.IndexOf("Lv.") + 3;
            int spaceIndex = entityName.IndexOf(" ", lvIndex);
            if (spaceIndex == -1) spaceIndex = entityName.IndexOf("(", lvIndex);
            if (spaceIndex == -1) spaceIndex = entityName.Length;

            string levelStr = entityName.Substring(lvIndex, spaceIndex - lvIndex).Trim();
            if (int.TryParse(levelStr, out int extractedLevel))
            {
                return extractedLevel;
            }
        }

        MonsterData monsterData = targetMonster.combatEntityData as MonsterData;
        return monsterData != null ? monsterData.defaultLevel : 1;
    }

    public void UpdateBuffDebuffIcons()
    {
        if (targetMonster == null || buffDebuffContainer == null) return;

        var currentEffects = targetMonster.activeBuffDebuffEffects;

        if (EffectsChanged(currentEffects))
        {
            RefreshBuffDebuffIcons(currentEffects);
            lastKnownEffects = new List<ActiveBuffDebuffEffect>(currentEffects);
        }
        else
        {
            UpdateIconTurnCounters(currentEffects);
        }
    }

    private bool EffectsChanged(List<ActiveBuffDebuffEffect> currentEffects)
    {
        if (currentEffects.Count != lastKnownEffects.Count)
            return true;

        foreach (var current in currentEffects)
        {
            bool found = lastKnownEffects.Any(last =>
                last.effect == current.effect);
            if (!found)
                return true;
        }

        return false;
    }

    private void RefreshBuffDebuffIcons(List<ActiveBuffDebuffEffect> effects)
    {
        ClearAllIcons();

        int iconsToShow = Mathf.Min(effects.Count, maxVisibleIcons);

        for (int i = 0; i < iconsToShow; i++)
        {
            var activeEffect = effects[i];
            CreateBuffDebuffIcon(activeEffect, i);
        }

        if (effects.Count > maxVisibleIcons)
        {
            CreateOverflowIndicator(effects.Count - maxVisibleIcons);
        }
    }

    private void CreateBuffDebuffIcon(ActiveBuffDebuffEffect activeEffect, int index)
    {
        if (buffDebuffIconPrefab == null) return;

        GameObject iconGO = Instantiate(buffDebuffIconPrefab, buffDebuffContainer);

        RectTransform iconRect = iconGO.GetComponent<RectTransform>();
        if (iconRect != null)
        {
            float xPosition = index * iconSpacing;
            iconRect.anchoredPosition = new Vector2(xPosition, 0);
        }

        activeIcons[activeEffect.effect] = iconGO;
    }

    private void CreateOverflowIndicator(int hiddenCount)
    {
        if (buffDebuffIconPrefab == null) return;

        GameObject iconGO = Instantiate(buffDebuffIconPrefab, buffDebuffContainer);

        RectTransform iconRect = iconGO.GetComponent<RectTransform>();
        if (iconRect != null)
        {
            float xPosition = (maxVisibleIcons - 1) * iconSpacing;
            iconRect.anchoredPosition = new Vector2(xPosition, 0);
        }
    }

    private void UpdateIconTurnCounters(List<ActiveBuffDebuffEffect> effects)
    {
        foreach (var effect in effects)
        {
            if (activeIcons.TryGetValue(effect.effect, out GameObject iconGO))
            {
            }
        }
    }

    private void ClearAllIcons()
    {
        foreach (var icon in activeIcons.Values)
        {
            if (icon != null)
                Destroy(icon);
        }
        activeIcons.Clear();
    }

    private void UpdateHealthBarColor(float healthPercent)
    {
        if (fillImage == null) return;

        Color targetColor;

        if (healthPercent <= criticalHealthThreshold)
        {
            targetColor = criticalHealthColor;
            StartPulsingEffect();
        }
        else if (healthPercent <= lowHealthThreshold)
        {
            targetColor = Color.Lerp(criticalHealthColor, lowHealthColor,
                (healthPercent - criticalHealthThreshold) / (lowHealthThreshold - criticalHealthThreshold));
        }
        else
        {
            targetColor = Color.Lerp(lowHealthColor, healthyColor,
                (healthPercent - lowHealthThreshold) / (1f - lowHealthThreshold));
        }

        fillImage.color = targetColor;
    }

    private void StartPulsingEffect()
    {
        if (fillImage != null)
        {
            float pulse = (Mathf.Sin(Time.time * 5f) + 1f) / 2f;
            Color baseColor = criticalHealthColor;
            baseColor.a = Mathf.Lerp(0.5f, 1f, pulse);
            fillImage.color = baseColor;
        }
    }

    public void SetTarget(Monster monster)
    {
        targetMonster = monster;
        UpdateHealthBar();
        UpdateBuffDebuffIcons();
    }

    public void OnHealthChanged()
    {
        UpdateHealthBar();
    }

    public void OnBuffDebuffChanged()
    {
        UpdateBuffDebuffIcons();
    }

    public void SetScale(float newScale)
    {
        healthBarScale = Mathf.Clamp(newScale, 0.01f, 2f);
        ApplyScale();
    }

    private void OnDestroy()
    {
        ClearAllIcons();
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        if (Application.isPlaying)
        {
            ApplyScale();
        }
    }
#endif
}

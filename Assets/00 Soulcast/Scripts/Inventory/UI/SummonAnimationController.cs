using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using Soulcast.Combat.Monsters;
using Soulcast.Combat.Data;
using System;
using System.Collections;
using System.Collections.Generic;

namespace Soulcast.Inventory.UI
{
    public class SummonAnimationController : MonoBehaviour
    {
        public static SummonAnimationController Instance { get; private set; }

        /// <summary>
        /// Fires after the full summon sequence is complete and the canvas has been deactivated.
        /// Triggered for both single and multi-summon flows.
        /// </summary>
        public static event Action OnSummonSequenceComplete;

        [Header("Camera Setup")]
        [SerializeField] private UnityEngine.Camera summonCamera;
        [SerializeField] private Transform modelSpawnPoint;
        [SerializeField] private Vector3 cameraOffset = new Vector3(0, 1.5f, -3f);
        [SerializeField] private float cameraFOV = 40f;

        [Header("Render Texture")]
        [SerializeField] private RawImage renderDisplay;
        [SerializeField] private int renderTextureWidth = 1920;
        [SerializeField] private int renderTextureHeight = 1080;
        
        private RenderTexture renderTexture;

        [Header("Background")]
        [SerializeField] private CanvasGroup blackBackgroundGroup;
        [SerializeField] private RawImage backgroundTexture;
        [SerializeField] private float backgroundFadeDuration = 0.5f;

        [Header("VFX References")]
        [SerializeField] private GameObject summonStartVFX;
        [SerializeField] private GameObject summonSpawnVFX;
        [SerializeField] private GameObject summonCompleteVFX;
        [SerializeField] private Transform vfxSpawnPoint;

        [Header("UI Elements")]
        [SerializeField] private CanvasGroup summonUIGroup;
        [SerializeField] private Image rarityGlowImage;
        [SerializeField] private TextMeshProUGUI tapToContinueText;
        [SerializeField] private SummonMonsterInfoDisplay monsterInfoDisplay;

        [Header("Animation Durations")]
        [Tooltip("Duration of background fade in")]
        [SerializeField] private float fadeInDuration = 0.5f;
        
        [Tooltip("How long the summon VFX plays before monster appears (can be overridden per sequence)")]
        [SerializeField] private float summonVFXDuration = 3.5f;
        
        [Tooltip("Duration of monster scale-up animation")]
        [SerializeField] private float modelSpawnDuration = 1.5f;
        
        [Tooltip("Delay before monster starts revealing after VFX")]
        [SerializeField] private float modelRevealDelay = 0.5f;
        
        [Tooltip("Duration of background fade out")]
        [SerializeField] private float fadeOutDuration = 0.5f;

        [Header("Rarity Colors")]
        [SerializeField] private Color normalColor = Color.white;
        [SerializeField] private Color mythicalColor = new Color(0.5f, 0.2f, 1f);
        [SerializeField] private Color legendaryColor = new Color(1f, 0.8f, 0f);

        private GameObject currentMonsterModel;
        private Animator currentMonsterAnimator;
        private SummonSequenceData currentSequence;
        private bool isPlayingSequence;
        private Action<MonsterData> onSequenceComplete;
        private MonsterInstance currentMonsterInstance;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            // Create RenderTexture
            CreateRenderTexture();

            // Initialize - hide everything
            if (summonCamera != null)
            {
                summonCamera.gameObject.SetActive(false);
            }
            
            if (blackBackgroundGroup != null)
            {
                blackBackgroundGroup.alpha = 0f;
                blackBackgroundGroup.blocksRaycasts = false;
                blackBackgroundGroup.gameObject.SetActive(false);
            }

            if (summonUIGroup != null)
            {
                summonUIGroup.alpha = 0f;
            }

            // Hide render display
            if (renderDisplay != null)
            {
                renderDisplay.gameObject.SetActive(false);
            }

            Debug.Log("[SummonAnimationController] Initialized and ready!");
        }

        private void OnEnable()
        {
            // Ensure singleton reference is set when GameObject is activated
            if (Instance == null)
            {
                Instance = this;
                Debug.Log("[SummonAnimationController] Instance set on Enable");
            }
        }

        private void CreateRenderTexture()
        {
            if (renderTexture != null)
            {
                renderTexture.Release();
                Destroy(renderTexture);
            }

            renderTexture = new RenderTexture(renderTextureWidth, renderTextureHeight, 24);
            renderTexture.antiAliasing = 4; // MSAA for quality
            renderTexture.name = "SummonCameraRT";

            if (summonCamera != null)
            {
                summonCamera.targetTexture = renderTexture;
            }

            if (renderDisplay != null)
            {
                renderDisplay.texture = renderTexture;
            }

            Debug.Log($"[SummonAnimationController] Created RenderTexture: {renderTextureWidth}x{renderTextureHeight}");
        }

        private void Start()
        {
            ValidateSetup();
        }

        private void ValidateSetup()
        {
            bool isValid = true;

            if (summonCamera == null)
            {
                Debug.LogError("[SummonAnimationController] SummonCamera is not assigned!");
                isValid = false;
            }

            if (modelSpawnPoint == null)
            {
                Debug.LogError("[SummonAnimationController] ModelSpawnPoint is not assigned!");
                isValid = false;
            }

            if (blackBackgroundGroup == null)
            {
                Debug.LogWarning("[SummonAnimationController] BlackBackgroundGroup is not assigned!");
            }

            if (vfxSpawnPoint == null)
            {
                Debug.LogWarning("[SummonAnimationController] VFXSpawnPoint is not assigned!");
            }

            if (summonUIGroup == null)
            {
                Debug.LogWarning("[SummonAnimationController] SummonUIGroup is not assigned!");
            }

            if (rarityGlowImage == null)
            {
                Debug.LogWarning("[SummonAnimationController] RarityGlowImage is not assigned!");
            }

            if (tapToContinueText == null)
            {
                Debug.LogWarning("[SummonAnimationController] TapToContinueText is not assigned!");
            }

            if (isValid)
            {
                Debug.Log("[SummonAnimationController] ✓ All required references are assigned!");
            }
            else
            {
                Debug.LogError("[SummonAnimationController] ✗ Missing required references! Animation will not work properly.");
            }
        }

        public void ActivateCanvas()
        {
            gameObject.SetActive(true);
            Debug.Log("[SummonAnimationController] Canvas activated");
        }

        public void DeactivateCanvas()
        {
            gameObject.SetActive(false);
            Debug.Log("[SummonAnimationController] Canvas deactivated");
        }

        public void PlayMultiSummonSequence(List<MonsterInstance> monsters, SummonSequenceData sequenceData, Action<List<MonsterInstance>> onComplete)
        {
            if (isPlayingSequence)
            {
                Debug.LogWarning("[SummonAnimationController] Sequence already playing!");
                return;
            }

            if (monsters == null || monsters.Count == 0)
            {
                Debug.LogError("[SummonAnimationController] No monsters to summon!");
                return;
            }

            if (sequenceData == null)
            {
                Debug.LogError("[SummonAnimationController] SequenceData is null!");
                return;
            }

            StartCoroutine(MultiSummonSequenceCoroutine(monsters, sequenceData, onComplete));
        }

        public void PlaySummonSequence(MonsterData monsterData, MonsterInstance monsterInstance, SummonSequenceData sequenceData, Action<MonsterData> onComplete)
        {
            if (isPlayingSequence)
            {
                Debug.LogWarning("[SummonAnimationController] Sequence already playing!");
                return;
            }

            if (monsterData == null)
            {
                Debug.LogError("[SummonAnimationController] MonsterData is null!");
                return;
            }

            if (sequenceData == null)
            {
                Debug.LogError("[SummonAnimationController] SequenceData is null!");
                return;
            }

            if (monsterData.ModelPrefab == null)
            {
                Debug.LogError($"[SummonAnimationController] Monster '{monsterData.MonsterName}' has no ModelPrefab assigned!");
                return;
            }

            Debug.Log($"[SummonAnimationController] Starting summon sequence for: {monsterData.MonsterName} ({monsterData.BaseStars}★)");
            Debug.Log($"[SummonAnimationController] Using sequence: {sequenceData.sequenceName}");
            Debug.Log($"[SummonAnimationController] Model prefab: {monsterData.ModelPrefab.name}");

            currentSequence = sequenceData;
            currentMonsterInstance = monsterInstance;
            onSequenceComplete = onComplete;
            StartCoroutine(SummonSequenceCoroutine(monsterData));
        }

        private IEnumerator SummonSequenceCoroutine(MonsterData monsterData)
        {
            isPlayingSequence = true;
            Debug.Log("[SummonAnimationController] === SEQUENCE START ===");

            // Phase 1: Fade to black background
            Debug.Log("[SummonAnimationController] Phase 1: Fading to black...");
            yield return FadeInBackground();

            // Phase 2: Activate camera and setup scene
            Debug.Log("[SummonAnimationController] Phase 2: Setting up camera...");
            SetupSummonCamera();

            // Phase 3: Play summon start VFX
            Debug.Log("[SummonAnimationController] Phase 3: Playing summon VFX...");
            yield return PlaySummonStartVFX();

            // Phase 4: Spawn monster model
            Debug.Log($"[SummonAnimationController] Phase 4: Spawning model: {monsterData.ModelPrefab.name}");
            yield return SpawnMonsterModel(monsterData);

            // Phase 5: Play reveal VFX and show model
            Debug.Log("[SummonAnimationController] Phase 5: Revealing monster...");
            yield return RevealMonster(monsterData);

            // Phase 6: Wait for user input
            Debug.Log("[SummonAnimationController] Phase 6: Waiting for user input...");
            yield return WaitForUserInput();

            // Phase 7: Fade out and cleanup
            Debug.Log("[SummonAnimationController] Phase 7: Cleaning up...");
            yield return FadeOutAndCleanup();

            Debug.Log("[SummonAnimationController] === SEQUENCE COMPLETE ===");
            isPlayingSequence = false;
            onSequenceComplete?.Invoke(monsterData);

            // Deactivate canvas after sequence complete
            DeactivateCanvas();

            OnSummonSequenceComplete?.Invoke();
        }

        private IEnumerator MultiSummonSequenceCoroutine(List<MonsterInstance> monsters, SummonSequenceData sequenceData, Action<List<MonsterInstance>> onComplete)
        {
            isPlayingSequence = true;
            currentSequence = sequenceData;
            bool skipRequested = false;

            Debug.Log($"[SummonAnimationController] === MULTI SUMMON START ({monsters.Count} monsters) ===");

            // Phase 1: Fade in background
            yield return FadeInBackground();

            // Phase 2: Setup camera
            SetupSummonCamera();

            // Phase 3-5: Summon each monster sequentially
            for (int i = 0; i < monsters.Count; i++)
            {
                // Check for skip input
                if (CheckSkipInput())
                {
                    Debug.Log("[SummonAnimationController] Skip requested! Jumping to results...");
                    skipRequested = true;
                    break;
                }

                MonsterInstance monster = monsters[i];
                Debug.Log($"[SummonAnimationController] Summoning monster {i + 1}/{monsters.Count}: {monster.MonsterName}");

                // Quick summon VFX
                yield return PlaySummonStartVFX();

                // Spawn and reveal model (shorter duration for multi-summon)
                yield return SpawnMonsterModel(monster.MonsterData);
                yield return RevealMonsterQuick(monster.MonsterData);

                // Short delay before next (unless last monster)
                if (i < monsters.Count - 1)
                {
                    yield return new WaitForSecondsRealtime(0.3f);
                    
                    // Clean up current model
                    if (currentMonsterModel != null)
                    {
                        Destroy(currentMonsterModel);
                        currentMonsterModel = null;
                    }
                }
            }

            // Phase 6: Fade out
            yield return FadeOutAndCleanup();

            Debug.Log("[SummonAnimationController] === MULTI SUMMON COMPLETE ===");
            isPlayingSequence = false;
            onComplete?.Invoke(monsters);

            // Keep canvas active - will be deactivated by result screen
            OnSummonSequenceComplete?.Invoke();
        }

        private bool CheckSkipInput()
        {
            var mouse = UnityEngine.InputSystem.Mouse.current;
            var keyboard = UnityEngine.InputSystem.Keyboard.current;

            if (mouse != null && mouse.leftButton.wasPressedThisFrame)
                return true;
            
            if (keyboard != null && (keyboard.spaceKey.wasPressedThisFrame || keyboard.enterKey.wasPressedThisFrame))
                return true;

            return false;
        }

        private IEnumerator RevealMonsterQuick(MonsterData monsterData)
        {
            if (currentMonsterModel == null) yield break;

            float quickDuration = 0.8f; // Faster than single summon

            // Animate model scale up
            currentMonsterModel.transform.DOScale(Vector3.one, quickDuration)
                .SetEase(Ease.OutBack)
                .SetUpdate(true);

            // Play idle animation
            if (currentMonsterAnimator != null)
            {
                currentMonsterAnimator.SetTrigger("Idle");
            }

            yield return new WaitForSecondsRealtime(quickDuration);
        }

        private IEnumerator FadeInBackground()
        {
            if (blackBackgroundGroup == null) yield break;

            // Show render display
            if (renderDisplay != null)
            {
                renderDisplay.gameObject.SetActive(true);
            }

            blackBackgroundGroup.gameObject.SetActive(true);
            blackBackgroundGroup.blocksRaycasts = true;

            // Fade in black background
            yield return blackBackgroundGroup.DOFade(1f, backgroundFadeDuration)
                .SetEase(Ease.OutQuad)
                .SetUpdate(true)
                .WaitForCompletion();
        }

        private void SetupSummonCamera()
        {
            if (summonCamera == null) return;

            summonCamera.gameObject.SetActive(true);
            summonCamera.fieldOfView = cameraFOV;
            
            // Position camera to look at spawn point
            if (modelSpawnPoint != null)
            {
                summonCamera.transform.position = modelSpawnPoint.position + cameraOffset;
                summonCamera.transform.LookAt(modelSpawnPoint);
                
                Debug.Log($"[SummonAnimationController] Camera positioned at: {summonCamera.transform.position}");
                Debug.Log($"[SummonAnimationController] Camera looking at spawn point: {modelSpawnPoint.position}");
                Debug.Log($"[SummonAnimationController] Camera forward: {summonCamera.transform.forward}");
                Debug.Log($"[SummonAnimationController] Camera FOV: {summonCamera.fieldOfView}");
            }
            else
            {
                Debug.LogError("[SummonAnimationController] ModelSpawnPoint is null! Cannot setup camera.");
            }
        }

        private IEnumerator PlaySummonStartVFX()
        {
            if (vfxSpawnPoint != null)
            {
                // Use sequence VFX if available, otherwise use default
                GameObject vfxPrefab = currentSequence?.summonStartVFX != null 
                    ? currentSequence.summonStartVFX 
                    : summonStartVFX;

                // Get VFX duration from sequence or use default
                float vfxDuration = currentSequence != null && currentSequence.summonVFXDuration > 0 
                    ? currentSequence.summonVFXDuration 
                    : summonVFXDuration;

                if (vfxPrefab != null)
                {
                    Debug.Log($"[SummonAnimationController] Playing summon start VFX: {vfxPrefab.name} for {vfxDuration}s");
                    GameObject vfxInstance = Instantiate(vfxPrefab, vfxSpawnPoint.position, vfxSpawnPoint.rotation);
                    
                    // Try to play the main particle system
                    ParticleSystem mainParticle = vfxInstance.GetComponent<ParticleSystem>();
                    if (mainParticle != null)
                    {
                        Debug.Log($"[SummonAnimationController] Found main ParticleSystem, playing...");
                        
                        // Ensure it uses unscaled time (works during pause)
                        var mainModule = mainParticle.main;
                        mainModule.useUnscaledTime = true;
                        
                        mainParticle.Play(true); // Play with children
                    }
                    else
                    {
                        Debug.LogWarning($"[SummonAnimationController] No ParticleSystem on root of {vfxPrefab.name}");
                    }
                    
                    // Also get all child particle systems
                    ParticleSystem[] particles = vfxInstance.GetComponentsInChildren<ParticleSystem>();
                    Debug.Log($"[SummonAnimationController] Found {particles.Length} particle systems in VFX");
                    
                    foreach (var ps in particles)
                    {
                        // Ensure unscaled time
                        var module = ps.main;
                        module.useUnscaledTime = true;
                        
                        if (!ps.isPlaying)
                        {
                            Debug.Log($"[SummonAnimationController] Starting particle: {ps.gameObject.name}");
                            ps.Play();
                        }
                    }

                    yield return new WaitForSecondsRealtime(vfxDuration);

                    Destroy(vfxInstance, 2f);
                }
                else
                {
                    Debug.LogWarning("[SummonAnimationController] No summon start VFX assigned, skipping...");
                    // Still wait the duration for timing consistency
                    yield return new WaitForSecondsRealtime(vfxDuration);
                }
            }
        }

        private IEnumerator SpawnMonsterModel(MonsterData monsterData)
        {
            if (monsterData == null || monsterData.ModelPrefab == null)
            {
                Debug.LogError("[SummonAnimationController] Monster data or model prefab is null!");
                yield break;
            }

            if (modelSpawnPoint == null)
            {
                Debug.LogError("[SummonAnimationController] ModelSpawnPoint is not assigned!");
                yield break;
            }

            // Instantiate monster model
            Debug.Log($"[SummonAnimationController] Instantiating: {monsterData.ModelPrefab.name} at {modelSpawnPoint.position}");
            currentMonsterModel = Instantiate(monsterData.ModelPrefab, modelSpawnPoint.position, modelSpawnPoint.rotation);
            currentMonsterAnimator = currentMonsterModel.GetComponent<Animator>();

            if (currentMonsterModel == null)
            {
                Debug.LogError("[SummonAnimationController] Failed to instantiate monster model!");
                yield break;
            }

            // Set animator to Unscaled Time so it works during Time.timeScale = 0
            if (currentMonsterAnimator != null)
            {
                currentMonsterAnimator.updateMode = AnimatorUpdateMode.UnscaledTime;
                Debug.Log($"[SummonAnimationController] Monster instantiated successfully! Animator set to UnscaledTime");
            }
            else
            {
                Debug.Log($"[SummonAnimationController] Monster instantiated successfully! No Animator found");
            }

            // Start hidden (scale 0)
            currentMonsterModel.transform.localScale = Vector3.zero;

            yield return new WaitForSecondsRealtime(modelRevealDelay);
        }

        private IEnumerator RevealMonster(MonsterData monsterData)
        {
            if (currentMonsterModel == null) yield break;

            // Get spawn duration from sequence or use default
            float spawnDuration = currentSequence != null && currentSequence.modelSpawnDuration > 0 
                ? currentSequence.modelSpawnDuration 
                : modelSpawnDuration;

            // Play spawn VFX
            GameObject spawnVFXPrefab = currentSequence?.summonSpawnVFX != null 
                ? currentSequence.summonSpawnVFX 
                : summonSpawnVFX;

            if (spawnVFXPrefab != null)
            {
                Debug.Log($"[SummonAnimationController] Playing spawn VFX: {spawnVFXPrefab.name}");
                GameObject vfxInstance = Instantiate(spawnVFXPrefab, currentMonsterModel.transform.position, Quaternion.identity);
                
                // Try to play the main particle system
                ParticleSystem mainParticle = vfxInstance.GetComponent<ParticleSystem>();
                if (mainParticle != null)
                {
                    var mainModule = mainParticle.main;
                    mainModule.useUnscaledTime = true;
                    mainParticle.Play(true); // Play with children
                }
                
                // Auto-play all particle systems
                ParticleSystem[] particles = vfxInstance.GetComponentsInChildren<ParticleSystem>();
                foreach (var ps in particles)
                {
                    var module = ps.main;
                    module.useUnscaledTime = true;
                    
                    if (!ps.isPlaying)
                    {
                        ps.Play();
                    }
                }
                
                Destroy(vfxInstance, 5f);
            }

            Debug.Log($"[SummonAnimationController] Revealing monster with {spawnDuration}s animation");

            // Animate model scale up
            currentMonsterModel.transform.DOScale(Vector3.one, spawnDuration)
                .SetEase(Ease.OutBack)
                .SetUpdate(true);

            // Play idle animation if available
            if (currentMonsterAnimator != null)
            {
                currentMonsterAnimator.SetTrigger("Idle");
            }

            yield return new WaitForSecondsRealtime(spawnDuration);

            // Move monster to the left (-2.5 on X axis)
            Debug.Log($"[SummonAnimationController] Moving monster to X: -2.5");
            Vector3 targetPosition = currentMonsterModel.transform.position;
            targetPosition.x -= 2.5f;
            
            yield return currentMonsterModel.transform.DOMove(targetPosition, 0.5f)
                .SetEase(Ease.OutQuad)
                .SetUpdate(true)
                .WaitForCompletion();

            // Now show UI after monster has moved
            // Show rarity glow
            if (rarityGlowImage != null)
            {
                Color rarityColor = GetRarityColor(monsterData.BaseStars);
                rarityGlowImage.color = new Color(rarityColor.r, rarityColor.g, rarityColor.b, 0f);
                rarityGlowImage.DOFade(0.8f, 0.5f).SetUpdate(true);
            }

            // Display monster info
            if (monsterInfoDisplay != null)
            {
                monsterInfoDisplay.DisplayMonsterInfo(monsterData, currentMonsterInstance);
            }

            // Fade in UI
            if (summonUIGroup != null)
            {
                summonUIGroup.DOFade(1f, 0.5f).SetUpdate(true);
            }

            // Play celebrate animation
            if (currentMonsterAnimator != null && currentSequence != null && !string.IsNullOrEmpty(currentSequence.celebrateAnimationTrigger))
            {
                currentMonsterAnimator.SetTrigger(currentSequence.celebrateAnimationTrigger);
            }

            // Show tap to continue
            if (tapToContinueText != null)
            {
                tapToContinueText.DOFade(1f, 0.3f).SetUpdate(true).SetLoops(-1, LoopType.Yoyo);
            }
        }

        private IEnumerator WaitForUserInput()
        {
            // Wait for user to click/tap using new Input System
            var mouse = UnityEngine.InputSystem.Mouse.current;
            var keyboard = UnityEngine.InputSystem.Keyboard.current;

            while (true)
            {
                // Check mouse click
                if (mouse != null && mouse.leftButton.wasPressedThisFrame)
                {
                    Debug.Log("[SummonAnimationController] User clicked mouse!");
                    break;
                }

                // Check keyboard (Space or Enter)
                if (keyboard != null)
                {
                    if (keyboard.spaceKey.wasPressedThisFrame || keyboard.enterKey.wasPressedThisFrame)
                    {
                        Debug.Log("[SummonAnimationController] User pressed Space/Enter!");
                        break;
                    }
                }

                yield return null;
            }
        }

        private IEnumerator FadeOutAndCleanup()
        {
            // Stop tap to continue animation
            if (tapToContinueText != null)
            {
                tapToContinueText.DOKill();
            }

            // Fade out UI
            if (summonUIGroup != null)
            {
                summonUIGroup.DOFade(0f, fadeOutDuration).SetUpdate(true);
            }

            // Fade out background
            if (blackBackgroundGroup != null)
            {
                yield return blackBackgroundGroup.DOFade(0f, fadeOutDuration)
                    .SetEase(Ease.InQuad)
                    .SetUpdate(true)
                    .WaitForCompletion();
                
                blackBackgroundGroup.blocksRaycasts = false;
                blackBackgroundGroup.gameObject.SetActive(false);
            }

            // Hide render display
            if (renderDisplay != null)
            {
                renderDisplay.gameObject.SetActive(false);
            }

            // Cleanup monster model
            if (currentMonsterModel != null)
            {
                Destroy(currentMonsterModel);
                currentMonsterModel = null;
                currentMonsterAnimator = null;
            }

            // Clear monster instance reference
            currentMonsterInstance = null;

            // Deactivate camera
            if (summonCamera != null)
            {
                summonCamera.gameObject.SetActive(false);
            }
        }

        private Color GetRarityColor(int stars)
        {
            if (stars >= 5) return legendaryColor;
            if (stars >= 4) return mythicalColor;
            return normalColor;
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;

            // Cleanup render texture
            if (renderTexture != null)
            {
                renderTexture.Release();
                Destroy(renderTexture);
            }

            // Cleanup any active sequences
            DOTween.Kill(this);
        }
    }
}

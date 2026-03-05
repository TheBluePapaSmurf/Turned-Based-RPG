using UnityEngine;

namespace Soulcast.SceneManagement
{
    /// <summary>
    /// ScriptableObject that defines all settings for a teleporter.
    /// Supports both same-scene and cross-scene teleportation.
    /// </summary>
    [CreateAssetMenu(fileName = "New Teleporter Config", menuName = "Soul Casters/Scene Management/Teleporter Configuration")]
    public class TeleporterConfiguration : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private string teleporterName;

        [TextArea(2, 4)]
        [SerializeField] private string description;

        [Header("Teleport Settings")]
        [Tooltip("Whether this teleporter moves the player within the same scene or to a different scene.")]
        [SerializeField] private TeleportMode teleportMode = TeleportMode.SameScene;

        [Tooltip("The spawn point label where the player will arrive at the destination.")]
        [SerializeField] private SpawnPointLabel targetSpawnLabel = SpawnPointLabel.A;

        [Header("Cross-Scene (only used when TeleportMode is CrossScene)")]
        [Tooltip("The target scene to load. Only required when teleport mode is CrossScene.")]
        [SerializeField] private SceneReference targetScene;

        [Header("Audio")]
        [Tooltip("Custom transition sound. If null, the SceneTransitionController's default sound is used.")]
        [SerializeField] private AudioClip transitionSound;

        [Header("Transition Overrides")]
        [Tooltip("Override fade duration. Set to -1 to use the default from SceneTransitionController.")]
        [SerializeField] private float customFadeDuration = -1f;

        public string TeleporterName => teleporterName;
        public string Description => description;
        public TeleportMode TeleportMode => teleportMode;
        public SpawnPointLabel TargetSpawnLabel => targetSpawnLabel;
        public SceneReference TargetScene => targetScene;
        public AudioClip TransitionSound => transitionSound;
        public float CustomFadeDuration => customFadeDuration;
        public bool HasCustomFadeDuration => customFadeDuration > 0f;

        private void OnValidate()
        {
            if (string.IsNullOrWhiteSpace(teleporterName))
            {
                teleporterName = name;
            }

            if (teleportMode == TeleportMode.CrossScene && (targetScene == null || !targetScene.IsValid))
            {
                Debug.LogWarning($"[TeleporterConfiguration] '{teleporterName}' is set to CrossScene but has no valid target scene!", this);
            }
        }
    }
}

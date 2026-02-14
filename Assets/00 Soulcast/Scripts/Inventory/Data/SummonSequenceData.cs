using UnityEngine;

namespace Soulcast.Inventory.UI
{
    [CreateAssetMenu(fileName = "New Summon Sequence", menuName = "Soulcast/Inventory/Summon Sequence Data")]
    public class SummonSequenceData : ScriptableObject
    {
        [Header("Sequence Info")]
        [Tooltip("Name of this summon sequence (Normal, Mythical, Legendary)")]
        public string sequenceName;

        [Header("VFX")]
        [Tooltip("VFX GameObject prefab played at the start of summoning")]
        public GameObject summonStartVFX;
        
        [Tooltip("VFX GameObject prefab played when monster spawns/reveals")]
        public GameObject summonSpawnVFX;
        
        [Tooltip("VFX GameObject prefab played after monster is fully revealed")]
        public GameObject summonCompleteVFX;

        [Header("Background")]
        [Tooltip("Optional background texture for this summon type")]
        public Texture backgroundTexture;
        
        [Tooltip("Background color tint")]
        public Color backgroundColor = Color.black;

        [Header("Camera")]
        [Tooltip("Camera distance from monster")]
        public float cameraDistance = 3f;
        
        [Tooltip("Camera height offset")]
        public float cameraHeight = 1.5f;
        
        [Tooltip("Camera field of view")]
        public float cameraFOV = 40f;

        [Header("Animation")]
        [Tooltip("Animation trigger to play when monster is revealed (e.g., 'Celebrate', 'Victory')")]
        public string celebrateAnimationTrigger = "Idle";
        
        [Tooltip("Duration of the summon VFX phase")]
        public float summonVFXDuration = 2f;
        
        [Tooltip("Duration of the model spawn animation")]
        public float modelSpawnDuration = 1.5f;

        [Header("Audio")]
        [Tooltip("Audio clip played during summon start")]
        public AudioClip summonStartAudio;
        
        [Tooltip("Audio clip played when monster reveals")]
        public AudioClip summonRevealAudio;
        
        [Tooltip("Audio clip for monster reveal (rarity-specific)")]
        public AudioClip rarityRevealAudio;
    }
}

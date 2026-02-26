using UnityEngine;
using Soulcast.CharacterCustomization;

namespace Soulcast.NPCSystem
{
    [ExecuteInEditMode]
    public class NPCGenerator : MonoBehaviour
    {
        [Header("Model Prefab")]
        [Tooltip("The base character model prefab (same as player model)")]
        [SerializeField] private GameObject characterModelPrefab;

        [Header("Customization")]
        [Tooltip("Character customization data for appearance randomization")]
        [SerializeField] private CharacterCustomizationData customizationData;

        [Header("Dialogue")]
        [Tooltip("Title of the Pixel Crushers conversation to start when interacting with this NPC. Must match a conversation title in the SoulcastDialogueDatabase.")]
        [SerializeField] private string npcConversationTitle = "";

        [Tooltip("Interaction distance for dialogue trigger")]
        [SerializeField] private float interactionDistance = 3f;

        [Header("Collider Settings")]
        [Tooltip("Type of collider to add")]
        [SerializeField] private ColliderType colliderType = ColliderType.Capsule;

        [SerializeField] private Vector3 capsuleCenter = new Vector3(0f, 1f, 0f);
        [SerializeField] private float capsuleRadius = 0.5f;
        [SerializeField] private float capsuleHeight = 2f;

        [SerializeField] private Vector3 boxCenter = new Vector3(0f, 1f, 0f);
        [SerializeField] private Vector3 boxSize = new Vector3(0.5f, 2f, 0.5f);

        [Header("NPC Settings")]
        [Tooltip("Name for the generated NPC")]
        [SerializeField] private string npcName = "NPC";

        [Header("Optional Features")]
        [Tooltip("Enable facial hair (allows Head03, Head04, Head05 and mustaches)")]
        [SerializeField] private bool enableFacialHair = false;

        [Tooltip("Chance to equip weapons (0-100%)")]
        [SerializeField, Range(0f, 100f)] private float weaponChance = 30f;

        [Tooltip("Chance to equip accessories (0-100%)")]
        [SerializeField, Range(0f, 100f)] private float accessoryChance = 20f;

        [Tooltip("Chance to equip cloaks (0-100%)")]
        [SerializeField, Range(0f, 100f)] private float cloakChance = 15f;

        [Header("Appearance Override")]
        [Tooltip("Use specific appearance instead of randomizing")]
        [SerializeField] private bool useSpecificAppearance = false;
        [SerializeField] private CharacterAppearanceData specificAppearance = new CharacterAppearanceData();

        public enum ColliderType
        {
            Capsule,
            Box,
            Sphere
        }

        public GameObject CharacterModelPrefab => characterModelPrefab;
        public CharacterCustomizationData CustomizationData => customizationData;
        /// <summary>Conversation title as defined in the SoulcastDialogueDatabase.</summary>
        public string NPCConversationTitle => npcConversationTitle;
        public float InteractionDistance => interactionDistance;
        public ColliderType ColliderTypeValue => colliderType;
        public Vector3 CapsuleCenter => capsuleCenter;
        public float CapsuleRadius => capsuleRadius;
        public float CapsuleHeight => capsuleHeight;
        public Vector3 BoxCenter => boxCenter;
        public Vector3 BoxSize => boxSize;
        public string NPCName => npcName;
        public bool UseSpecificAppearance => useSpecificAppearance;
        public CharacterAppearanceData SpecificAppearance => specificAppearance;
        public bool EnableFacialHair => enableFacialHair;
        public float WeaponChance => weaponChance;
        public float AccessoryChance => accessoryChance;
        public float CloakChance => cloakChance;

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, 0.3f);

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, interactionDistance);

            switch (colliderType)
            {
                case ColliderType.Capsule:
                    DrawCapsuleGizmo();
                    break;
                case ColliderType.Box:
                    DrawBoxGizmo();
                    break;
                case ColliderType.Sphere:
                    DrawSphereGizmo();
                    break;
            }
        }

        private void DrawCapsuleGizmo()
        {
            Gizmos.color = new Color(0f, 1f, 0f, 0.3f);
            Gizmos.DrawWireSphere(transform.position + capsuleCenter + Vector3.up * (capsuleHeight / 2 - capsuleRadius), capsuleRadius);
            Gizmos.DrawWireSphere(transform.position + capsuleCenter - Vector3.up * (capsuleHeight / 2 - capsuleRadius), capsuleRadius);
        }

        private void DrawBoxGizmo()
        {
            Gizmos.color = new Color(0f, 1f, 0f, 0.3f);
            Gizmos.DrawWireCube(transform.position + boxCenter, boxSize);
        }

        private void DrawSphereGizmo()
        {
            Gizmos.color = new Color(0f, 1f, 0f, 0.3f);
            Gizmos.DrawWireSphere(transform.position + new Vector3(0f, 1f, 0f), 0.5f);
        }
    }
}

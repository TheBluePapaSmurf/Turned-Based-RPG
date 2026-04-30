using UnityEngine;

namespace Soulcast.Combat.Data
{
    [CreateAssetMenu(fileName = "New Element", menuName = "Soul Casters/Data/Element Data")]
    public class ElementData : ScriptableObject
    {
        [Header("Identity")]
        [ReadOnly]
        [SerializeField] private string elementId;
        [SerializeField] private string elementName;
        [SerializeField] private ElementType elementType;
        [SerializeField] [TextArea(3, 5)] private string description;

        [Header("Visuals")]
        [SerializeField] private Sprite icon;
        [SerializeField] private Sprite elementBackground;
        [SerializeField] private GameObject particleEffectPrefab;

        [Header("Audio")]
        [SerializeField] private AudioClip skillCastSound;
        [SerializeField] private AudioClip hitSound;

        public string ElementId => elementId;
        public string ElementName => elementName;
        public ElementType ElementType => elementType;
        public string Description => description;
        public Sprite Icon => icon;
        public Sprite ElementBackground => elementBackground;
        public GameObject ParticleEffectPrefab => particleEffectPrefab;
        public AudioClip SkillCastSound => skillCastSound;
        public AudioClip HitSound => hitSound;

        private void OnValidate()
        {
            if (string.IsNullOrEmpty(elementId))
            {
                GenerateUniqueId();
            }

            if (string.IsNullOrEmpty(elementName))
            {
                elementName = elementType.ToString();
            }
        }

        private void Reset()
        {
            GenerateUniqueId();
        }

        private void GenerateUniqueId()
        {
            elementId = $"ELEMENT_{System.Guid.NewGuid().ToString().ToUpper().Replace("-", "")}";
#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
#endif
        }
    }
}

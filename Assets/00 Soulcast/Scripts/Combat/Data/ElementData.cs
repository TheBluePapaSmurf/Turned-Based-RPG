using UnityEngine;

namespace Soulcast.Combat.Data
{
    [CreateAssetMenu(fileName = "New Element", menuName = "Soul Casters/Data/Element Data")]
    public class ElementData : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private string elementName;
        [SerializeField] private ElementType elementType;
        [SerializeField] [TextArea(3, 5)] private string description;

        [Header("Visuals")]
        [SerializeField] private Sprite icon;
        [SerializeField] private Color primaryColor = Color.white;
        [SerializeField] private Color secondaryColor = Color.white;
        [SerializeField] private GameObject particleEffectPrefab;

        [Header("Audio")]
        [SerializeField] private AudioClip skillCastSound;
        [SerializeField] private AudioClip hitSound;

        public string ElementName => elementName;
        public ElementType ElementType => elementType;
        public string Description => description;
        public Sprite Icon => icon;
        public Color PrimaryColor => primaryColor;
        public Color SecondaryColor => secondaryColor;
        public GameObject ParticleEffectPrefab => particleEffectPrefab;
        public AudioClip SkillCastSound => skillCastSound;
        public AudioClip HitSound => hitSound;

        private void OnValidate()
        {
            if (string.IsNullOrEmpty(elementName))
            {
                elementName = elementType.ToString();
            }

            if (primaryColor == Color.white)
            {
                primaryColor = elementType.GetElementColor();
            }
        }
    }
}

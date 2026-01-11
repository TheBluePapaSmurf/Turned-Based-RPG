using UnityEngine;

namespace Soulcast.Inventory
{
    [CreateAssetMenu(fileName = "New Material", menuName = "Soul Casters/Data/Material Data")]
    public class MaterialData : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private string materialId;
        [SerializeField] private string materialName;
        [SerializeField] [TextArea(2, 4)] private string description;

        [Header("Type")]
        [SerializeField] private MaterialType materialType;
        [SerializeField] private MaterialRarity rarity;

        [Header("Visuals")]
        [SerializeField] private Sprite icon;
        [SerializeField] private Color backgroundColor = Color.white;

        [Header("Stack Settings")]
        [SerializeField] private int maxStackSize = 999;

        public string MaterialId => materialId;
        public string MaterialName => materialName;
        public string Description => description;
        public MaterialType MaterialType => materialType;
        public MaterialRarity Rarity => rarity;
        public Sprite Icon => icon;
        public Color BackgroundColor => backgroundColor;
        public int MaxStackSize => maxStackSize;

        private void OnValidate()
        {
            if (string.IsNullOrEmpty(materialId))
            {
                GenerateUniqueId();
            }
        }

        private void Reset()
        {
            GenerateUniqueId();
        }

        private void GenerateUniqueId()
        {
            materialId = $"MATERIAL_{System.Guid.NewGuid().ToString().ToUpper().Replace("-", "")}";
#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
#endif
        }
    }

    public enum MaterialType
    {
        Evolution,
        Awakening,
        SkillUpgrade,
        Crafting,
        Special
    }

    public enum MaterialRarity
    {
        Common,
        Uncommon,
        Rare,
        Epic,
        Legendary
    }
}

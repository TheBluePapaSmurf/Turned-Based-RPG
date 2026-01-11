using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Soulcast.Inventory
{
    [CreateAssetMenu(fileName = "MaterialDatabase", menuName = "Soul Casters/Database/Material Database")]
    public class MaterialDatabase : ScriptableObject
    {
        [SerializeField] private List<MaterialData> allMaterials = new List<MaterialData>();

        public IReadOnlyList<MaterialData> AllMaterials => allMaterials;

        public MaterialData GetMaterialById(string materialId)
        {
            return allMaterials.FirstOrDefault(m => m.MaterialId == materialId);
        }

        public MaterialData GetMaterialByName(string materialName)
        {
            return allMaterials.FirstOrDefault(m => m.MaterialName.Equals(materialName, System.StringComparison.OrdinalIgnoreCase));
        }

        public List<MaterialData> GetMaterialsByType(MaterialType materialType)
        {
            return allMaterials.Where(m => m.MaterialType == materialType).ToList();
        }

        public List<MaterialData> GetMaterialsByRarity(MaterialRarity rarity)
        {
            return allMaterials.Where(m => m.Rarity == rarity).ToList();
        }

#if UNITY_EDITOR
        [ContextMenu("Refresh Material List")]
        private void RefreshMaterialList()
        {
            allMaterials.Clear();
            string[] guids = UnityEditor.AssetDatabase.FindAssets("t:MaterialData");
            
            foreach (string guid in guids)
            {
                string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                MaterialData material = UnityEditor.AssetDatabase.LoadAssetAtPath<MaterialData>(path);
                if (material != null && !allMaterials.Contains(material))
                {
                    allMaterials.Add(material);
                }
            }

            UnityEditor.EditorUtility.SetDirty(this);
            Debug.Log($"Material Database refreshed. Found {allMaterials.Count} materials.");
        }
#endif
    }
}

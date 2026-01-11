using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Soulcast.Combat;
using Soulcast.Combat.Data;

namespace Soulcast.Inventory
{
    [CreateAssetMenu(fileName = "MonsterDatabase", menuName = "Soul Casters/Database/Monster Database")]
    public class MonsterDatabase : ScriptableObject
    {
        [SerializeField] private List<MonsterData> allMonsters = new List<MonsterData>();

        public IReadOnlyList<MonsterData> AllMonsters => allMonsters;

        public MonsterData GetMonsterById(string monsterId)
        {
            return allMonsters.FirstOrDefault(m => m.MonsterId == monsterId);
        }

        public MonsterData GetMonsterByName(string monsterName)
        {
            return allMonsters.FirstOrDefault(m => m.MonsterName.Equals(monsterName, System.StringComparison.OrdinalIgnoreCase));
        }

        public List<MonsterData> GetMonstersByElement(ElementType elementType)
        {
            return allMonsters.Where(m => m.Element?.ElementType == elementType).ToList();
        }

        public List<MonsterData> GetMonstersByStars(int stars)
        {
            return allMonsters.Where(m => m.BaseStars == stars).ToList();
        }

        public List<MonsterData> GetMonstersByRole(MonsterRole role)
        {
            return allMonsters.Where(m => m.Role == role).ToList();
        }

#if UNITY_EDITOR
        [ContextMenu("Refresh Monster List")]
        private void RefreshMonsterList()
        {
            allMonsters.Clear();
            string[] guids = UnityEditor.AssetDatabase.FindAssets("t:MonsterData");
            
            foreach (string guid in guids)
            {
                string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                MonsterData monster = UnityEditor.AssetDatabase.LoadAssetAtPath<MonsterData>(path);
                if (monster != null && !allMonsters.Contains(monster))
                {
                    allMonsters.Add(monster);
                }
            }

            UnityEditor.EditorUtility.SetDirty(this);
            Debug.Log($"Monster Database refreshed. Found {allMonsters.Count} monsters.");
        }
#endif
    }
}

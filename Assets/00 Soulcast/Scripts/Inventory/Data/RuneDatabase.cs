using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Soulcast.Combat.Data;

namespace Soulcast.Inventory
{
    [CreateAssetMenu(fileName = "RuneDatabase", menuName = "Soul Casters/Database/Rune Database")]
    public class RuneDatabase : ScriptableObject
    {
        [SerializeField] private List<RuneData> allRunes = new List<RuneData>();

        public IReadOnlyList<RuneData> AllRunes => allRunes;

        public RuneData GetRuneById(string runeId)
        {
            return allRunes.FirstOrDefault(r => r.RuneId == runeId);
        }

        public List<RuneData> GetRunesBySlot(RuneSlot slot)
        {
            return allRunes.Where(r => r.Slot == slot).ToList();
        }

        public List<RuneData> GetRunesBySetType(RuneSetType setType)
        {
            return allRunes.Where(r => r.SetType == setType).ToList();
        }

        public List<RuneData> GetRunesByRarity(RuneRarity rarity)
        {
            return allRunes.Where(r => r.Rarity == rarity).ToList();
        }

        public List<RuneData> GetRunesBySetAndRarity(RuneSetType setType, RuneRarity rarity)
        {
            return allRunes.Where(r => r.SetType == setType && r.Rarity == rarity).ToList();
        }

#if UNITY_EDITOR
        [ContextMenu("Refresh Rune List")]
        private void RefreshRuneList()
        {
            allRunes.Clear();
            string[] guids = UnityEditor.AssetDatabase.FindAssets("t:RuneData");
            
            foreach (string guid in guids)
            {
                string path = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
                RuneData rune = UnityEditor.AssetDatabase.LoadAssetAtPath<RuneData>(path);
                if (rune != null && !allRunes.Contains(rune))
                {
                    allRunes.Add(rune);
                }
            }

            UnityEditor.EditorUtility.SetDirty(this);
            Debug.Log($"Rune Database refreshed. Found {allRunes.Count} runes.");
        }
#endif
    }
}

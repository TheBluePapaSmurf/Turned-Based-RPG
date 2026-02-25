using UnityEngine;
using Soulcast.Inventory;
using Soulcast.SaveSystem;

namespace Soulcast.Testing
{
    public class SaveSystemTest : MonoBehaviour
    {
        [ContextMenu("Test Soul Fragments Save")]
        public void TestSoulFragmentsSave()
        {
            if (InventoryManager.Instance == null)
            {
                Debug.LogError("InventoryManager not found!");
                return;
            }

            Debug.Log("=== TESTING SOUL FRAGMENTS SAVE ===");
            
            var allFragments = InventoryManager.Instance.GetAllSoulFragments();
            Debug.Log($"Total monsters with fragments: {allFragments.Count}");
            
            foreach (var kvp in allFragments)
            {
                string monsterId = kvp.Key;
                int fragmentCount = kvp.Value;
                
                var monsterData = InventoryManager.Instance.MonsterDatabase?.GetMonsterById(monsterId);
                string monsterName = monsterData?.MonsterName ?? "Unknown";
                
                Debug.Log($"  {monsterName} (ID: {monsterId}): {fragmentCount} fragments");
            }
            
            Debug.Log("=== END SOUL FRAGMENTS TEST ===");
        }

        [ContextMenu("Test Skill Levels Save")]
        public void TestSkillLevelsSave()
        {
            if (InventoryManager.Instance == null)
            {
                Debug.LogError("InventoryManager not found!");
                return;
            }

            Debug.Log("=== TESTING SKILL LEVELS SAVE ===");
            
            var allSkillLevels = InventoryManager.Instance.GetAllSkillLevels();
            Debug.Log($"Total skills with levels: {allSkillLevels.Count}");
            
            foreach (var kvp in allSkillLevels)
            {
                string skillId = kvp.Key;
                int skillLevel = kvp.Value;
                
                Debug.Log($"  Skill ID: {skillId} - Level: {skillLevel}");
            }
            
            Debug.Log("=== END SKILL LEVELS TEST ===");
        }

        [ContextMenu("Add Test Fragments")]
        public void AddTestFragments()
        {
            if (InventoryManager.Instance == null)
            {
                Debug.LogError("InventoryManager not found!");
                return;
            }

            var allMonsters = InventoryManager.Instance.Monsters;
            if (allMonsters == null || allMonsters.Count == 0)
            {
                Debug.LogWarning("No monsters in inventory to test with!");
                return;
            }

            foreach (var monster in allMonsters)
            {
                if (monster != null)
                {
                    int testAmount = Random.Range(10, 100);
                    InventoryManager.Instance.AddSoulFragments(monster.MonsterId, testAmount);
                    Debug.Log($"Added {testAmount} fragments for {monster.MonsterName}");
                }
            }

            Debug.Log("Test fragments added! Now save the game and reload to verify.");
        }

        [ContextMenu("Trigger Manual Save")]
        public void TriggerManualSave()
        {
            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.SaveGame();
                Debug.Log("Manual save triggered! Check if soul fragments are saved.");
            }
            else
            {
                Debug.LogError("SaveManager not found!");
            }
        }
    }
}

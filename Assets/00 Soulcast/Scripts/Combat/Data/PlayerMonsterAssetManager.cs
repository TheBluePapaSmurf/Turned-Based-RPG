using UnityEngine;

namespace Soulcast.Combat.Data
{
    public static class PlayerMonsterAssetManager
    {
        private const string PlayerMonsterAssetPath = "PlayerMonsterData";
        private static MonsterData cachedPlayerMonster;
        
        public static void SavePlayerMonsterAsset(MonsterData playerMonster)
        {
            if (playerMonster == null)
            {
                Debug.LogError("[PlayerMonsterAssetManager] Cannot save null MonsterData");
                return;
            }
            
            cachedPlayerMonster = playerMonster;
            
            Debug.Log($"[PlayerMonsterAssetManager] Player monster cached in memory: {playerMonster.MonsterName} (ID: {playerMonster.MonsterId})");
        }
        
        public static MonsterData LoadPlayerMonsterAsset()
        {
            if (cachedPlayerMonster != null)
            {
                Debug.Log($"[PlayerMonsterAssetManager] Loaded player monster from cache: {cachedPlayerMonster.MonsterName}");
                return cachedPlayerMonster;
            }
            
            Debug.LogWarning("[PlayerMonsterAssetManager] No cached player monster found");
            return null;
        }
        
        public static bool PlayerMonsterExists()
        {
            return cachedPlayerMonster != null;
        }
        
        public static void ClearPlayerMonster()
        {
            cachedPlayerMonster = null;
            Debug.Log("[PlayerMonsterAssetManager] Player monster cache cleared");
        }
        
        public static string GetPlayerMonsterId()
        {
            return cachedPlayerMonster != null ? cachedPlayerMonster.MonsterId : null;
        }
    }
}

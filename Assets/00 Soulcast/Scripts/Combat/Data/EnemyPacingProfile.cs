using UnityEngine;

namespace Soulcast.Combat.Data
{
    [CreateAssetMenu(fileName = "EnemyPacingProfile", menuName = "Soul Casters/Combat/Enemy Pacing Profile")]
    public class EnemyPacingProfile : ScriptableObject
    {
        [Header("Chapter/Zone Pacing Multipliers")]
        [Tooltip("Pacing configurations for different chapters/zones")]
        [SerializeField] private ChapterPacing[] chapterPacings = new ChapterPacing[]
        {
            new ChapterPacing { chapterId = 1, hpMultiplier = 0.75f, defMultiplier = 0.85f, atkMultiplier = 1.0f, spdMultiplier = 1.0f },
            new ChapterPacing { chapterId = 2, hpMultiplier = 0.85f, defMultiplier = 0.92f, atkMultiplier = 1.0f, spdMultiplier = 1.0f },
            new ChapterPacing { chapterId = 3, hpMultiplier = 1.0f, defMultiplier = 1.0f, atkMultiplier = 1.0f, spdMultiplier = 1.0f },
        };

        [Header("Default Fallback")]
        [Tooltip("Default multipliers for chapters not explicitly defined")]
        [SerializeField] private ChapterPacing defaultPacing = new ChapterPacing 
        { 
            chapterId = -1, 
            hpMultiplier = 1.0f, 
            defMultiplier = 1.0f, 
            atkMultiplier = 1.0f, 
            spdMultiplier = 1.0f 
        };

        public ChapterPacing GetPacingForChapter(int chapterId)
        {
            foreach (var pacing in chapterPacings)
            {
                if (pacing.chapterId == chapterId)
                    return pacing;
            }
            return defaultPacing;
        }

        public void ApplyPacing(ref BaseStats stats, int chapterId)
        {
            ChapterPacing pacing = GetPacingForChapter(chapterId);
            
            stats = new BaseStats(
                Mathf.RoundToInt(stats.healthPoints * pacing.hpMultiplier),
                Mathf.RoundToInt(stats.attack * pacing.atkMultiplier),
                Mathf.RoundToInt(stats.defense * pacing.defMultiplier),
                Mathf.RoundToInt(stats.speed * pacing.spdMultiplier),
                stats.criticalRate,
                stats.criticalDamage,
                stats.accuracy,
                stats.resistance
            );
        }
    }

    [System.Serializable]
    public struct ChapterPacing
    {
        [Tooltip("Chapter/Zone ID (-1 for default)")]
        public int chapterId;

        [Tooltip("HP multiplier for enemies in this chapter")]
        [Range(0.1f, 2.0f)]
        public float hpMultiplier;

        [Tooltip("Defense multiplier for enemies in this chapter")]
        [Range(0.1f, 2.0f)]
        public float defMultiplier;

        [Tooltip("Attack multiplier for enemies in this chapter (optional tuning)")]
        [Range(0.1f, 2.0f)]
        public float atkMultiplier;

        [Tooltip("Speed multiplier for enemies in this chapter (optional tuning)")]
        [Range(0.1f, 2.0f)]
        public float spdMultiplier;
    }
}

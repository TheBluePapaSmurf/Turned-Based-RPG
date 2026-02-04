using UnityEngine;
using Soulcast.Combat.Data;

namespace Soulcast.Combat.Systems
{
    public class StatsPacingTester : MonoBehaviour
    {
        [Header("Test Configuration")]
        [SerializeField] private MonsterData testMonster;
        [SerializeField] private int testStars = 3;
        
        [Header("Level Comparison")]
        [SerializeField] private int earlyLevel = 5;
        [SerializeField] private int midLevel = 20;
        [SerializeField] private int lateLevel = 40;
        
        [Header("Chapter Testing")]
        [SerializeField] private int earlyChapter = 1;
        [SerializeField] private int lateChapter = 5;
        
        [Header("Profile Overrides (Optional)")]
        [SerializeField] private LevelScalingProfile customLevelScaling;
        [SerializeField] private EnemyPacingProfile customEnemyPacing;

        [ContextMenu("Test Early vs Late Pacing")]
        public void TestPacing()
        {
            if (testMonster == null)
            {
                Debug.LogError("No test monster assigned!");
                return;
            }

            Debug.Log("========== PACING TEST: EARLY VS LATE GAME ==========\n");

            Debug.Log("--- EARLY GAME ---");
            StatsCalculator.DebugPrintStats(testMonster, earlyLevel, testStars, false, 0, customLevelScaling, customEnemyPacing);
            StatsCalculator.DebugPrintStats(testMonster, earlyLevel, testStars, true, earlyChapter, customLevelScaling, customEnemyPacing);

            Debug.Log("\n--- MID GAME ---");
            StatsCalculator.DebugPrintStats(testMonster, midLevel, testStars, false, 0, customLevelScaling, customEnemyPacing);
            StatsCalculator.DebugPrintStats(testMonster, midLevel, testStars, true, earlyChapter, customLevelScaling, customEnemyPacing);

            Debug.Log("\n--- LATE GAME ---");
            StatsCalculator.DebugPrintStats(testMonster, lateLevel, testStars, false, 0, customLevelScaling, customEnemyPacing);
            StatsCalculator.DebugPrintStats(testMonster, lateLevel, testStars, true, lateChapter, customLevelScaling, customEnemyPacing);

            Debug.Log("\n========== GROWTH COMPARISON ==========");
            string comparison = StatsCalculator.GetStatsComparison(
                testMonster, earlyLevel, lateLevel, testStars, false);
            Debug.Log(comparison);
        }

        [ContextMenu("Test Chapter Pacing Differences")]
        public void TestChapterPacing()
        {
            if (testMonster == null)
            {
                Debug.LogError("No test monster assigned!");
                return;
            }

            Debug.Log("========== CHAPTER PACING TEST (Same Level, Different Chapters) ==========\n");

            for (int chapter = 1; chapter <= 5; chapter++)
            {
                StatsCalculator.DebugPrintStats(testMonster, midLevel, testStars, true, chapter, customLevelScaling, customEnemyPacing);
            }
        }

        [ContextMenu("Test All Roles at Early Level")]
        public void TestAllRolesEarly()
        {
            if (testMonster == null)
            {
                Debug.LogError("No test monster assigned!");
                return;
            }

            Debug.Log($"========== ALL ROLES AT LEVEL {earlyLevel} ==========\n");
            
            MonsterRole originalRole = testMonster.Role;
            
            foreach (MonsterRole role in System.Enum.GetValues(typeof(MonsterRole)))
            {
                typeof(MonsterData).GetField("role", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                    ?.SetValue(testMonster, role);
                
                StatsCalculator.DebugPrintStats(testMonster, earlyLevel, testStars, false, 0, customLevelScaling, customEnemyPacing);
            }
            
            typeof(MonsterData).GetField("role", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(testMonster, originalRole);
        }

        [ContextMenu("Calculate TTK Examples")]
        public void CalculateTTKExamples()
        {
            if (testMonster == null)
            {
                Debug.LogError("No test monster assigned!");
                return;
            }

            Debug.Log("========== TIME-TO-KILL (TTK) ESTIMATES ==========\n");

            BaseStats earlyPlayerStats = StatsCalculator.CalculateFinalStats(testMonster, earlyLevel, testStars, null, false);
            BaseStats earlyEnemyStats = StatsCalculator.CalculateFinalStats(testMonster, earlyLevel, testStars, null, true, earlyChapter, customLevelScaling, customEnemyPacing);

            int earlyDamagePerHit = Mathf.Max(1, earlyPlayerStats.attack - earlyEnemyStats.defense / 2);
            int earlyHitsToKill = Mathf.CeilToInt((float)earlyEnemyStats.healthPoints / earlyDamagePerHit);

            Debug.Log($"EARLY GAME (Lvl {earlyLevel}, Ch{earlyChapter}):");
            Debug.Log($"  Player ATK: {earlyPlayerStats.attack} | Enemy HP: {earlyEnemyStats.healthPoints}, DEF: {earlyEnemyStats.defense}");
            Debug.Log($"  Est. Damage/Hit: {earlyDamagePerHit} | Hits to Kill: {earlyHitsToKill}\n");

            BaseStats latePlayerStats = StatsCalculator.CalculateFinalStats(testMonster, lateLevel, testStars, null, false);
            BaseStats lateEnemyStats = StatsCalculator.CalculateFinalStats(testMonster, lateLevel, testStars, null, true, lateChapter, customLevelScaling, customEnemyPacing);

            int lateDamagePerHit = Mathf.Max(1, latePlayerStats.attack - lateEnemyStats.defense / 2);
            int lateHitsToKill = Mathf.CeilToInt((float)lateEnemyStats.healthPoints / lateDamagePerHit);

            Debug.Log($"LATE GAME (Lvl {lateLevel}, Ch{lateChapter}):");
            Debug.Log($"  Player ATK: {latePlayerStats.attack} | Enemy HP: {lateEnemyStats.healthPoints}, DEF: {lateEnemyStats.defense}");
            Debug.Log($"  Est. Damage/Hit: {lateDamagePerHit} | Hits to Kill: {lateHitsToKill}\n");

            Debug.Log($"TTK Change: {earlyHitsToKill} hits (early) -> {lateHitsToKill} hits (late)");
        }
    }
}

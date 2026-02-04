using UnityEngine;
using Soulcast.Combat.Data;
using Soulcast.Combat.Systems;

namespace Soulcast.Combat.Examples
{
    public class ExampleEncounterIntegration : MonoBehaviour
    {
        [Header("Encounter Configuration")]
        [SerializeField] private int currentChapter = 1;
        [SerializeField] private MonsterData[] enemyMonsters;
        [SerializeField] private int enemyLevel = 5;
        [SerializeField] private int enemyStars = 2;

        [Header("Player Configuration")]
        [SerializeField] private MonsterData playerMonster;
        [SerializeField] private int playerLevel = 5;
        [SerializeField] private int playerStars = 3;
        [SerializeField] private RuneData[] playerRunes;

        [Header("Custom Profiles (Optional)")]
        [Tooltip("Leave null to use defaults from Resources")]
        [SerializeField] private LevelScalingProfile customLevelScaling;
        [SerializeField] private EnemyPacingProfile customEnemyPacing;

        private void Start()
        {
            InitializeEncounter();
        }

        private void InitializeEncounter()
        {
            InitializePlayerStats();
            
            InitializeEnemyStats();
        }

        private void InitializePlayerStats()
        {
            if (playerMonster == null)
            {
                Debug.LogWarning("No player monster assigned!");
                return;
            }

            BaseStats playerStats = StatsCalculator.CalculateFinalStats(
                playerMonster,
                playerLevel,
                playerStars,
                playerRunes,
                isEnemy: false,
                chapterId: 0,
                levelScalingOverride: customLevelScaling
            );

            Debug.Log($"[PLAYER] {playerMonster.MonsterName} (Lvl {playerLevel}, {playerStars}★)");
            Debug.Log($"  HP: {playerStats.healthPoints} | ATK: {playerStats.attack} | " +
                      $"DEF: {playerStats.defense} | SPD: {playerStats.speed}");
            Debug.Log($"  Crit: {playerStats.criticalRate}% ({playerStats.criticalDamage}%) | " +
                      $"Acc: {playerStats.accuracy}% | Res: {playerStats.resistance}%");
        }

        private void InitializeEnemyStats()
        {
            if (enemyMonsters == null || enemyMonsters.Length == 0)
            {
                Debug.LogWarning("No enemy monsters assigned!");
                return;
            }

            Debug.Log($"\n[ENEMIES - Chapter {currentChapter}]");

            foreach (var enemyData in enemyMonsters)
            {
                if (enemyData == null) continue;

                BaseStats enemyStats = StatsCalculator.CalculateFinalStats(
                    enemyData,
                    enemyLevel,
                    enemyStars,
                    null,
                    isEnemy: true,
                    chapterId: currentChapter,
                    levelScalingOverride: customLevelScaling,
                    enemyPacingOverride: customEnemyPacing
                );

                Debug.Log($"  {enemyData.MonsterName} (Lvl {enemyLevel}, {enemyStars}★, {enemyData.Role})");
                Debug.Log($"    HP: {enemyStats.healthPoints} | ATK: {enemyStats.attack} | " +
                          $"DEF: {enemyStats.defense} | SPD: {enemyStats.speed}");

                EstimateTTK(enemyStats);
            }
        }

        private void EstimateTTK(BaseStats enemyStats)
        {
            if (playerMonster == null) return;

            BaseStats playerStats = StatsCalculator.CalculateFinalStats(
                playerMonster,
                playerLevel,
                playerStars,
                playerRunes,
                isEnemy: false
            );

            int estimatedDamage = Mathf.Max(1, playerStats.attack - enemyStats.defense / 2);
            int hitsToKill = Mathf.CeilToInt((float)enemyStats.healthPoints / estimatedDamage);

            Debug.Log($"    Est. TTK: {hitsToKill} hits (~{estimatedDamage} dmg/hit)");
        }

        [ContextMenu("Compare Chapter Difficulties")]
        private void CompareChapterDifficulties()
        {
            if (enemyMonsters == null || enemyMonsters.Length == 0 || enemyMonsters[0] == null)
            {
                Debug.LogWarning("No enemy monster assigned!");
                return;
            }

            var testEnemy = enemyMonsters[0];

            Debug.Log($"===== CHAPTER DIFFICULTY COMPARISON =====");
            Debug.Log($"Enemy: {testEnemy.MonsterName} (Lvl {enemyLevel}, {enemyStars}★)\n");

            for (int chapter = 1; chapter <= 5; chapter++)
            {
                BaseStats stats = StatsCalculator.CalculateFinalStats(
                    testEnemy,
                    enemyLevel,
                    enemyStars,
                    null,
                    isEnemy: true,
                    chapterId: chapter,
                    levelScalingOverride: customLevelScaling,
                    enemyPacingOverride: customEnemyPacing
                );

                Debug.Log($"Chapter {chapter}: HP={stats.healthPoints} ATK={stats.attack} DEF={stats.defense}");
            }
        }

        [ContextMenu("Compare Level Progression")]
        private void CompareLevelProgression()
        {
            if (playerMonster == null)
            {
                Debug.LogWarning("No player monster assigned!");
                return;
            }

            Debug.Log($"===== LEVEL PROGRESSION COMPARISON =====");
            Debug.Log($"Monster: {playerMonster.MonsterName} ({playerStars}★)\n");

            int[] testLevels = { 1, 5, 10, 15, 20, 25, 30, 40, 50 };

            foreach (int level in testLevels)
            {
                BaseStats stats = StatsCalculator.CalculateFinalStats(
                    playerMonster,
                    level,
                    playerStars,
                    null,
                    isEnemy: false,
                    levelScalingOverride: customLevelScaling
                );

                Debug.Log($"Lvl {level,2}: HP={stats.healthPoints,5} ATK={stats.attack,4} " +
                          $"DEF={stats.defense,4} SPD={stats.speed,3}");
            }
        }

        [ContextMenu("Test Early vs Late TTK")]
        private void TestEarlyVsLateTTK()
        {
            if (playerMonster == null || enemyMonsters == null || enemyMonsters.Length == 0 || enemyMonsters[0] == null)
            {
                Debug.LogWarning("Missing monster assignments!");
                return;
            }

            Debug.Log($"===== TTK COMPARISON: EARLY vs LATE GAME =====\n");

            TestTTKAtLevel(5, 1, "EARLY GAME");
            Debug.Log("");
            TestTTKAtLevel(20, 3, "MID GAME");
            Debug.Log("");
            TestTTKAtLevel(40, 5, "LATE GAME");
        }

        private void TestTTKAtLevel(int level, int chapter, string label)
        {
            var testEnemy = enemyMonsters[0];

            BaseStats playerStats = StatsCalculator.CalculateFinalStats(
                playerMonster, level, playerStars, playerRunes, false);

            BaseStats enemyStats = StatsCalculator.CalculateFinalStats(
                testEnemy, level, enemyStars, null, true, chapter,
                customLevelScaling, customEnemyPacing);

            int damage = Mathf.Max(1, playerStats.attack - enemyStats.defense / 2);
            int hits = Mathf.CeilToInt((float)enemyStats.healthPoints / damage);

            Debug.Log($"{label} (Lvl {level}, Chapter {chapter}):");
            Debug.Log($"  Player ATK: {playerStats.attack}");
            Debug.Log($"  Enemy HP: {enemyStats.healthPoints}, DEF: {enemyStats.defense}");
            Debug.Log($"  Damage/Hit: {damage}");
            Debug.Log($"  Hits to Kill: {hits}");
        }
    }
}

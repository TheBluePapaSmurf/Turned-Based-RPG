using Soulcast.Combat.Data;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Soulcast.Editor
{
    public class RuneGeneratorWindow : EditorWindow
    {
        private int runeCount = 1;
        private RuneSetType selectedSetType = RuneSetType.Energy;
        private RuneSlot selectedSlot = RuneSlot.Slot1;
        private RuneRarity selectedRarity = RuneRarity.Common;
        private string outputPath = "Assets/00 Soulcast/Data/Runes";
        
        private Vector2 scrollPosition;
        private bool randomizeSlot = false;
        private bool randomizeRarity = false;
        private bool showStatGuide = false;

        [MenuItem("Soul Casters/Rune Generator")]
        public static void ShowWindow()
        {
            var window = GetWindow<RuneGeneratorWindow>("Rune Generator");
            window.minSize = new Vector2(400, 500);
        }

        private void OnGUI()
        {
            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);

            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("Rune Generator", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Generate randomized runes with proper stats, sub-stats, and icons automatically assigned.", MessageType.Info);
            EditorGUILayout.Space(5);

            EditorGUILayout.LabelField("Generation Settings", EditorStyles.boldLabel);
            runeCount = EditorGUILayout.IntSlider("Number of Runes", runeCount, 1, 100);
            
            EditorGUILayout.Space(10);
            
            selectedSetType = (RuneSetType)EditorGUILayout.EnumPopup("Set Type", selectedSetType);
            
            EditorGUILayout.Space(5);
            randomizeSlot = EditorGUILayout.Toggle("Randomize Slot", randomizeSlot);
            if (!randomizeSlot)
            {
                selectedSlot = (RuneSlot)EditorGUILayout.EnumPopup("Slot", selectedSlot);
            }
            
            EditorGUILayout.Space(5);
            randomizeRarity = EditorGUILayout.Toggle("Randomize Rarity", randomizeRarity);
            if (!randomizeRarity)
            {
                selectedRarity = (RuneRarity)EditorGUILayout.EnumPopup("Rarity", selectedRarity);
            }
            
            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("Output Settings", EditorStyles.boldLabel);
            
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Output Path:", GUILayout.Width(80));
            outputPath = EditorGUILayout.TextField(outputPath);
            if (GUILayout.Button("Browse", GUILayout.Width(60)))
            {
                string path = EditorUtility.OpenFolderPanel("Select Output Folder", "Assets", "");
                if (!string.IsNullOrEmpty(path))
                {
                    if (path.StartsWith(Application.dataPath))
                    {
                        outputPath = "Assets" + path.Substring(Application.dataPath.Length);
                    }
                }
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(10);
            
            EditorGUILayout.HelpBox(GetGenerationInfo(), MessageType.Info);

            EditorGUILayout.Space(5);
            
            showStatGuide = EditorGUILayout.Foldout(showStatGuide, "Stat Generation Guide", true);
            if (showStatGuide)
            {
                EditorGUILayout.HelpBox(GetStatGuideInfo(), MessageType.None);
            }

            EditorGUILayout.Space(10);

            GUI.backgroundColor = Color.green;
            if (GUILayout.Button("Generate Runes", GUILayout.Height(40)))
            {
                GenerateRunes();
            }
            GUI.backgroundColor = Color.white;

            EditorGUILayout.Space(10);
            
            if (GUILayout.Button("Open Runes Folder", GUILayout.Height(30)))
            {
                EditorUtility.RevealInFinder(outputPath);
            }

            EditorGUILayout.EndScrollView();
        }

        private string GetGenerationInfo()
        {
            string info = $"Will generate {runeCount} rune(s) of type {selectedSetType}";
            
            if (randomizeSlot)
                info += " with random slots";
            else
                info += $" in slot {selectedSlot}";
                
            if (randomizeRarity)
                info += " with random rarities.";
            else
                info += $" with {selectedRarity} rarity.";
                
            return info;
        }

        private string GetStatGuideInfo()
        {
            return "Main Stats by Slot:\n" +
                   "• Slot 1: ATK (Flat only)\n" +
                   "• Slot 2: ATK/DEF/HP (Flat or %), SPD\n" +
                   "• Slot 3: DEF (Flat only)\n" +
                   "• Slot 4: ATK%/DEF%/HP%, Crit Rate, Crit Damage\n" +
                   "• Slot 5: HP (Flat only)\n" +
                   "• Slot 6: ATK%/DEF%/HP%, Accuracy, Resistance\n\n" +
                   "Main Stat Ranges (No Overlap!):\n" +
                   "HP% (Common→Ancient): 18-27, 28-37, 38-47, 48-57, 58-67%\n" +
                   "HP Flat: 360-675, 675-1125, 1125-1688, 1688-2363, 2363-3150\n" +
                   "ATK/DEF Flat: 36-68, 68-113, 113-169, 169-236, 236-315 (90% lower)\n" +
                   "Crit Rate: 15-22, 23-30, 31-38, 39-46, 47-57%\n" +
                   "Crit Dmg: 25-39, 40-54, 55-69, 70-84, 85-99%\n" +
                   "Speed: 10-16, 17-23, 24-30, 31-37, 38-44\n\n" +
                   "Sub-Stats Count (Fixed by Rarity):\n" +
                   "• Common: 0 | Rare: 1 | Heroic: 2\n" +
                   "• Legendary: 3 | Ancient: 4";
        }

        private void GenerateRunes()
        {
            if (!AssetDatabase.IsValidFolder(outputPath))
            {
                EditorUtility.DisplayDialog("Invalid Path", 
                    $"Output path '{outputPath}' does not exist. Please select a valid folder.", "OK");
                return;
            }

            int successCount = 0;
            
            EditorUtility.DisplayProgressBar("Generating Runes", "Starting generation...", 0f);
            
            for (int i = 0; i < runeCount; i++)
            {
                float progress = (float)i / runeCount;
                EditorUtility.DisplayProgressBar("Generating Runes", 
                    $"Generating rune {i + 1} of {runeCount}...", progress);
                
                RuneSlot slot = randomizeSlot ? GetRandomSlot() : selectedSlot;
                RuneRarity rarity = randomizeRarity ? GetRandomRarity() : selectedRarity;
                
                if (GenerateSingleRune(selectedSetType, slot, rarity))
                {
                    successCount++;
                }
            }

            EditorUtility.ClearProgressBar();
            
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EditorUtility.DisplayDialog("Generation Complete", 
                $"Successfully generated {successCount} out of {runeCount} rune(s)!\n\nCheck the output folder: {outputPath}", "OK");
        }

        private bool GenerateSingleRune(RuneSetType setType, RuneSlot slot, RuneRarity rarity)
        {
            RuneData rune = CreateInstance<RuneData>();
            
            string runeName = $"{setType}_{rarity}_{slot}_{System.Guid.NewGuid().ToString().Substring(0, 8)}";
            
            RuneStat mainStat = RuneStatGenerator.GetMainStatForSlot(slot);
            int mainStatValue = RuneStatGenerator.GetMainStatValue(mainStat, rarity);
            RuneSubStat[] subStats = RuneStatGenerator.GenerateSubStats(rarity, mainStat);
            Sprite icon = LoadRuneIcon(setType);
            
            rune.SetRuneProperties(runeName, slot, setType, rarity, mainStat, mainStatValue, subStats, icon);
            
            string assetPath = $"{outputPath}/{runeName}.asset";
            assetPath = AssetDatabase.GenerateUniqueAssetPath(assetPath);
            
            AssetDatabase.CreateAsset(rune, assetPath);
            
            return true;
        }

        private Sprite LoadRuneIcon(RuneSetType setType)
        {
            string iconPath = $"Assets/00 Soulcast/2D/Icons/Rune Icons/{setType}_Rune_Icon.png";
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(iconPath);
            
            if (sprite == null)
            {
                Debug.LogWarning($"Could not find icon for {setType} at path: {iconPath}");
            }
            
            return sprite;
        }

        private RuneSlot GetRandomSlot()
        {
            return (RuneSlot)Random.Range(1, 7);
        }

        private RuneRarity GetRandomRarity()
        {
            return (RuneRarity)Random.Range(0, System.Enum.GetValues(typeof(RuneRarity)).Length);
        }
    }

    public static class RuneStatGenerator
    {
        private static readonly Dictionary<RuneSlot, RuneStat[]> SlotMainStats = new Dictionary<RuneSlot, RuneStat[]>
        {
            { RuneSlot.Slot1, new[] { RuneStat.AttackFlat } },
            { RuneSlot.Slot2, new[] { RuneStat.AttackFlat, RuneStat.AttackPercent, RuneStat.DefenseFlat, RuneStat.DefensePercent, RuneStat.HealthPointsFlat, RuneStat.HealthPointsPercent, RuneStat.SpeedFlat } },
            { RuneSlot.Slot3, new[] { RuneStat.DefenseFlat } },
            { RuneSlot.Slot4, new[] { RuneStat.AttackPercent, RuneStat.DefensePercent, RuneStat.HealthPointsPercent, RuneStat.CriticalRate, RuneStat.CriticalDamage } },
            { RuneSlot.Slot5, new[] { RuneStat.HealthPointsFlat } },
            { RuneSlot.Slot6, new[] { RuneStat.AttackPercent, RuneStat.DefensePercent, RuneStat.HealthPointsPercent, RuneStat.Accuracy, RuneStat.Resistance } }
        };

        public static RuneStat GetMainStatForSlot(RuneSlot slot)
        {
            if (SlotMainStats.TryGetValue(slot, out RuneStat[] possibleStats))
            {
                return possibleStats[Random.Range(0, possibleStats.Length)];
            }
            return RuneStat.AttackFlat;
        }

        public static int GetMainStatValue(RuneStat stat, RuneRarity rarity)
        {
            bool isPercentage = stat == RuneStat.AttackPercent || stat == RuneStat.DefensePercent || 
                                stat == RuneStat.HealthPointsPercent;
            bool isCritRate = stat == RuneStat.CriticalRate;
            bool isCritDmg = stat == RuneStat.CriticalDamage;
            bool isAccRes = stat == RuneStat.Accuracy || stat == RuneStat.Resistance;
            bool isSpeed = stat == RuneStat.SpeedFlat;
            bool isHPFlat = stat == RuneStat.HealthPointsFlat;
            bool isATKFlat = stat == RuneStat.AttackFlat;
            bool isDEFFlat = stat == RuneStat.DefenseFlat;

            if (isPercentage)
            {
                return rarity switch
                {
                    RuneRarity.Common => Random.Range(18, 28),
                    RuneRarity.Rare => Random.Range(28, 38),
                    RuneRarity.Heroic => Random.Range(38, 48),
                    RuneRarity.Legendary => Random.Range(48, 58),
                    RuneRarity.Ancient => Random.Range(58, 68),
                    _ => 18
                };
            }
            else if (isCritRate)
            {
                return rarity switch
                {
                    RuneRarity.Common => Random.Range(15, 23),
                    RuneRarity.Rare => Random.Range(23, 31),
                    RuneRarity.Heroic => Random.Range(31, 39),
                    RuneRarity.Legendary => Random.Range(39, 47),
                    RuneRarity.Ancient => Random.Range(47, 58),
                    _ => 15
                };
            }
            else if (isCritDmg)
            {
                return rarity switch
                {
                    RuneRarity.Common => Random.Range(25, 40),
                    RuneRarity.Rare => Random.Range(40, 55),
                    RuneRarity.Heroic => Random.Range(55, 70),
                    RuneRarity.Legendary => Random.Range(70, 85),
                    RuneRarity.Ancient => Random.Range(85, 100),
                    _ => 25
                };
            }
            else if (isAccRes)
            {
                return rarity switch
                {
                    RuneRarity.Common => Random.Range(15, 23),
                    RuneRarity.Rare => Random.Range(23, 31),
                    RuneRarity.Heroic => Random.Range(31, 39),
                    RuneRarity.Legendary => Random.Range(39, 47),
                    RuneRarity.Ancient => Random.Range(47, 58),
                    _ => 15
                };
            }
            else if (isSpeed)
            {
                return rarity switch
                {
                    RuneRarity.Common => Random.Range(10, 17),
                    RuneRarity.Rare => Random.Range(17, 24),
                    RuneRarity.Heroic => Random.Range(24, 31),
                    RuneRarity.Legendary => Random.Range(31, 38),
                    RuneRarity.Ancient => Random.Range(38, 45),
                    _ => 10
                };
            }
            else if (isHPFlat)
            {
                return rarity switch
                {
                    RuneRarity.Common => Random.Range(360, 675),
                    RuneRarity.Rare => Random.Range(675, 1125),
                    RuneRarity.Heroic => Random.Range(1125, 1688),
                    RuneRarity.Legendary => Random.Range(1688, 2363),
                    RuneRarity.Ancient => Random.Range(2363, 3150),
                    _ => 360
                };
            }
            else if (isATKFlat || isDEFFlat)
            {
                return rarity switch
                {
                    RuneRarity.Common => Random.Range(36, 68),
                    RuneRarity.Rare => Random.Range(68, 113),
                    RuneRarity.Heroic => Random.Range(113, 169),
                    RuneRarity.Legendary => Random.Range(169, 236),
                    RuneRarity.Ancient => Random.Range(236, 315),
                    _ => 36
                };
            }

            return 0;
        }

        public static RuneSubStat[] GenerateSubStats(RuneRarity rarity, RuneStat mainStat)
        {
            int subStatCount = rarity switch
            {
                RuneRarity.Common => 0,
                RuneRarity.Rare => 1,
                RuneRarity.Heroic => 2,
                RuneRarity.Legendary => 3,
                RuneRarity.Ancient => 4,
                _ => 0
            };

            if (subStatCount == 0)
            {
                return new RuneSubStat[0];
            }

            RuneSubStat[] subStats = new RuneSubStat[subStatCount];
            List<RuneStat> availableStats = new List<RuneStat>();
            
            foreach (RuneStat stat in System.Enum.GetValues(typeof(RuneStat)))
            {
                if (stat != mainStat)
                {
                    availableStats.Add(stat);
                }
            }

            for (int i = 0; i < subStatCount && availableStats.Count > 0; i++)
            {
                int randomIndex = Random.Range(0, availableStats.Count);
                RuneStat selectedStat = availableStats[randomIndex];
                availableStats.RemoveAt(randomIndex);

                int value = GetSubStatValue(selectedStat, rarity);
                subStats[i] = new RuneSubStat(selectedStat, value);
            }

            return subStats;
        }

        private static int GetSubStatValue(RuneStat stat, RuneRarity rarity)
        {
            bool isPercentage = stat == RuneStat.AttackPercent || stat == RuneStat.DefensePercent || 
                                stat == RuneStat.HealthPointsPercent;
            bool isCritRate = stat == RuneStat.CriticalRate;
            bool isCritDmg = stat == RuneStat.CriticalDamage;
            bool isAccRes = stat == RuneStat.Accuracy || stat == RuneStat.Resistance;
            bool isSpeed = stat == RuneStat.SpeedFlat;
            bool isHPFlat = stat == RuneStat.HealthPointsFlat;
            bool isATKFlat = stat == RuneStat.AttackFlat;
            bool isDEFFlat = stat == RuneStat.DefenseFlat;

            int baseValue = 0;
            int rarityBonus = (int)rarity;

            if (isPercentage)
            {
                baseValue = Random.Range(4, 9);
                return baseValue + (rarityBonus * 1);
            }
            else if (isCritRate)
            {
                baseValue = Random.Range(3, 7);
                return baseValue + (rarityBonus * 1);
            }
            else if (isCritDmg)
            {
                baseValue = Random.Range(4, 8);
                return baseValue + (rarityBonus * 1);
            }
            else if (isAccRes)
            {
                baseValue = Random.Range(4, 8);
                return baseValue + (rarityBonus * 1);
            }
            else if (isSpeed)
            {
                baseValue = Random.Range(3, 7);
                return baseValue + rarityBonus;
            }
            else if (isHPFlat)
            {
                baseValue = Random.Range(135, 376);
                return baseValue + (rarityBonus * 50);
            }
            else if (isATKFlat || isDEFFlat)
            {
                baseValue = Random.Range(14, 38);
                return baseValue + (rarityBonus * 5);
            }

            return baseValue;
        }
    }
}

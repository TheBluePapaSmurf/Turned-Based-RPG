using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;
using Soulcast.Audio;

namespace Soulcast.Editor
{
    public class FootstepSetupUtility : EditorWindow
    {
        private const string FOOTSTEPS_PATH = "Assets/00 Soulcast/SFX/Footsteps";
        private const string SURFACE_DATA_PATH = "Assets/00 Soulcast/Data/Audio/SurfaceTypes";

        [MenuItem("Soulcast/Audio/Setup Footstep Surface Data")]
        public static void SetupFootstepSurfaceData()
        {
            if (!Directory.Exists(SURFACE_DATA_PATH))
            {
                Directory.CreateDirectory(SURFACE_DATA_PATH);
            }

            string[] surfaceFolders = new string[]
            {
                "Stone", "Grass", "Gravel", "Metal", "Rug", 
                "Sand", "Snow", "Water or Mud", "Wood"
            };

            foreach (string surfaceFolder in surfaceFolders)
            {
                CreateSurfaceTypeData(surfaceFolder);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[FootstepSetupUtility] Footstep Surface Data setup complete!");
        }

        private static void CreateSurfaceTypeData(string surfaceName)
        {
            string folderPath = Path.Combine(FOOTSTEPS_PATH, surfaceName);
            if (!Directory.Exists(folderPath))
            {
                Debug.LogWarning($"[FootstepSetupUtility] Folder not found: {folderPath}");
                return;
            }

            string assetPath = Path.Combine(SURFACE_DATA_PATH, $"{surfaceName}SurfaceData.asset");
            
            SurfaceTypeData existingData = AssetDatabase.LoadAssetAtPath<SurfaceTypeData>(assetPath);
            SurfaceTypeData surfaceData = existingData != null ? existingData : ScriptableObject.CreateInstance<SurfaceTypeData>();

            surfaceData.surfaceType = ParseSurfaceType(surfaceName);

            LoadFootstepClips(surfaceData, folderPath, FootstepStyle.Bare, "Bare");
            LoadFootstepClips(surfaceData, folderPath, FootstepStyle.Shoe, "Shoe");

            if (existingData == null)
            {
                AssetDatabase.CreateAsset(surfaceData, assetPath);
            }
            else
            {
                EditorUtility.SetDirty(surfaceData);
            }

            Debug.Log($"[FootstepSetupUtility] Created/Updated: {surfaceName}SurfaceData");
        }

        private static void LoadFootstepClips(SurfaceTypeData surfaceData, string folderPath, FootstepStyle style, string stylePrefix)
        {
            SurfaceTypeData.FootstepClipSet clipSet = style == FootstepStyle.Bare 
                ? surfaceData.bareFootClips 
                : surfaceData.shoeClips;

            if (clipSet == null)
            {
                clipSet = new SurfaceTypeData.FootstepClipSet();
                if (style == FootstepStyle.Bare)
                    surfaceData.bareFootClips = clipSet;
                else
                    surfaceData.shoeClips = clipSet;
            }

            string[] intensities = new string[] { "Soft", "Medium", "Hard" };
            string[] variants = new string[] { "A", "B", "C", "D", "E" };

            for (int i = 0; i < intensities.Length; i++)
            {
                AudioClip[] targetArray = i switch
                {
                    0 => clipSet.softClips,
                    1 => clipSet.mediumClips,
                    2 => clipSet.hardClips,
                    _ => clipSet.mediumClips
                };

                for (int v = 0; v < variants.Length; v++)
                {
                    string clipName = $"{stylePrefix} Step {GetSurfaceName(surfaceData.surfaceType)} {intensities[i]} {variants[v]}";
                    AudioClip clip = LoadAudioClip(folderPath, clipName);
                    if (clip != null)
                    {
                        targetArray[v] = clip;
                    }
                }
            }

            clipSet.jumpClips = new AudioClip[2];
            clipSet.jumpClips[0] = LoadAudioClip(folderPath, $"Jump Step {GetSurfaceName(surfaceData.surfaceType)} A");
            clipSet.jumpClips[1] = LoadAudioClip(folderPath, $"Jump Step {GetSurfaceName(surfaceData.surfaceType)} B");

            clipSet.landClips = new AudioClip[2];
            clipSet.landClips[0] = LoadAudioClip(folderPath, $"Land Step {GetSurfaceName(surfaceData.surfaceType)} A");
            clipSet.landClips[1] = LoadAudioClip(folderPath, $"Land Step {GetSurfaceName(surfaceData.surfaceType)} B");

            clipSet.scuffClips = new AudioClip[2];
            clipSet.scuffClips[0] = LoadAudioClip(folderPath, $"Scuff Step {GetSurfaceName(surfaceData.surfaceType)} A");
            clipSet.scuffClips[1] = LoadAudioClip(folderPath, $"Scuff Step {GetSurfaceName(surfaceData.surfaceType)} B");
        }

        private static AudioClip LoadAudioClip(string folderPath, string clipName)
        {
            string[] extensions = new string[] { ".wav", ".mp3", ".ogg" };
            
            foreach (string ext in extensions)
            {
                string fullPath = Path.Combine(folderPath, clipName + ext);
                AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(fullPath);
                if (clip != null)
                {
                    return clip;
                }
            }

            return null;
        }

        private static SurfaceType ParseSurfaceType(string surfaceName)
        {
            return surfaceName switch
            {
                "Stone" => SurfaceType.Stone,
                "Grass" => SurfaceType.Grass,
                "Gravel" => SurfaceType.Gravel,
                "Metal" => SurfaceType.Metal,
                "Rug" => SurfaceType.Rug,
                "Sand" => SurfaceType.Sand,
                "Snow" => SurfaceType.Snow,
                "Water or Mud" => SurfaceType.WaterOrMud,
                "Wood" => SurfaceType.Wood,
                _ => SurfaceType.Stone
            };
        }

        private static string GetSurfaceName(SurfaceType surfaceType)
        {
            return surfaceType switch
            {
                SurfaceType.Stone => "Stone",
                SurfaceType.Grass => "Grass",
                SurfaceType.Gravel => "Gravel",
                SurfaceType.Metal => "Metal",
                SurfaceType.Rug => "Rug",
                SurfaceType.Sand => "Sand",
                SurfaceType.Snow => "Snow",
                SurfaceType.WaterOrMud => "Water or Mud",
                SurfaceType.Wood => "Wood",
                _ => "Stone"
            };
        }
    }
}

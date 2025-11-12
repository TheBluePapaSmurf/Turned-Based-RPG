using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Soulcast.CharacterCustomization.Editor
{
    [CustomEditor(typeof(CharacterCustomizer))]
    public class CharacterCustomizerEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            EditorGUILayout.Space();
            EditorGUILayout.HelpBox("Setup Helper", MessageType.Info);

            CharacterCustomizer customizer = (CharacterCustomizer)target;

            if (GUILayout.Button("Clean Up Existing Head Parts"))
            {
                CleanUpHeadParts(customizer);
            }

            if (GUILayout.Button("Test Randomize Appearance"))
            {
                if (Application.isPlaying)
                {
                    customizer.RandomizeAppearance();
                }
                else
                {
                    Debug.LogWarning("Enter Play Mode to test randomization.");
                }
            }
        }

        private void CleanUpHeadParts(CharacterCustomizer customizer)
        {
            Transform headBone = FindHeadBone(customizer.transform);
            if (headBone == null)
            {
                Debug.LogError("Could not find head bone!");
                return;
            }

            string[] headPartsToRemove = new string[]
            {
                "AC01_Heart", "AC02_Leaf", "AC03_BlackGlass", "AC03_NerdGlass", "AC03_HeavyMetalGlass", "AC03_NightVision",
                "AC04_BunnyEars", "AC04_ShortEars", "AC04_AnthenaEars", "AC04_AngelEars",
                "AC05_Horn01", "AC05_Horn02", "AC05_Horn03", "AC05_Horn04",
                "AC06_Crown01", "AC06_Crown02", "AC06_Crown03", "AC07_PiratePatch",
                "AC08_NinjaMask01", "AC08_NinjaMask02", "AC08_NinjaMask03", "AC08_NinjaMask04",
                "AC08_NinjaMask05", "AC08_NinjaMask06", "AC08_NinjaMask07", "AC08_NinjaMask08",
                "AC09_Ribbon", "AC10_Mustache01", "AC10_Mustache02", "AC10_Mustache03",
                "AC10_Mustache04", "AC10_Mustache05", "AC10_Mustache06",
                "AC11_Mustache01", "AC11_Mustache02", "AC11_Mustache03", "AC11_Mustache04",
                "AC11_Mustache05", "AC11_Mustache06"
            };

            List<string> headMeshesToRemove = new List<string>();
            for (int i = 1; i <= 5; i++)
            {
                headMeshesToRemove.Add($"Head0{i}_Santa");
            }

            for (int colorVariant = 3; colorVariant <= 4; colorVariant++)
            {
                string[] colors = { "Blue", "Brown", "Grey", "Purple", "Red", "Yellow" };
                foreach (string color in colors)
                {
                    headMeshesToRemove.Add($"Head0{colorVariant}_{color}");
                }
            }

            for (int i = 1; i <= 13; i++)
            {
                headMeshesToRemove.Add($"Hair{i:D2}");
                headMeshesToRemove.Add($"Hat{i:D2}");
            }
            headMeshesToRemove.Add("Hat14");

            for (int i = 1; i <= 12; i++)
            {
                headMeshesToRemove.Add($"Eye{i:D2}");
                headMeshesToRemove.Add($"Mouth{i:D2}");
            }

            for (int i = 1; i <= 2; i++)
            {
                headMeshesToRemove.Add($"Eyebrow{i:D2}");
            }

            for (int i = 1; i <= 5; i++)
            {
                headMeshesToRemove.Add($"HeadArmor{i:D2}");
            }

            int removedCount = 0;
            foreach (string partName in headPartsToRemove.Concat(headMeshesToRemove))
            {
                Transform part = headBone.Find(partName);
                if (part != null)
                {
                    DestroyImmediate(part.gameObject);
                    removedCount++;
                }
            }

            Debug.Log($"Removed {removedCount} existing head parts from {headBone.name}");
            EditorUtility.SetDirty(customizer.gameObject);
        }

        private Transform FindHeadBone(Transform root)
        {
            if (root.name == "head") return root;

            foreach (Transform child in root)
            {
                Transform result = FindHeadBone(child);
                if (result != null) return result;
            }
            return null;
        }
    }
}

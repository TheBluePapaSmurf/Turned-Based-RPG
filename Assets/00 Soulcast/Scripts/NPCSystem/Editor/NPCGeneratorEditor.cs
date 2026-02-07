using UnityEngine;
using UnityEditor;
using Soulcast.CharacterCustomization;
using Soulcast.DialogueSystem;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Linq;

namespace Soulcast.NPCSystem
{
    [CustomEditor(typeof(NPCGenerator))]
    public class NPCGeneratorEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            NPCGenerator generator = (NPCGenerator)target;

            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("NPC Generation", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Generate NPCs with randomized appearance following gender-specific rules. Each NPC will have 1 Body, 1 Head, 1 Eye, 1 Mouth, 1 Hair, and optional accessories, cloaks, and weapons.", MessageType.Info);

            if (GUILayout.Button("Generate Random NPC", GUILayout.Height(40)))
            {
                GenerateNPC(generator);
            }

            EditorGUILayout.Space(5);

            if (GUILayout.Button("Clear All Generated NPCs", GUILayout.Height(30)))
            {
                ClearGeneratedNPCs(generator);
            }
        }

        private void GenerateNPC(NPCGenerator generator)
        {
            if (generator.CharacterModelPrefab == null)
            {
                EditorUtility.DisplayDialog("Error", "Character Model Prefab is not assigned!", "OK");
                return;
            }

            if (generator.CustomizationData == null && !generator.UseSpecificAppearance)
            {
                EditorUtility.DisplayDialog("Error", "Customization Data is not assigned!", "OK");
                return;
            }

            GameObject npcInstance = (GameObject)PrefabUtility.InstantiatePrefab(generator.CharacterModelPrefab);

            npcInstance.transform.position = generator.transform.position;
            npcInstance.transform.rotation = generator.transform.rotation;
            npcInstance.transform.SetParent(generator.transform);
            npcInstance.name = string.IsNullOrEmpty(generator.NPCName) ? "NPC" : generator.NPCName;

            RemoveCharacterCustomizer(npcInstance);

            if (!generator.UseSpecificAppearance)
            {
                RandomizeAppearanceWithRules(npcInstance, generator);
                Debug.Log($"[NPCGenerator] Generated NPC '{npcInstance.name}' with randomized appearance");
            }
            else
            {
                ApplyAppearanceWithRules(npcInstance, generator.SpecificAppearance, generator);
                Debug.Log($"[NPCGenerator] Generated NPC '{npcInstance.name}' with specific appearance");
            }

            AddCollider(npcInstance, generator);
            AddDialogueTrigger(npcInstance, generator);

            Undo.RegisterCreatedObjectUndo(npcInstance, "Generate NPC");

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());

            Selection.activeGameObject = npcInstance;

            EditorUtility.DisplayDialog("Success", $"NPC '{npcInstance.name}' generated successfully!", "OK");
        }

        private void RemoveCharacterCustomizer(GameObject npc)
        {
            CharacterCustomizer customizer = npc.GetComponent<CharacterCustomizer>();
            if (customizer != null)
            {
                DestroyImmediate(customizer);
                Debug.Log($"[NPCGenerator] Removed CharacterCustomizer component");
            }
        }

        private void RandomizeAppearanceWithRules(GameObject npc, NPCGenerator generator)
        {
            GenderType randomGender = (GenderType)Random.Range(0, 2);

            int bodyIndex = GetRandomBodyForGender(randomGender, generator.CustomizationData);
            int headIndex = GetRandomHeadForGender(randomGender, generator.EnableFacialHair);
            int hairIndex = Random.Range(0, generator.CustomizationData.GetHairCount());
            int eyeIndex = Random.Range(0, generator.CustomizationData.GetEyeCount());
            int mouthIndex = Random.Range(0, generator.CustomizationData.GetMouthCount());

            CharacterAppearanceData randomAppearance = new CharacterAppearanceData
            {
                gender = randomGender,
                bodyIndex = bodyIndex,
                headIndex = headIndex,
                hairIndex = hairIndex,
                eyeIndex = eyeIndex,
                mouthIndex = mouthIndex,
                eyebrowIndex = -1
            };

            ApplyAppearanceWithRules(npc, randomAppearance, generator);
        }

        private int GetRandomBodyForGender(GenderType gender, CharacterCustomizationData customizationData)
        {
            int bodyCount = customizationData.GetBodyCount();

            if (gender == GenderType.Male)
            {
                List<int> validBodies = new List<int>();
                for (int i = 0; i < bodyCount; i++)
                {
                    if (i != 1)
                    {
                        validBodies.Add(i);
                    }
                }
                return validBodies[Random.Range(0, validBodies.Count)];
            }
            else
            {
                List<int> validBodies = new List<int>();
                for (int i = 0; i < bodyCount; i++)
                {
                    if (i != 0)
                    {
                        validBodies.Add(i);
                    }
                }
                return validBodies[Random.Range(0, validBodies.Count)];
            }
        }

        private int GetRandomHeadForGender(GenderType gender, bool enableFacialHair)
        {
            if (gender == GenderType.Male)
            {
                return 0;
            }
            else
            {
                return 0;
            }
        }

        private void ApplyAppearanceWithRules(GameObject npc, CharacterAppearanceData appearance, NPCGenerator generator)
        {
            DisableAllBodyParts(npc);

            EnableOneBody(npc, appearance.bodyIndex, generator.CustomizationData);

            Transform headBone = FindHeadBone(npc.transform);
            if (headBone != null)
            {
                EnableOneHead(headBone, appearance.gender);
                EnableOneHair(headBone, appearance.hairIndex);
                EnableOneEye(headBone, appearance.eyeIndex);
                EnableOneMouth(headBone, appearance.mouthIndex);

                DisableAllEyebrows(headBone);

                ApplyOptionalAccessories(headBone, generator.AccessoryChance);
                ApplyOptionalCloaks(npc.transform, generator.CloakChance);
                ApplyOptionalWeapons(npc.transform, generator.WeaponChance);
            }
            else
            {
                Debug.LogError($"[NPCGenerator] Could not find head bone in NPC '{npc.name}'");
            }
        }

        private void DisableAllBodyParts(GameObject npc)
        {
            foreach (Transform child in npc.transform)
            {
                if (child.name.StartsWith("Body") ||
                    child.name.StartsWith("Cloak"))
                {
                    child.gameObject.SetActive(false);
                }
            }
        }

        private void EnableOneBody(GameObject npc, int bodyIndex, CharacterCustomizationData customizationData)
        {
            string[] bodyNames = customizationData.bodyMeshNames;

            if (bodyIndex >= 0 && bodyIndex < bodyNames.Length)
            {
                Transform bodyTransform = npc.transform.Find(bodyNames[bodyIndex]);
                if (bodyTransform != null)
                {
                    bodyTransform.gameObject.SetActive(true);
                    Debug.Log($"[NPCGenerator] Enabled {bodyNames[bodyIndex]}");
                }
                else
                {
                    Debug.LogWarning($"[NPCGenerator] Could not find body: {bodyNames[bodyIndex]}");
                }
            }
        }

        private void EnableOneHead(Transform headBone, GenderType gender)
        {
            foreach (Transform child in headBone)
            {
                if (child.name.StartsWith("Head"))
                {
                    child.gameObject.SetActive(false);
                }
            }

            string targetHead = gender == GenderType.Male ? "Head01_Male" : "Head02_Female";
            Transform headTransform = headBone.Find(targetHead);

            if (headTransform != null)
            {
                headTransform.gameObject.SetActive(true);
                Debug.Log($"[NPCGenerator] Enabled {targetHead}");
            }
            else
            {
                Debug.LogWarning($"[NPCGenerator] Could not find {targetHead}");
            }
        }

        private void EnableOneHair(Transform headBone, int hairIndex)
        {
            List<Transform> hairParts = new List<Transform>();

            foreach (Transform child in headBone)
            {
                if (child.name.StartsWith("Hair"))
                {
                    child.gameObject.SetActive(false);
                    hairParts.Add(child);
                }
            }

            if (hairParts.Count > 0 && hairIndex >= 0 && hairIndex < hairParts.Count)
            {
                hairParts[hairIndex].gameObject.SetActive(true);
                Debug.Log($"[NPCGenerator] Enabled {hairParts[hairIndex].name}");
            }
        }

        private void EnableOneEye(Transform headBone, int eyeIndex)
        {
            List<Transform> eyeParts = new List<Transform>();

            foreach (Transform child in headBone)
            {
                if (child.name.StartsWith("Eye"))
                {
                    child.gameObject.SetActive(false);
                    eyeParts.Add(child);
                }
            }

            if (eyeParts.Count > 0 && eyeIndex >= 0 && eyeIndex < eyeParts.Count)
            {
                eyeParts[eyeIndex].gameObject.SetActive(true);
                Debug.Log($"[NPCGenerator] Enabled {eyeParts[eyeIndex].name}");
            }
        }

        private void EnableOneMouth(Transform headBone, int mouthIndex)
        {
            List<Transform> mouthParts = new List<Transform>();

            foreach (Transform child in headBone)
            {
                if (child.name.StartsWith("Mouth"))
                {
                    child.gameObject.SetActive(false);
                    mouthParts.Add(child);
                }
            }

            if (mouthParts.Count > 0 && mouthIndex >= 0 && mouthIndex < mouthParts.Count)
            {
                mouthParts[mouthIndex].gameObject.SetActive(true);
                Debug.Log($"[NPCGenerator] Enabled {mouthParts[mouthIndex].name}");
            }
        }

        private void DisableAllEyebrows(Transform headBone)
        {
            foreach (Transform child in headBone)
            {
                if (child.name.StartsWith("Eyebrow"))
                {
                    child.gameObject.SetActive(false);
                }
            }
        }

        private void ApplyOptionalAccessories(Transform headBone, float chancePercent)
        {
            List<Transform> accessories = new List<Transform>();

            foreach (Transform child in headBone)
            {
                if (child.name.StartsWith("AC"))
                {
                    child.gameObject.SetActive(false);
                    accessories.Add(child);
                }
            }

            if (accessories.Count > 0 && Random.Range(0f, 100f) < chancePercent)
            {
                Transform randomAccessory = accessories[Random.Range(0, accessories.Count)];
                randomAccessory.gameObject.SetActive(true);
                Debug.Log($"[NPCGenerator] Enabled accessory: {randomAccessory.name}");
            }
        }

        private void ApplyOptionalCloaks(Transform npcRoot, float chancePercent)
        {
            List<Transform> cloaks = new List<Transform>();

            foreach (Transform child in npcRoot)
            {
                if (child.name.StartsWith("Cloak"))
                {
                    child.gameObject.SetActive(false);
                    cloaks.Add(child);
                }
            }

            if (cloaks.Count > 0 && Random.Range(0f, 100f) < chancePercent)
            {
                Transform randomCloak = cloaks[Random.Range(0, cloaks.Count)];
                randomCloak.gameObject.SetActive(true);
                Debug.Log($"[NPCGenerator] Enabled cloak: {randomCloak.name}");
            }
        }

        private void ApplyOptionalWeapons(Transform npcRoot, float chancePercent)
        {
            Transform weaponR = FindWeaponBone(npcRoot, "weapon_r");
            Transform weaponL = FindWeaponBone(npcRoot, "weapon_l");

            if (weaponR != null)
            {
                DisableAllWeapons(weaponR);
                if (Random.Range(0f, 100f) < chancePercent)
                {
                    EnableRandomWeapon(weaponR, "weapon_r");
                }
            }

            if (weaponL != null)
            {
                DisableAllWeapons(weaponL);
                if (Random.Range(0f, 100f) < chancePercent)
                {
                    EnableRandomWeapon(weaponL, "weapon_l");
                }
            }
        }

        private void DisableAllWeapons(Transform weaponBone)
        {
            foreach (Transform child in weaponBone)
            {
                child.gameObject.SetActive(false);
            }
        }

        private void EnableRandomWeapon(Transform weaponBone, string boneName)
        {
            List<Transform> weapons = new List<Transform>();

            foreach (Transform child in weaponBone)
            {
                weapons.Add(child);
            }

            if (weapons.Count > 0)
            {
                Transform randomWeapon = weapons[Random.Range(0, weapons.Count)];
                randomWeapon.gameObject.SetActive(true);
                Debug.Log($"[NPCGenerator] Enabled weapon in {boneName}: {randomWeapon.name}");
            }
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

        private Transform FindWeaponBone(Transform root, string boneName)
        {
            if (root.name == boneName) return root;

            foreach (Transform child in root)
            {
                Transform result = FindWeaponBone(child, boneName);
                if (result != null) return result;
            }

            return null;
        }

        private void AddCollider(GameObject npc, NPCGenerator generator)
        {
            switch (generator.ColliderTypeValue)
            {
                case NPCGenerator.ColliderType.Capsule:
                    AddCapsuleCollider(npc, generator);
                    break;
                case NPCGenerator.ColliderType.Box:
                    AddBoxCollider(npc, generator);
                    break;
                case NPCGenerator.ColliderType.Sphere:
                    AddSphereCollider(npc, generator);
                    break;
            }
        }

        private void AddCapsuleCollider(GameObject npc, NPCGenerator generator)
        {
            CapsuleCollider capsule = npc.GetComponent<CapsuleCollider>();

            if (capsule == null)
            {
                capsule = npc.AddComponent<CapsuleCollider>();
            }

            capsule.center = generator.CapsuleCenter;
            capsule.radius = generator.CapsuleRadius;
            capsule.height = generator.CapsuleHeight;
        }

        private void AddBoxCollider(GameObject npc, NPCGenerator generator)
        {
            BoxCollider box = npc.GetComponent<BoxCollider>();

            if (box == null)
            {
                box = npc.AddComponent<BoxCollider>();
            }

            box.center = generator.BoxCenter;
            box.size = generator.BoxSize;
        }

        private void AddSphereCollider(GameObject npc, NPCGenerator generator)
        {
            SphereCollider sphere = npc.GetComponent<SphereCollider>();

            if (sphere == null)
            {
                sphere = npc.AddComponent<SphereCollider>();
            }

            sphere.center = new Vector3(0f, 1f, 0f);
            sphere.radius = 0.5f;
        }

        private void AddDialogueTrigger(GameObject npc, NPCGenerator generator)
        {
            DialogueTrigger trigger = npc.GetComponent<DialogueTrigger>();

            if (trigger == null)
            {
                trigger = npc.AddComponent<DialogueTrigger>();
            }

            SerializedObject serializedTrigger = new SerializedObject(trigger);

            SerializedProperty dialogueProp = serializedTrigger.FindProperty("dialogue");
            if (dialogueProp != null && generator.NPCDialogue != null)
            {
                dialogueProp.objectReferenceValue = generator.NPCDialogue;
            }

            SerializedProperty interactionDistanceProp = serializedTrigger.FindProperty("interactionDistance");
            if (interactionDistanceProp != null)
            {
                interactionDistanceProp.floatValue = generator.InteractionDistance;
            }

            SerializedProperty speakerOverrideProp = serializedTrigger.FindProperty("speakerNameOverride");
            if (speakerOverrideProp != null && !string.IsNullOrEmpty(generator.NPCName))
            {
                speakerOverrideProp.stringValue = generator.NPCName;
            }

            SerializedProperty autoUseSelfNameProp = serializedTrigger.FindProperty("autoUseSelfName");
            if (autoUseSelfNameProp != null && string.IsNullOrEmpty(generator.NPCName))
            {
                autoUseSelfNameProp.boolValue = true;
            }

            serializedTrigger.ApplyModifiedProperties();

            Debug.Log($"[NPCGenerator] Added DialogueTrigger with speaker name: '{generator.NPCName}'");
        }

        private void ClearGeneratedNPCs(NPCGenerator generator)
        {
            int childCount = generator.transform.childCount;

            if (childCount == 0)
            {
                EditorUtility.DisplayDialog("Info", "No NPCs to clear.", "OK");
                return;
            }

            bool confirm = EditorUtility.DisplayDialog(
                "Confirm Delete",
                $"Are you sure you want to delete all {childCount} generated NPC(s)?",
                "Yes",
                "Cancel"
            );

            if (!confirm) return;

            for (int i = childCount - 1; i >= 0; i--)
            {
                GameObject child = generator.transform.GetChild(i).gameObject;
                Undo.DestroyObjectImmediate(child);
            }

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());

            Debug.Log($"[NPCGenerator] Cleared {childCount} generated NPC(s)");
            EditorUtility.DisplayDialog("Success", $"Cleared {childCount} NPC(s).", "OK");
        }
    }
}

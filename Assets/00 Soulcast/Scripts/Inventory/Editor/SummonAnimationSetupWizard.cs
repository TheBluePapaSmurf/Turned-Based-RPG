using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;
using Soulcast.Inventory.UI;

namespace Soulcast.Inventory.Editor
{
    public class SummonAnimationSetupWizard : EditorWindow
    {
        [MenuItem("Soulcast/Setup/Summon Animation Canvas")]
        public static void ShowWindow()
        {
            GetWindow<SummonAnimationSetupWizard>("Summon Animation Setup");
        }

        private void OnGUI()
        {
            GUILayout.Label("Summon Animation Canvas Setup", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            EditorGUILayout.HelpBox(
                "This wizard creates a complete SummonAnimationCanvas prefab with all required components:\n\n" +
                "• BlackBackground with CanvasGroup\n" +
                "• SummonCamera with spawn points\n" +
                "• SummonUI elements\n" +
                "• SummonAnimationController\n\n" +
                "The prefab will be saved to: Assets/00 Soulcast/Prefabs/UI/",
                MessageType.Info
            );

            EditorGUILayout.Space();

            if (GUILayout.Button("Create Summon Animation Canvas", GUILayout.Height(40)))
            {
                CreateSummonAnimationCanvas();
            }

            EditorGUILayout.Space();

            if (GUILayout.Button("Create Sequence Data Assets", GUILayout.Height(40)))
            {
                CreateSequenceDataAssets();
            }
        }

        private void CreateSummonAnimationCanvas()
        {
            // Create root Canvas
            GameObject canvasObj = new GameObject("SummonAnimationCanvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            canvasObj.AddComponent<GraphicRaycaster>();

            // Add SummonAnimationController
            SummonAnimationController controller = canvasObj.AddComponent<SummonAnimationController>();

            // Create BlackBackground
            GameObject bgObj = new GameObject("BlackBackground");
            bgObj.transform.SetParent(canvasObj.transform, false);
            
            RectTransform bgRect = bgObj.AddComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.sizeDelta = Vector2.zero;

            CanvasGroup bgGroup = bgObj.AddComponent<CanvasGroup>();
            bgGroup.alpha = 0f;
            bgGroup.interactable = false;
            bgGroup.blocksRaycasts = false;

            Image bgImage = bgObj.AddComponent<Image>();
            bgImage.color = Color.black;
            bgImage.raycastTarget = true;

            // Create BackgroundTexture (RawImage)
            GameObject texObj = new GameObject("BackgroundTexture");
            texObj.transform.SetParent(bgObj.transform, false);
            
            RectTransform texRect = texObj.AddComponent<RectTransform>();
            texRect.anchorMin = Vector2.zero;
            texRect.anchorMax = Vector2.one;
            texRect.sizeDelta = Vector2.zero;

            RawImage texImage = texObj.AddComponent<RawImage>();
            texImage.color = new Color(0, 0, 0, 0.5f);

            // Create 3D Render Display (shows camera output)
            GameObject renderDisplayObj = new GameObject("RenderDisplay");
            renderDisplayObj.transform.SetParent(bgObj.transform, false);

            RectTransform renderRect = renderDisplayObj.AddComponent<RectTransform>();
            renderRect.anchorMin = Vector2.zero;
            renderRect.anchorMax = Vector2.one;
            renderRect.sizeDelta = Vector2.zero;

            RawImage renderImage = renderDisplayObj.AddComponent<RawImage>();
            renderImage.color = Color.white;
            renderDisplayObj.SetActive(false); // Hidden by default

            // Create SummonCamera as SIBLING (not child!) of Canvas for proper world space positioning
            GameObject cameraObj = new GameObject("SummonCamera");
            cameraObj.transform.SetParent(canvasObj.transform.parent, true); // Set to canvas parent (null or scene root)
            cameraObj.transform.position = new Vector3(0, 1.5f, -3f); // Default camera position

            UnityEngine.Camera summonCam = cameraObj.AddComponent<UnityEngine.Camera>();
            summonCam.clearFlags = CameraClearFlags.SolidColor;
            summonCam.backgroundColor = Color.black;
            summonCam.cullingMask = LayerMask.GetMask("Default");
            summonCam.depth = 10;
            summonCam.fieldOfView = 40f;
            summonCam.gameObject.SetActive(false);

            // Add AudioListener to prevent warning
            cameraObj.AddComponent<AudioListener>();

            // Create ModelSpawnPoint in front of camera
            GameObject spawnPointObj = new GameObject("ModelSpawnPoint");
            spawnPointObj.transform.SetParent(cameraObj.transform, false);
            spawnPointObj.transform.localPosition = new Vector3(0, 0, 5); // 5 units in front of camera

            // Create VFXSpawnPoint at same location
            GameObject vfxPointObj = new GameObject("VFXSpawnPoint");
            vfxPointObj.transform.SetParent(spawnPointObj.transform, false);
            vfxPointObj.transform.localPosition = Vector3.zero;

            // Create SummonUI group
            GameObject uiGroupObj = new GameObject("SummonUI");
            uiGroupObj.transform.SetParent(canvasObj.transform, false);

            RectTransform uiRect = uiGroupObj.AddComponent<RectTransform>();
            uiRect.anchorMin = Vector2.zero;
            uiRect.anchorMax = Vector2.one;
            uiRect.sizeDelta = Vector2.zero;

            CanvasGroup uiGroup = uiGroupObj.AddComponent<CanvasGroup>();
            uiGroup.alpha = 0f;

            // Create RarityGlow
            GameObject glowObj = new GameObject("RarityGlow");
            glowObj.transform.SetParent(uiGroupObj.transform, false);

            RectTransform glowRect = glowObj.AddComponent<RectTransform>();
            glowRect.anchorMin = new Vector2(0.5f, 0.5f);
            glowRect.anchorMax = new Vector2(0.5f, 0.5f);
            glowRect.sizeDelta = new Vector2(800, 800);

            Image glowImage = glowObj.AddComponent<Image>();
            glowImage.color = new Color(1, 1, 1, 0);

            // Create TapToContinue
            GameObject tapObj = new GameObject("TapToContinue");
            tapObj.transform.SetParent(uiGroupObj.transform, false);

            RectTransform tapRect = tapObj.AddComponent<RectTransform>();
            tapRect.anchorMin = new Vector2(0.5f, 0.2f);
            tapRect.anchorMax = new Vector2(0.5f, 0.2f);
            tapRect.sizeDelta = new Vector2(400, 60);

            TextMeshProUGUI tapText = tapObj.AddComponent<TextMeshProUGUI>();
            tapText.text = "TAP TO CONTINUE";
            tapText.fontSize = 36;
            tapText.alignment = TextAlignmentOptions.Center;
            tapText.color = Color.white;

            // Assign references to controller via SerializedObject
            SerializedObject serializedController = new SerializedObject(controller);
            
            serializedController.FindProperty("summonCamera").objectReferenceValue = summonCam;
            serializedController.FindProperty("modelSpawnPoint").objectReferenceValue = spawnPointObj.transform;
            serializedController.FindProperty("renderDisplay").objectReferenceValue = renderImage;
            serializedController.FindProperty("blackBackgroundGroup").objectReferenceValue = bgGroup;
            serializedController.FindProperty("backgroundTexture").objectReferenceValue = texImage;
            serializedController.FindProperty("vfxSpawnPoint").objectReferenceValue = vfxPointObj.transform;
            serializedController.FindProperty("summonUIGroup").objectReferenceValue = uiGroup;
            serializedController.FindProperty("rarityGlowImage").objectReferenceValue = glowImage;
            serializedController.FindProperty("tapToContinueText").objectReferenceValue = tapText;
            
            serializedController.ApplyModifiedProperties();

            // Save as prefab
            string prefabPath = "Assets/00 Soulcast/Prefabs/UI/SummonAnimationCanvas.prefab";
            System.IO.Directory.CreateDirectory("Assets/00 Soulcast/Prefabs/UI");
            
            // Create a container for both canvas and camera
            GameObject containerObj = new GameObject("SummonAnimationSystem");
            canvasObj.transform.SetParent(containerObj.transform, true);
            cameraObj.transform.SetParent(containerObj.transform, true);
            
            PrefabUtility.SaveAsPrefabAsset(containerObj, prefabPath);

            Debug.Log($"[SummonAnimationSetup] Created prefab: {prefabPath}");

            // Select the prefab
            Selection.activeObject = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);

            // Cleanup scene object
            DestroyImmediate(containerObj);

            EditorUtility.DisplayDialog(
                "Success!",
                "SummonAnimationSystem prefab created successfully!\n\n" +
                "Structure:\n" +
                "• SummonAnimationSystem (root)\n" +
                "  ├─ SummonAnimationCanvas (UI)\n" +
                "  └─ SummonCamera (World Space 3D)\n\n" +
                "Location: Assets/00 Soulcast/Prefabs/UI/\n\n" +
                "Next steps:\n" +
                "1. Drag prefab into your scenes\n" +
                "2. Create Sequence Data assets\n" +
                "3. Assign VFX prefabs\n" +
                "4. Link sequences in SummonUI",
                "OK"
            );
        }

        private void CreateSequenceDataAssets()
        {
            string dataPath = "Assets/00 Soulcast/Data/UI/SummonSequences";
            System.IO.Directory.CreateDirectory(dataPath);

            // Create Normal Sequence
            SummonSequenceData normalSeq = CreateSequenceAsset(
                "NormalSummonSequence",
                "Normal",
                3f, 1.5f, 40f,
                2f, 1.5f,
                dataPath
            );

            // Create Mythical Sequence
            SummonSequenceData mythicalSeq = CreateSequenceAsset(
                "MythicalSummonSequence",
                "Mythical",
                3.5f, 1.8f, 35f,
                2.5f, 1.8f,
                dataPath
            );

            // Create Legendary Sequence
            SummonSequenceData legendarySeq = CreateSequenceAsset(
                "LegendarySummonSequence",
                "Legendary",
                4f, 2f, 30f,
                3f, 2f,
                dataPath
            );

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"[SummonAnimationSetup] Created 3 sequence data assets in: {dataPath}");

            EditorUtility.DisplayDialog(
                "Success!",
                "Created 3 Summon Sequence Data assets:\n\n" +
                "• NormalSummonSequence\n" +
                "• MythicalSummonSequence\n" +
                "• LegendarySummonSequence\n\n" +
                $"Location: {dataPath}\n\n" +
                "Next: Assign VFX prefabs and link to SummonUI!",
                "OK"
            );

            // Select first asset
            Selection.activeObject = normalSeq;
        }

        private SummonSequenceData CreateSequenceAsset(
            string fileName,
            string sequenceName,
            float cameraDistance,
            float cameraHeight,
            float cameraFOV,
            float summonVFXDuration,
            float modelSpawnDuration,
            string path
        )
        {
            SummonSequenceData sequence = ScriptableObject.CreateInstance<SummonSequenceData>();
            
            sequence.sequenceName = sequenceName;
            sequence.cameraDistance = cameraDistance;
            sequence.cameraHeight = cameraHeight;
            sequence.cameraFOV = cameraFOV;
            sequence.summonVFXDuration = summonVFXDuration;
            sequence.modelSpawnDuration = modelSpawnDuration;
            sequence.celebrateAnimationTrigger = "Idle";
            sequence.backgroundColor = Color.black;

            string assetPath = $"{path}/{fileName}.asset";
            AssetDatabase.CreateAsset(sequence, assetPath);

            return sequence;
        }
    }
}

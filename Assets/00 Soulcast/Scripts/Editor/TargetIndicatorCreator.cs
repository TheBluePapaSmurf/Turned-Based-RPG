using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using Soulcast.Combat.UI;

namespace Soulcast.Editor
{
    public class TargetIndicatorCreator : EditorWindow
    {
        private Canvas targetCanvas;
        private Sprite indicatorSprite;
        private Color indicatorColor = Color.yellow;
        private Vector2 size = new Vector2(80f, 80f);
        private bool addAnimator = true;

        [MenuItem("Soul Casters/Combat/Create Target Indicator UI")]
        public static void ShowWindow()
        {
            GetWindow<TargetIndicatorCreator>("Target Indicator Creator");
        }

        private void OnGUI()
        {
            GUILayout.Label("Target Indicator UI Creator", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            targetCanvas = (Canvas)EditorGUILayout.ObjectField("Target Canvas", targetCanvas, typeof(Canvas), true);
            indicatorSprite = (Sprite)EditorGUILayout.ObjectField("Indicator Sprite", indicatorSprite, typeof(Sprite), false);
            indicatorColor = EditorGUILayout.ColorField("Indicator Color", indicatorColor);
            size = EditorGUILayout.Vector2Field("Size", size);
            addAnimator = EditorGUILayout.Toggle("Add Animator", addAnimator);

            EditorGUILayout.Space();

            if (GUILayout.Button("Create Target Indicator", GUILayout.Height(30)))
            {
                CreateIndicator();
            }

            EditorGUILayout.HelpBox(
                "Dit creëert een UI GameObject met Image component voor de target indicator.\n\n" +
                "Sleep het resultaat naar het 'Target Indicator UI Prefab' veld in TargetSelector.",
                MessageType.Info
            );
        }

        private void CreateIndicator()
        {
            if (targetCanvas == null)
            {
                EditorUtility.DisplayDialog("Error", "Selecteer eerst een Canvas!", "OK");
                return;
            }

            GameObject indicator = new GameObject("Target Indicator UI");
            indicator.transform.SetParent(targetCanvas.transform, false);

            RectTransform rectTransform = indicator.AddComponent<RectTransform>();
            rectTransform.sizeDelta = size;
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.zero;
            rectTransform.pivot = new Vector2(0.5f, 0.5f);

            Image image = indicator.AddComponent<Image>();
            
            if (indicatorSprite != null)
            {
                image.sprite = indicatorSprite;
            }
            else
            {
                image.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
            }
            
            image.color = indicatorColor;
            image.raycastTarget = false;

            CanvasGroup canvasGroup = indicator.AddComponent<CanvasGroup>();
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;

            if (addAnimator)
            {
                TargetIndicatorUIAnimator animator = indicator.AddComponent<TargetIndicatorUIAnimator>();
            }

            Selection.activeGameObject = indicator;
            
            Debug.Log("Target Indicator UI created! Maak er een prefab van en sleep het naar TargetSelector.");
        }
    }
}

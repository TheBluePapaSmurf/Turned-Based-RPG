#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Soulcast.DialogueSystem.Editor
{
    [CustomEditor(typeof(Dialogue))]
    public class DialogueEditor : UnityEditor.Editor
    {
        private SerializedProperty dialogueIdProperty;
        private SerializedProperty dialogueDescriptionProperty;
        private SerializedProperty nodesProperty;
        private SerializedProperty startNodeIdProperty;

        private bool showNodesList = true;

        private void OnEnable()
        {
            dialogueIdProperty = serializedObject.FindProperty("dialogueId");
            dialogueDescriptionProperty = serializedObject.FindProperty("dialogueDescription");
            nodesProperty = serializedObject.FindProperty("nodes");
            startNodeIdProperty = serializedObject.FindProperty("startNodeId");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.LabelField("Dialogue Settings", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(dialogueIdProperty);
            EditorGUILayout.PropertyField(dialogueDescriptionProperty);
            EditorGUILayout.PropertyField(startNodeIdProperty);

            EditorGUILayout.Space(10);

            showNodesList = EditorGUILayout.Foldout(showNodesList, $"Dialogue Nodes ({nodesProperty.arraySize})", true);

            if (showNodesList)
            {
                EditorGUI.indentLevel++;

                for (int nodeIndex = 0; nodeIndex < nodesProperty.arraySize; nodeIndex++)
                {
                    SerializedProperty nodeProperty = nodesProperty.GetArrayElementAtIndex(nodeIndex);
                    DrawNodeEditor(nodeProperty, nodeIndex);
                }

                EditorGUILayout.Space(5);

                if (GUILayout.Button("Add New Node", GUILayout.Height(30)))
                {
                    nodesProperty.InsertArrayElementAtIndex(nodesProperty.arraySize);
                    SerializedProperty newNode = nodesProperty.GetArrayElementAtIndex(nodesProperty.arraySize - 1);
                    newNode.FindPropertyRelative("nodeId").intValue = nodesProperty.arraySize - 1;
                }

                EditorGUI.indentLevel--;
            }

            serializedObject.ApplyModifiedProperties();
        }

        private void DrawNodeEditor(SerializedProperty nodeProperty, int nodeIndex)
        {
            SerializedProperty nodeIdProperty = nodeProperty.FindPropertyRelative("nodeId");
            SerializedProperty dialogueTextProperty = nodeProperty.FindPropertyRelative("dialogueText");
            SerializedProperty speakerNameProperty = nodeProperty.FindPropertyRelative("speakerName");
            SerializedProperty voiceOverClipProperty = nodeProperty.FindPropertyRelative("voiceOverClip");
            SerializedProperty choicesProperty = nodeProperty.FindPropertyRelative("choices");
            SerializedProperty nodeConditionsProperty = nodeProperty.FindPropertyRelative("nodeConditions");
            SerializedProperty isEndNodeProperty = nodeProperty.FindPropertyRelative("isEndNode");

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            string nodeLabel = $"Node {nodeIdProperty.intValue}: {speakerNameProperty.stringValue}";
            nodeProperty.isExpanded = EditorGUILayout.Foldout(nodeProperty.isExpanded, nodeLabel, true);

            if (nodeProperty.isExpanded)
            {
                EditorGUI.indentLevel++;

                EditorGUILayout.PropertyField(nodeIdProperty);
                EditorGUILayout.PropertyField(speakerNameProperty);
                EditorGUILayout.PropertyField(dialogueTextProperty);
                EditorGUILayout.PropertyField(voiceOverClipProperty);
                EditorGUILayout.PropertyField(isEndNodeProperty);

                EditorGUILayout.Space(5);
                EditorGUILayout.PropertyField(nodeConditionsProperty, true);

                EditorGUILayout.Space(5);
                EditorGUILayout.PropertyField(choicesProperty, true);

                EditorGUILayout.Space(5);

                EditorGUILayout.BeginHorizontal();
                if (GUILayout.Button("Duplicate Node"))
                {
                    DuplicateNode(nodeIndex);
                }
                if (GUILayout.Button("Delete Node", GUILayout.Width(100)))
                {
                    DeleteNode(nodeIndex);
                }
                EditorGUILayout.EndHorizontal();

                EditorGUI.indentLevel--;
            }

            EditorGUILayout.EndVertical();
            EditorGUILayout.Space(5);
        }

        private void DuplicateNode(int nodeIndex)
        {
            nodesProperty.InsertArrayElementAtIndex(nodeIndex);
            SerializedProperty duplicatedNode = nodesProperty.GetArrayElementAtIndex(nodeIndex + 1);
            duplicatedNode.FindPropertyRelative("nodeId").intValue = nodesProperty.arraySize - 1;
            serializedObject.ApplyModifiedProperties();
        }

        private void DeleteNode(int nodeIndex)
        {
            if (EditorUtility.DisplayDialog("Delete Node",
                $"Are you sure you want to delete node {nodeIndex}?",
                "Delete", "Cancel"))
            {
                nodesProperty.DeleteArrayElementAtIndex(nodeIndex);
                serializedObject.ApplyModifiedProperties();
            }
        }
    }
}
#endif

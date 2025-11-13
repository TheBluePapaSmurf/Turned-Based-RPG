using UnityEngine;
using Soulcast.SaveSystem;

namespace Soulcast.DialogueSystem
{
    public class DialogueHistoryTracker : MonoBehaviour
    {
        private static DialogueHistoryTracker instance;
        public static DialogueHistoryTracker Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindFirstObjectByType<DialogueHistoryTracker>();
                    if (instance == null)
                    {
                        GameObject trackerObject = new GameObject("DialogueHistoryTracker");
                        instance = trackerObject.AddComponent<DialogueHistoryTracker>();
                    }
                }
                return instance;
            }
        }

        private DialogueHistoryData currentHistoryData;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);

            SubscribeToSaveEvents();
            LoadHistoryData();
        }

        private void SubscribeToSaveEvents()
        {
            SaveManager.OnBeforeSave += SaveHistoryData;
            SaveManager.OnAfterLoad += LoadHistoryData;
        }

        private void OnDestroy()
        {
            SaveManager.OnBeforeSave -= SaveHistoryData;
            SaveManager.OnAfterLoad -= LoadHistoryData;
        }

        private void SaveHistoryData()
        {
            SaveData saveData = SaveManager.Instance.GetCurrentSaveData();
            if (saveData != null && currentHistoryData != null)
            {
                saveData.dialogueHistory = currentHistoryData;
                Debug.Log("Dialogue history saved successfully");
            }
        }

        private void LoadHistoryData()
        {
            SaveData saveData = SaveManager.Instance.GetCurrentSaveData();
            if (saveData != null)
            {
                if (saveData.dialogueHistory == null)
                {
                    saveData.dialogueHistory = new DialogueHistoryData();
                }
                currentHistoryData = saveData.dialogueHistory;
                Debug.Log("Dialogue history loaded successfully");
            }
            else
            {
                currentHistoryData = new DialogueHistoryData();
            }
        }

        public DialogueHistoryData GetHistoryData()
        {
            if (currentHistoryData == null)
            {
                currentHistoryData = new DialogueHistoryData();
            }
            return currentHistoryData;
        }

        public void MarkDialogueCompleted(string dialogueId)
        {
            GetHistoryData().MarkDialogueAsCompleted(dialogueId);
        }

        public void RecordChoice(string dialogueId, int nodeId, int choiceIndex, string choiceText)
        {
            GetHistoryData().RecordChoice(dialogueId, nodeId, choiceIndex, choiceText);
        }

        public bool HasCompletedDialogue(string dialogueId)
        {
            return GetHistoryData().HasCompletedDialogue(dialogueId);
        }

        public int GetEncounterCount(string dialogueId)
        {
            return GetHistoryData().GetEncounterCount(dialogueId);
        }

        public void SetCustomFlag(string flagName, string value)
        {
            GetHistoryData().SetCustomFlag(flagName, value);
        }

        public string GetCustomFlag(string flagName, string defaultValue = "")
        {
            return GetHistoryData().GetCustomFlag(flagName, defaultValue);
        }
    }
}

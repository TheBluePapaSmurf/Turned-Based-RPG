using Soulcast.DialogueSystem;
using System;

namespace Soulcast.SaveSystem
{
    [Serializable]
    public class SaveData
    {
        public int saveVersion = 1;
        public string lastSaveTime;

        public PlayerCharacterData playerCharacter;
        public DialogueHistoryData dialogueHistory;

        public SaveData()
        {
            lastSaveTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            playerCharacter = new PlayerCharacterData();
            dialogueHistory = new DialogueHistoryData();
        }

        public void UpdateTimestamp()
        {
            lastSaveTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }
    }
}

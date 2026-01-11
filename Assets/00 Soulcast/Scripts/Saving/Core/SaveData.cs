using Soulcast.DialogueSystem;
using Soulcast.Inventory;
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
        public InventoryData inventoryData;

        public SaveData()
        {
            lastSaveTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            playerCharacter = new PlayerCharacterData();
            dialogueHistory = new DialogueHistoryData();
            inventoryData = new InventoryData();
        }

        public void UpdateTimestamp()
        {
            lastSaveTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }
    }
}

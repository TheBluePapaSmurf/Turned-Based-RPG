using Soulcast.DialogueSystem;
using Soulcast.Inventory;
using Soulcast.Combat.Managers;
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
        public PlayerTeamData playerTeamData;

        public SaveData()
        {
            lastSaveTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            playerCharacter = new PlayerCharacterData();
            dialogueHistory = new DialogueHistoryData();
            inventoryData = new InventoryData();
            playerTeamData = new PlayerTeamData();
        }

        public void UpdateTimestamp()
        {
            lastSaveTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }
    }
}

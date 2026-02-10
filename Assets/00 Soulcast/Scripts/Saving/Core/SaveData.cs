using Soulcast.DialogueSystem;
using Soulcast.Inventory;
using Soulcast.Combat.Managers;
using Soulcast.Tutorial;
using System;

namespace Soulcast.SaveSystem
{
    [Serializable]
    public class SaveData
    {
        public int saveVersion = 1;
        public string lastSaveTime;
        public string currentSceneName;

        public PlayerCharacterData playerCharacter;
        public SerializablePlayerMonsterData playerMonsterData;
        public DialogueHistoryData dialogueHistory;
        public InventoryData inventoryData;
        public PlayerTeamData playerTeamData;
        public TutorialProgressData tutorialProgress;

        public SaveData()
        {
            lastSaveTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            playerCharacter = new PlayerCharacterData();
            playerMonsterData = null;
            dialogueHistory = new DialogueHistoryData();
            inventoryData = new InventoryData();
            playerTeamData = new PlayerTeamData();
            tutorialProgress = new TutorialProgressData();
        }

        public void UpdateTimestamp()
        {
            lastSaveTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }
    }
}

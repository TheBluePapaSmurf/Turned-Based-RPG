using UnityEngine;
using System.Collections.Generic;

namespace Soulcast.Inventory.Testing
{
    public class StarterSoulStones : MonoBehaviour
    {
        [Header("Starter Soul Stones")]
        [Tooltip("Soul Stones om te geven bij start")]
        [SerializeField] private List<SoulStoneGrant> starterGrants = new List<SoulStoneGrant>();

        [Header("Debug")]
        [SerializeField] private bool alwaysGiveOnStart = false;

        private const string STARTER_STONES_KEY = "HasReceivedStarterSoulStones";

        private void Start()
        {
            if (starterGrants == null || starterGrants.Count == 0)
                return;

            if (alwaysGiveOnStart || !HasReceivedStarterStones())
            {
                GiveStarterSoulStones();
            }
        }

        private void GiveStarterSoulStones()
        {
            if (InventoryManager.Instance == null)
            {
                Debug.LogWarning("InventoryManager not found! Cannot give starter Soul Stones.");
                return;
            }

            foreach (var grant in starterGrants)
            {
                if (grant.soulStone != null && grant.amount > 0)
                {
                    InventoryManager.Instance.AddSoulStone(grant.soulStone, grant.amount);
                    Debug.Log($"Starter: {grant.amount}x {grant.soulStone.StoneName} gegeven");
                }
            }

            MarkStarterStonesReceived();
        }

        private bool HasReceivedStarterStones()
        {
            return PlayerPrefs.GetInt(STARTER_STONES_KEY, 0) == 1;
        }

        private void MarkStarterStonesReceived()
        {
            PlayerPrefs.SetInt(STARTER_STONES_KEY, 1);
            PlayerPrefs.Save();
        }

        [ContextMenu("Reset Starter Stones Flag")]
        private void ResetStarterStonesFlag()
        {
            PlayerPrefs.DeleteKey(STARTER_STONES_KEY);
            PlayerPrefs.Save();
            Debug.Log("Starter Soul Stones flag gereset. Speler kan weer starter stones ontvangen.");
        }

        [ContextMenu("Give Starter Stones Now")]
        private void GiveStarterStonesNow()
        {
            GiveStarterSoulStones();
        }
    }

    [System.Serializable]
    public class SoulStoneGrant
    {
        public SoulStoneData soulStone;
        public int amount = 10;
    }
}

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
            return PlayerPrefs.GetInt(
                GameStrings.PlayerPrefsKeys.HasReceivedStarterSoulStones,
                GameConstants.General.BooleanFalseInt) == GameConstants.General.BooleanTrueInt;
        }

        private void MarkStarterStonesReceived()
        {
            PlayerPrefs.SetInt(
                GameStrings.PlayerPrefsKeys.HasReceivedStarterSoulStones,
                GameConstants.General.BooleanTrueInt);
            PlayerPrefs.Save();
        }

        [ContextMenu("Reset Starter Stones Flag")]
        private void ResetStarterStonesFlag()
        {
            PlayerPrefs.DeleteKey(GameStrings.PlayerPrefsKeys.HasReceivedStarterSoulStones);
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

using UnityEngine;

namespace Soulcast.Tutorial
{
    public class TutorialUITracker : MonoBehaviour
    {
        public static TutorialUITracker Instance { get; private set; }
        
        public bool HasInventoryBeenOpened { get; private set; }
        public bool HasRunePanelBeenOpened { get; private set; }
        public bool HasTeamPanelBeenOpened { get; private set; }
        
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            Instance = this;
        }
        
        public void RecordInventoryOpened()
        {
            if (!HasInventoryBeenOpened)
            {
                HasInventoryBeenOpened = true;
                Debug.Log("[TutorialUITracker] Inventory geopend voor het eerst");
            }
        }
        
        public void RecordRunePanelOpened()
        {
            if (!HasRunePanelBeenOpened)
            {
                HasRunePanelBeenOpened = true;
                Debug.Log("[TutorialUITracker] Rune panel geopend voor het eerst");
            }
        }
        
        public void RecordTeamPanelOpened()
        {
            if (!HasTeamPanelBeenOpened)
            {
                HasTeamPanelBeenOpened = true;
                Debug.Log("[TutorialUITracker] Team panel geopend voor het eerst");
            }
        }
        
        public void ResetTracking()
        {
            HasInventoryBeenOpened = false;
            HasRunePanelBeenOpened = false;
            HasTeamPanelBeenOpened = false;
            Debug.Log("[TutorialUITracker] Tracking gereset");
        }
    }
}

using UnityEngine;
using UnityEngine.UI;
using Soulcast.Combat.Data;

namespace Soulcast.Inventory.UI
{
    [RequireComponent(typeof(Button))]
    public class RuneItem : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Image iconImage;
        [SerializeField] private Image rarityBackground;

        [Header("Database")]
        [SerializeField] private RuneRarityDatabase rarityDatabase;

        private RuneData runeData;
        private string runeInstanceId;
        private Button button;

        public RuneData RuneData => runeData;
        public string RuneInstanceId => runeInstanceId;

        private void Awake()
        {
            button = GetComponent<Button>();
        }

        public void Setup(RuneData rune, string instanceId)
        {
            runeData = rune;
            runeInstanceId = instanceId;
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            if (runeData == null)
            {
                Debug.LogWarning("[RuneItem] RuneData is null!");
                return;
            }

            if (rarityDatabase == null)
            {
                Debug.LogError("[RuneItem] RuneRarityDatabase is not assigned! Please assign it in the RuneItem prefab.");
                return;
            }

            if (iconImage != null)
            {
                iconImage.sprite = runeData.Icon;
            }

            if (rarityBackground != null)
            {
                Sprite raritySprite = rarityDatabase.GetRarityBackground(runeData.Slot, runeData.Rarity);
                if (raritySprite != null)
                {
                    rarityBackground.sprite = raritySprite;
                }
                else
                {
                    Debug.LogWarning($"[RuneItem] Could not load rarity sprite for Slot {(int)runeData.Slot} {runeData.Rarity}");
                }
            }
        }
    }
}

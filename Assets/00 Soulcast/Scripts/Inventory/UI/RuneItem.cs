using UnityEngine;
using UnityEngine.UI;
using Soulcast.Combat.Data;

namespace Soulcast.Inventory.UI
{
    public class RuneItem : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Image iconImage;
        [SerializeField] private Image rarityBackground;

        [Header("Database")]
        [SerializeField] private RuneRarityDatabase rarityDatabase;

        private RuneData runeData;

        public void Setup(RuneData rune)
        {
            runeData = rune;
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
                    Debug.Log($"[RuneItem] Set rarity background for {runeData.Slot} {runeData.Rarity}: {raritySprite.name}");
                }
                else
                {
                    Debug.LogWarning($"[RuneItem] Could not load rarity sprite for Slot {(int)runeData.Slot} {runeData.Rarity}");
                }
            }
        }

        public void OnClick()
        {
            Debug.Log($"[RuneItem] Clicked rune: {runeData.RuneName}");
        }
    }
}

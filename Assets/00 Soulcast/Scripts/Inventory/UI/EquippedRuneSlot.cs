using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Soulcast.Combat.Data;

namespace Soulcast.Inventory.UI
{
    public class EquippedRuneSlot : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Image runeIcon;
        [SerializeField] private Image runeSetIcon;
        [SerializeField] private Image rarityBorder;
        [SerializeField] private TextMeshProUGUI slotNumberText;
        [SerializeField] private TextMeshProUGUI runeLevelText;
        [SerializeField] private GameObject emptyStateObject;
        [SerializeField] private GameObject filledStateObject;

        [Header("Optional Tooltip")]
        [SerializeField] private Button slotButton;

        [Header("Databases")]
        [SerializeField] private RuneIconDatabase iconDatabase;
        [SerializeField] private RuneRarityDatabase rarityDatabase;

        [Header("Empty State")]
        [SerializeField] private Color emptySlotColor = new Color(0.3f, 0.3f, 0.3f, 0.5f);
        [SerializeField] private Sprite emptySlotSprite;

        private RuneData currentRune;
        private int slotNumber;

        public void ShowRune(RuneData rune, int slot)
        {
            if (rune == null)
            {
                ShowEmpty(slot);
                return;
            }

            currentRune = rune;
            slotNumber = slot;

            if (emptyStateObject != null)
                emptyStateObject.SetActive(false);

            if (filledStateObject != null)
                filledStateObject.SetActive(true);

            if (slotNumberText != null)
            {
                slotNumberText.text = slot.ToString();
            }

            if (runeIcon != null)
            {
                runeIcon.enabled = true;
                
                if (rune.Icon != null)
                {
                    runeIcon.sprite = rune.Icon;
                }
                else if (iconDatabase != null)
                {
                    Sprite icon = iconDatabase.GetIconForSet(rune.SetType);
                    runeIcon.sprite = icon != null ? icon : emptySlotSprite;
                }
                
                runeIcon.color = Color.white;
            }

            if (runeSetIcon != null)
            {
                runeSetIcon.enabled = true;
                
                if (iconDatabase != null)
                {
                    Sprite setIcon = iconDatabase.GetIconForSet(rune.SetType);
                    runeSetIcon.sprite = setIcon;
                }
            }

            if (rarityBorder != null)
            {
                rarityBorder.enabled = true;
                
                if (rarityDatabase != null)
                {
                    Sprite raritySprite = rarityDatabase.GetRarityBackground(rune.Slot, rune.Rarity);
                    if (raritySprite != null)
                    {
                        rarityBorder.sprite = raritySprite;
                    }
                }
                
                Color rarityColor = GetRarityColor(rune.Rarity);
                rarityBorder.color = rarityColor;
            }

            if (runeLevelText != null)
            {
                runeLevelText.gameObject.SetActive(true);
                runeLevelText.text = $"+{rune.Level}";
            }

            if (slotButton != null)
            {
                slotButton.interactable = true;
            }
        }

        public void ShowEmpty(int slot)
        {
            currentRune = null;
            slotNumber = slot;

            if (emptyStateObject != null)
                emptyStateObject.SetActive(true);

            if (filledStateObject != null)
                filledStateObject.SetActive(false);

            if (slotNumberText != null)
            {
                slotNumberText.text = slot.ToString();
            }

            if (runeIcon != null)
            {
                runeIcon.enabled = true;
                runeIcon.sprite = emptySlotSprite;
                runeIcon.color = emptySlotColor;
            }

            if (runeSetIcon != null)
            {
                runeSetIcon.enabled = false;
            }

            if (rarityBorder != null)
            {
                rarityBorder.enabled = false;
            }

            if (runeLevelText != null)
            {
                runeLevelText.gameObject.SetActive(false);
            }

            if (slotButton != null)
            {
                slotButton.interactable = false;
            }
        }

        private Color GetRarityColor(RuneRarity rarity)
        {
            return rarity switch
            {
                RuneRarity.Common => new Color(0.6f, 0.6f, 0.6f, 1f),
                RuneRarity.Rare => new Color(0.3f, 0.8f, 0.3f, 1f),
                RuneRarity.Heroic => new Color(0.3f, 0.5f, 1f, 1f),
                RuneRarity.Legendary => new Color(0.8f, 0.4f, 1f, 1f),
                RuneRarity.Ancient => new Color(1f, 0.6f, 0.2f, 1f),
                _ => Color.white
            };
        }

        public RuneData GetRune()
        {
            return currentRune;
        }

        public int GetSlotNumber()
        {
            return slotNumber;
        }

        public bool IsEmpty()
        {
            return currentRune == null;
        }

        public void OnSlotClicked()
        {
            if (currentRune != null)
            {
                Debug.Log($"[EquippedRuneSlot] Clicked slot {slotNumber} with rune: {currentRune.name}");
            }
            else
            {
                Debug.Log($"[EquippedRuneSlot] Clicked empty slot {slotNumber}");
            }
        }
    }
}

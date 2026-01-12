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

        private void Awake()
        {
            button = GetComponent<Button>();
            if (button != null)
            {
                button.onClick.AddListener(OnClick);
            }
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
            Debug.Log($"[RuneItem] OnClick called! RuneData: {runeData?.RuneId}, InstanceId: {runeInstanceId}");
            
            if (runeData == null)
            {
                Debug.LogWarning("[RuneItem] Cannot open popup: RuneData is null!");
                return;
            }

            if (RunePopupManager.Instance == null)
            {
                Debug.LogError("[RuneItem] RunePopupManager.Instance is null! Make sure RunePopupManager exists in the scene.");
                return;
            }

            Debug.Log($"[RuneItem] Opening popup for rune: {runeData.RuneId}");
            RunePopupManager.Instance.ShowRunePopup(runeData, runeInstanceId);
        }

        private void OnDestroy()
        {
            if (button != null)
            {
                button.onClick.RemoveListener(OnClick);
            }
        }
    }
}

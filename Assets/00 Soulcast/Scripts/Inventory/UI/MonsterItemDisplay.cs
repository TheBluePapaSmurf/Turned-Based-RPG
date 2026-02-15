using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Soulcast.Combat.Monsters;
using Soulcast.Combat.Data;

namespace Soulcast.Inventory.UI
{
    public class MonsterItemDisplay : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Image monsterIconImage;
        [SerializeField] private Image rarityBorderImage;
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private Transform starsContainer;
        [SerializeField] private GameObject starPrefab;

        [Header("Element Icon")]
        [SerializeField] private Image elementIcon;

        [Header("Rarity Colors")]
        [SerializeField] private Color normalColor = Color.gray;
        [SerializeField] private Color rareColor = Color.blue;
        [SerializeField] private Color mythicalColor = new Color(0.6f, 0f, 0.8f);
        [SerializeField] private Color legendaryColor = new Color(1f, 0.84f, 0f);

        private MonsterInstance currentMonster;

        public void SetMonster(MonsterInstance monster)
        {
            if (monster == null)
            {
                Debug.LogError("[MonsterItemDisplay] Monster is null!");
                return;
            }

            currentMonster = monster;
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            if (currentMonster == null) return;

            MonsterData data = currentMonster.MonsterData;

            // Monster icon
            if (monsterIconImage != null && data.Portrait != null)
            {
                monsterIconImage.sprite = data.Portrait;
            }

            // Level
            if (levelText != null)
            {
                levelText.text = $"Lv.{currentMonster.CurrentLevel}";
            }

            // Stars
            if (starsContainer != null && starPrefab != null)
            {
                ClearStars();
                for (int i = 0; i < data.BaseStars; i++)
                {
                    GameObject star = Instantiate(starPrefab, starsContainer);
                    star.SetActive(true);
                }
            }

            // Rarity border color
            if (rarityBorderImage != null)
            {
                rarityBorderImage.color = GetRarityColor(data.BaseStars);
            }

            // Element icon
            if (elementIcon != null && data.Element != null && data.Element.Icon != null)
            {
                elementIcon.sprite = data.Element.Icon;
                elementIcon.gameObject.SetActive(true);
            }
        }

        private void ClearStars()
        {
            if (starsContainer == null) return;

            foreach (Transform child in starsContainer)
            {
                Destroy(child.gameObject);
            }
        }

        private Color GetRarityColor(int stars)
        {
            if (stars >= 5) return legendaryColor;
            if (stars >= 4) return mythicalColor;
            if (stars >= 3) return rareColor;
            return normalColor;
        }

        private void OnValidate()
        {
            // Auto-find references if not assigned
            if (monsterIconImage == null)
                monsterIconImage = transform.Find("MonsterIcon")?.GetComponent<Image>();
            
            if (levelText == null)
                levelText = transform.Find("LevelText")?.GetComponent<TextMeshProUGUI>();
            
            if (starsContainer == null)
                starsContainer = transform.Find("Stars");
            
            if (rarityBorderImage == null)
                rarityBorderImage = GetComponent<Image>();
        }
    }
}

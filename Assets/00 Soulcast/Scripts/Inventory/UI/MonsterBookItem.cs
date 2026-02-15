using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Soulcast.Combat.Data;

namespace Soulcast.Inventory.UI
{
    public class MonsterBookItem : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Image monsterPortrait;
        [SerializeField] private TextMeshProUGUI monsterNameText;
        [SerializeField] private Image elementIcon;
        
        [Header("Star Display")]
        [SerializeField] private Transform starsContainer;
        [SerializeField] private GameObject starPrefab;

        [Header("Ownership Display")]
        [SerializeField] private GameObject ownedIndicator;
        [SerializeField] private GameObject unownedOverlay;
        
        [Header("Fragment Display")]
        [SerializeField] private TextMeshProUGUI fragmentCountText;
        [SerializeField] private GameObject fragmentPanel;
        [SerializeField] private UnityEngine.UI.Slider fragmentSlider;
        [SerializeField] private TextMeshProUGUI notOwnedText;

        private MonsterData monsterData;
        private bool isOwned;
        private int fragmentCount;
        private int maxFragments;

        public void Setup(MonsterData data, bool owned, int fragments)
        {
            monsterData = data;
            isOwned = owned;
            fragmentCount = fragments;
            maxFragments = GetMaxFragmentsForStars(data.BaseStars);

            UpdateDisplay();
        }

        private int GetMaxFragmentsForStars(int stars)
        {
            switch (stars)
            {
                case 1: return 30;
                case 2: return 50;
                case 3: return 80;
                case 4: return 120;
                case 5: return 200;
                default: return 30;
            }
        }

        private void UpdateDisplay()
        {
            if (monsterData == null)
            {
                Debug.LogWarning("[MonsterBookItem] MonsterData is null!");
                return;
            }

            if (monsterPortrait != null && monsterData.Portrait != null)
            {
                monsterPortrait.sprite = monsterData.Portrait;
                
                Color portraitColor = (!isOwned && fragmentCount == 0) 
                    ? new Color(0.5f, 0.5f, 0.5f, 1f) 
                    : Color.white;
                monsterPortrait.color = portraitColor;
            }

            if (monsterNameText != null)
            {
                monsterNameText.text = monsterData.MonsterName;
            }

            if (elementIcon != null && monsterData.Element != null)
            {
                elementIcon.sprite = monsterData.Element.Icon;
                elementIcon.enabled = true;
            }

            UpdateStarDisplay(monsterData.BaseStars);

            if (ownedIndicator != null)
            {
                ownedIndicator.SetActive(isOwned);
            }

            if (unownedOverlay != null)
            {
                unownedOverlay.SetActive(!isOwned && fragmentCount == 0);
                
                Image overlayImage = unownedOverlay.GetComponent<Image>();
                if (overlayImage != null)
                {
                    overlayImage.color = new Color(0f, 0f, 0f, 0.5f);
                }
            }

            UpdateFragmentDisplay();
        }

        private void UpdateStarDisplay(int stars)
        {
            if (starsContainer == null || starPrefab == null)
                return;

            foreach (Transform child in starsContainer)
            {
                Destroy(child.gameObject);
            }

            for (int i = 0; i < stars; i++)
            {
                Instantiate(starPrefab, starsContainer);
            }
        }

        private void UpdateFragmentDisplay()
        {
            bool hasFragments = fragmentCount > 0;
            bool showFragmentBar = !isOwned && hasFragments;
            bool showNotOwned = !isOwned && !hasFragments;

            if (fragmentPanel != null)
            {
                fragmentPanel.SetActive(showFragmentBar);
            }

            if (fragmentSlider != null)
            {
                fragmentSlider.gameObject.SetActive(showFragmentBar);
                if (showFragmentBar)
                {
                    fragmentSlider.maxValue = maxFragments;
                    fragmentSlider.value = fragmentCount;
                }
            }

            if (fragmentCountText != null)
            {
                fragmentCountText.gameObject.SetActive(showFragmentBar);
                if (showFragmentBar)
                {
                    fragmentCountText.text = $"{fragmentCount}/{maxFragments}";
                    
                    bool hasEnough = fragmentCount >= maxFragments;
                    fragmentCountText.color = hasEnough ? Color.green : Color.white;
                }
            }

            if (notOwnedText != null)
            {
                notOwnedText.gameObject.SetActive(showNotOwned);
            }
        }

        public void UpdateFragments(int newFragmentCount, bool owned)
        {
            fragmentCount = newFragmentCount;
            isOwned = owned;
            
            if (monsterData != null)
            {
                maxFragments = GetMaxFragmentsForStars(monsterData.BaseStars);
            }
            
            UpdateDisplay();
        }

        public string GetMonsterId()
        {
            return monsterData?.MonsterId;
        }

        public bool IsOwned()
        {
            return isOwned;
        }

        public int GetFragmentCount()
        {
            return fragmentCount;
        }
    }
}

using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using DG.Tweening;
using Soulcast.Combat.Monsters;
using Soulcast.Combat.Data;

namespace Soulcast.UI
{
    [RequireComponent(typeof(Button))]
    public class TeamSlot : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject emptySlotVisual;
        [SerializeField] private GameObject filledSlotVisual;
        [SerializeField] private Image monsterPortrait;
        [SerializeField] private Image elementIcon;
        [SerializeField] private TextMeshProUGUI levelText;
        
        [Header("Stars Display")]
        [SerializeField] private Transform starsContainer;
        [SerializeField] private GameObject starPrefab;
        
        [Header("Plus Icon")]
        [SerializeField] private GameObject plusIcon;
        
        [Header("Background")]
        [SerializeField] private Image backgroundImage;
        
        private Button button;
        private MonsterInstance currentMonster;
        private int slotIndex;
        private Action<int> onSlotClickedCallback;
        
        public MonsterInstance CurrentMonster => currentMonster;
        public bool IsEmpty => currentMonster == null;
        
        public void Initialize(int index, Action<int> onClickCallback)
        {
            slotIndex = index;
            onSlotClickedCallback = onClickCallback;
            
            button = GetComponent<Button>();
            if (button != null)
            {
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(OnSlotClicked);
            }
            
            ClearSlot();
        }
        
        public void SetMonster(MonsterInstance monster)
        {
            currentMonster = monster;
            
            if (monster == null)
            {
                ClearSlot();
                return;
            }
            
            UpdateDisplay();
        }
        
        public void ClearSlot()
        {
            currentMonster = null;
            
            if (emptySlotVisual != null)
            {
                emptySlotVisual.SetActive(true);
            }
            
            if (filledSlotVisual != null)
            {
                filledSlotVisual.SetActive(false);
            }
            
            if (plusIcon != null)
            {
                plusIcon.SetActive(true);
            }
            
            ClearStars();
        }
        
        private void UpdateDisplay()
        {
            if (currentMonster == null)
            {
                ClearSlot();
                return;
            }
            
            if (emptySlotVisual != null)
            {
                emptySlotVisual.SetActive(false);
            }
            
            if (filledSlotVisual != null)
            {
                filledSlotVisual.SetActive(true);
            }
            
            if (plusIcon != null)
            {
                plusIcon.SetActive(false);
            }
            
            if (monsterPortrait != null && currentMonster.Icon != null)
            {
                monsterPortrait.sprite = currentMonster.Icon;
                monsterPortrait.enabled = true;
            }
            
            if (levelText != null)
            {
                levelText.text = $"Lv.{currentMonster.CurrentLevel}";
            }
            
            UpdateElementIcon(currentMonster.MonsterData.Element);
            UpdateStarDisplay(currentMonster.CurrentStars);
        }
        
        private void UpdateElementIcon(ElementData elementData)
        {
            if (elementIcon == null) return;
            
            if (elementData != null && elementData.Icon != null)
            {
                elementIcon.sprite = elementData.Icon;
                elementIcon.enabled = true;
            }
            else
            {
                elementIcon.enabled = false;
            }
        }
        
        private void UpdateStarDisplay(int starCount)
        {
            ClearStars();
            
            if (starsContainer == null || starPrefab == null)
            {
                return;
            }
            
            for (int i = 0; i < starCount; i++)
            {
                Instantiate(starPrefab, starsContainer);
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
        
        private void OnSlotClicked()
        {
            onSlotClickedCallback?.Invoke(slotIndex);
        }
        
        private void OnDestroy()
        {
            if (button != null)
            {
                button.onClick.RemoveListener(OnSlotClicked);
            }
            
            ClearStars();
        }
    }
}

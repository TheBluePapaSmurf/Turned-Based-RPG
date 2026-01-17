using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Soulcast.Combat.Monsters;
using Soulcast.Combat.Data;
using Soulcast.Inventory.UI;

namespace Soulcast.UI
{
    [RequireComponent(typeof(Button))]
    public class TeamMonsterListItem : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Image monsterPortrait;
        [SerializeField] private Image elementIcon;
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private TextMeshProUGUI monsterNameText;
        
        [Header("Stars Display")]
        [SerializeField] private Transform starsContainer;
        [SerializeField] private GameObject starPrefab;
        
        [Header("In Team Indicator")]
        [SerializeField] private GameObject inTeamMarker;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Color normalColor = new Color(0.2f, 0.2f, 0.25f, 1f);
        [SerializeField] private Color inTeamColor = new Color(0.3f, 0.5f, 0.7f, 1f);
        [SerializeField] private Color disabledColor = new Color(0.15f, 0.15f, 0.18f, 0.7f);
        
        private Button button;
        private MonsterInstance monsterInstance;
        private bool isInTeam;
        
        public MonsterInstance MonsterInstance => monsterInstance;
        
        private void Awake()
        {
            button = GetComponent<Button>();
        }
        
        public void Setup(MonsterInstance monster, System.Action<MonsterInstance> onClickCallback)
        {
            monsterInstance = monster;
            
            if (button != null)
            {
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(() => onClickCallback?.Invoke(monsterInstance));
            }
            
            UpdateDisplay();
        }
        
        private void UpdateDisplay()
        {
            if (monsterInstance == null)
            {
                Debug.LogWarning("[TeamMonsterListItem] Monster instance is null!");
                return;
            }
            
            MonsterData data = monsterInstance.MonsterData;
            
            if (monsterPortrait != null && monsterInstance.Icon != null)
            {
                monsterPortrait.sprite = monsterInstance.Icon;
                monsterPortrait.enabled = true;
            }
            
            if (monsterNameText != null)
            {
                monsterNameText.text = data.MonsterName;
            }
            
            if (levelText != null)
            {
                levelText.text = $"Lv.{monsterInstance.CurrentLevel}";
            }
            
            UpdateElementIcon(data.Element);
            UpdateStarDisplay(monsterInstance.CurrentStars);
            UpdateInTeamStatus(false);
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
            if (starsContainer == null)
            {
                return;
            }
            
            foreach (Transform child in starsContainer)
            {
                Destroy(child.gameObject);
            }
            
            if (starPrefab == null)
            {
                return;
            }
            
            for (int i = 0; i < starCount; i++)
            {
                Instantiate(starPrefab, starsContainer);
            }
        }
        
        public void UpdateInTeamStatus(bool inTeam)
        {
            isInTeam = inTeam;
            
            if (inTeamMarker != null)
            {
                inTeamMarker.SetActive(inTeam);
            }
            
            if (backgroundImage != null)
            {
                backgroundImage.color = inTeam ? inTeamColor : normalColor;
            }
        }
        
        private void OnDestroy()
        {
            if (button != null)
            {
                button.onClick.RemoveAllListeners();
            }
            
            if (starsContainer != null)
            {
                foreach (Transform child in starsContainer)
                {
                    Destroy(child.gameObject);
                }
            }
        }
    }
}

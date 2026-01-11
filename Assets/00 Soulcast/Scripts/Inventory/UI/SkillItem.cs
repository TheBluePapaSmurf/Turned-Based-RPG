using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Soulcast.Inventory.UI
{
    public class SkillItem : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Image iconImage;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI descriptionText;

        private string skillId;

        public void Setup(string id)
        {
            skillId = id;
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            if (string.IsNullOrEmpty(skillId))
            {
                Debug.LogWarning("[SkillItem] SkillId is null or empty!");
                return;
            }

            if (nameText != null)
            {
                nameText.text = GetSkillDisplayName(skillId);
            }

            if (descriptionText != null)
            {
                descriptionText.text = GetSkillDescription(skillId);
            }

            if (iconImage != null)
            {
            }
        }

        private string GetSkillDisplayName(string id)
        {
            return id switch
            {
                "FIREBALL" => "Fireball",
                "HEAL" => "Heal",
                "SHIELD" => "Shield",
                "LIGHTNING_BOLT" => "Lightning Bolt",
                "ICE_SPIKE" => "Ice Spike",
                "EARTH_WALL" => "Earth Wall",
                _ => id.Replace("_", " ")
            };
        }

        private string GetSkillDescription(string id)
        {
            return id switch
            {
                "FIREBALL" => "Launches a ball of fire that deals damage",
                "HEAL" => "Restores HP to target ally",
                "SHIELD" => "Creates a protective barrier",
                "LIGHTNING_BOLT" => "Strikes target with lightning",
                "ICE_SPIKE" => "Pierces enemy with ice",
                "EARTH_WALL" => "Raises defensive wall",
                _ => "Skill description"
            };
        }

        public void OnClick()
        {
            Debug.Log($"[SkillItem] Clicked skill: {skillId}");
        }
    }
}

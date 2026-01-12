using UnityEngine;
using TMPro;

namespace Soulcast.Inventory.UI
{
    public class RuneSubStatItem : MonoBehaviour
    {
        [SerializeField] private TMP_Text statNameText;
        [SerializeField] private TMP_Text statValueText;

        public void Setup(string statName, string statValue)
        {
            if (statNameText != null)
            {
                statNameText.text = statName;
            }

            if (statValueText != null)
            {
                statValueText.text = statValue;
            }
        }
    }
}

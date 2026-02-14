using UnityEngine;
using Soulcast.Inventory.UI;

namespace Soulcast.UI.InGameMenu.Panels
{
    public class SummonPanel : AnimatedMenuPanel
    {
        [Header("Summon Panel References")]
        [SerializeField] private SummonUI summonUI;

        protected override void Awake()
        {
            base.Awake();
            
            if (summonUI == null)
                summonUI = GetComponentInChildren<SummonUI>();
        }

        protected override void OnInitialize()
        {
            base.OnInitialize();
        }

        protected override void OnOpen()
        {
            base.OnOpen();
            
            if (summonUI != null)
            {
                summonUI.enabled = true;
                summonUI.SelectSummonType(0);
            }
        }

        protected override void OnClose()
        {
            base.OnClose();
            
            if (summonUI != null)
            {
                summonUI.enabled = false;
            }
        }

        protected override void OnRefresh()
        {
            base.OnRefresh();
        }
    }
}

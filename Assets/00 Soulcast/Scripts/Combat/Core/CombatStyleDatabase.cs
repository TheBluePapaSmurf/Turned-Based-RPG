using UnityEngine;

namespace Soulcast.Combat
{
    [CreateAssetMenu(fileName = "CombatStyleDatabase", menuName = "Soulcast/Combat/Combat Style Database")]
    public class CombatStyleDatabase : ScriptableObject
    {
        [System.Serializable]
        public class CombatStyleEntry
        {
            [Header("Basic Info")]
            public CombatStyle style;
            public string displayName;
            [TextArea(2, 4)]
            public string description;
            
            [Header("Combat Properties")]
            public RuntimeAnimatorController animatorController;
            public bool isRanged;
            public float moveSpeedModifier = 1f;
        }

        public CombatStyleEntry[] styles = new CombatStyleEntry[6];

        private void OnEnable()
        {
            if (styles == null || styles.Length == 0)
            {
                return;
            }

            // Filter out null entries before passing to CombatStyleData to prevent
            // NullReferenceExceptions during iteration in GetAnimatorForStyle.
            var validInfos = new System.Collections.Generic.List<CombatStyleData.StyleInfo>();

            for (int i = 0; i < styles.Length; i++)
            {
                if (styles[i] == null) continue;

                validInfos.Add(new CombatStyleData.StyleInfo
                {
                    style             = styles[i].style,
                    displayName       = styles[i].displayName,
                    description       = styles[i].description,
                    animatorController = styles[i].animatorController,
                    isRanged          = styles[i].isRanged,
                    moveSpeedModifier = styles[i].moveSpeedModifier
                });
            }

            CombatStyleData.Initialize(validInfos.ToArray());
        }

        public CombatStyleEntry GetStyleEntry(CombatStyle style)
        {
            foreach (var entry in styles)
            {
                if (entry.style == style)
                {
                    return entry;
                }
            }
            return null;
        }
    }
}

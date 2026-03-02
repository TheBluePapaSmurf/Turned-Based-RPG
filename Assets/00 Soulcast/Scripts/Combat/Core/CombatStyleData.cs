using UnityEngine;

namespace Soulcast.Combat
{
    public static class CombatStyleData
    {
        [System.Serializable]
        public class StyleInfo
        {
            public CombatStyle style;
            public string displayName;
            public string description;
            public RuntimeAnimatorController animatorController;
            public bool isRanged;
            public float moveSpeedModifier = 1f;
        }

        private static StyleInfo[] styleInfos;

        public static void Initialize(StyleInfo[] infos)
        {
            styleInfos = infos;
        }

        public static RuntimeAnimatorController GetAnimatorForStyle(CombatStyle style)
        {
            if (styleInfos == null || styleInfos.Length == 0)
            {
                Debug.LogWarning("[CombatStyleData] StyleInfos not initialized!");
                return null;
            }

            foreach (var info in styleInfos)
            {
                if (info == null) continue;

                if (info.style == style)
                {
                    return info.animatorController;
                }
            }

            Debug.LogWarning($"[CombatStyleData] No animator found for style: {style}");
            return null;
        }

        public static bool IsRangedStyle(CombatStyle style)
        {
            if (styleInfos == null || styleInfos.Length == 0)
            {
                return style == CombatStyle.Ranger || style == CombatStyle.Wizard;
            }

            foreach (var info in styleInfos)
            {
                if (info.style == style)
                {
                    return info.isRanged;
                }
            }

            return false;
        }

        public static bool IsMeleeStyle(CombatStyle style)
        {
            return !IsRangedStyle(style);
        }

        public static string GetDisplayName(CombatStyle style)
        {
            if (styleInfos != null)
            {
                foreach (var info in styleInfos)
                {
                    if (info.style == style)
                    {
                        return info.displayName;
                    }
                }
            }

            return style switch
            {
                CombatStyle.Knight => "Ridder",
                CombatStyle.Berserker => "Berserker",
                CombatStyle.Assassin => "Assassijn",
                CombatStyle.Ranger => "Jager",
                CombatStyle.Wizard => "Tovenaar",
                CombatStyle.Lancer => "Lansier",
                _ => style.ToString()
            };
        }

        public static string GetDescription(CombatStyle style)
        {
            if (styleInfos != null)
            {
                foreach (var info in styleInfos)
                {
                    if (info.style == style)
                    {
                        return info.description;
                    }
                }
            }

            return style switch
            {
                CombatStyle.Knight => "Verdedig je team met zwaard en schild",
                CombatStyle.Berserker => "Overweldig vijanden met brute kracht",
                CombatStyle.Assassin => "Snel en dodelijk met dubbele zwaarden",
                CombatStyle.Ranger => "Precisie aanvallen van afstand met boog",
                CombatStyle.Wizard => "Beheers de elementen met magie",
                CombatStyle.Lancer => "Balans tussen bereik en kracht met speer",
                _ => ""
            };
        }

        public static string GetRangeType(CombatStyle style)
        {
            return IsRangedStyle(style) ? "Afstand" : "Dichtbij";
        }

        public static float GetMoveSpeedModifier(CombatStyle style)
        {
            if (styleInfos != null)
            {
                foreach (var info in styleInfos)
                {
                    if (info.style == style)
                    {
                        return info.moveSpeedModifier;
                    }
                }
            }

            return style switch
            {
                CombatStyle.Knight => 0.95f,
                CombatStyle.Berserker => 0.85f,
                CombatStyle.Assassin => 1.15f,
                CombatStyle.Ranger => 1.0f,
                CombatStyle.Wizard => 1.0f,
                CombatStyle.Lancer => 1.05f,
                _ => 1f
            };
        }
    }
}

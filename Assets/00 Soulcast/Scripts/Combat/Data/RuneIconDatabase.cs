using System;
using UnityEngine;

namespace Soulcast.Combat.Data
{
    [Serializable]
    public class RuneSetIcon
    {
        public RuneSetType setType;
        public Sprite icon;
    }

    [CreateAssetMenu(fileName = "RuneIconDatabase", menuName = "Soul Casters/Data/Rune Icon Database")]
    public class RuneIconDatabase : ScriptableObject
    {
        [SerializeField] private RuneSetIcon[] setIcons;

        public Sprite GetIconForSet(RuneSetType setType)
        {
            foreach (var setIcon in setIcons)
            {
                if (setIcon.setType == setType)
                {
                    return setIcon.icon;
                }
            }

            Debug.LogWarning($"[RuneIconDatabase] No icon found for set type: {setType}");
            return null;
        }

#if UNITY_EDITOR
        [ContextMenu("Auto-Assign Set Icons")]
        private void AutoAssignSetIcons()
        {
            setIcons = new RuneSetIcon[]
            {
                LoadSetIcon(RuneSetType.Energy, "Energy_Rune_Icon"),
                LoadSetIcon(RuneSetType.Fatal, "Fatal_Rune_Icon"),
                LoadSetIcon(RuneSetType.Swift, "Swift_Rune_Icon"),
                LoadSetIcon(RuneSetType.Blade, "Blade_Rune_Icon"),
                LoadSetIcon(RuneSetType.Rage, "Rage_Rune_Icon"),
                LoadSetIcon(RuneSetType.Focus, "Focus_Rune_Icon"),
                LoadSetIcon(RuneSetType.Endure, "Endure_Rune_Icon"),
                LoadSetIcon(RuneSetType.Guard, "Guard_Rune_Icon"),
                LoadSetIcon(RuneSetType.Violent, "Violent_Rune_Icon"),
                LoadSetIcon(RuneSetType.Will, "Will_Rune_Icon"),
                LoadSetIcon(RuneSetType.Vampire, "Vampire_Rune_Icon"),
                LoadSetIcon(RuneSetType.Nemesis, "Nemesis_Rune_Icon"),
                LoadSetIcon(RuneSetType.Shield, "Shield_Rune_Icon"),
                LoadSetIcon(RuneSetType.Revenge, "Revenge_Rune_Icon"),
                LoadSetIcon(RuneSetType.Despair, "Despair_Rune_Icon"),
                LoadSetIcon(RuneSetType.Destroy, "Destroy_Rune_Icon"),
                LoadSetIcon(RuneSetType.Fight, "Fight_Rune_Icon"),
                LoadSetIcon(RuneSetType.Determination, "Determination_Rune_Icon"),
                LoadSetIcon(RuneSetType.Enhance, "Enhance_Rune_Icon"),
                LoadSetIcon(RuneSetType.Accuracy, "Accuracy_Rune_Icon"),
                LoadSetIcon(RuneSetType.Tolerance, "Tolerance_Rune_Icon")
            };

            UnityEditor.EditorUtility.SetDirty(this);
            Debug.Log("[RuneIconDatabase] Auto-assigned all set icons!");
        }

        private RuneSetIcon LoadSetIcon(RuneSetType setType, string iconName)
        {
            string path = $"Assets/00 Soulcast/2D/Icons/Rune Icons/{iconName}.png";
            Sprite sprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(path);

            if (sprite != null)
            {
                Debug.Log($"[RuneIconDatabase] Loaded {setType}: {sprite.name}");
            }
            else
            {
                Debug.LogWarning($"[RuneIconDatabase] Could not load icon for {setType} at path: {path}");
            }

            return new RuneSetIcon { setType = setType, icon = sprite };
        }
#endif
    }
}

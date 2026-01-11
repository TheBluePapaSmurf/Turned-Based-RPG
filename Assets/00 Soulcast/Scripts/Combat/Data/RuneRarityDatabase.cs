using System;
using UnityEngine;

namespace Soulcast.Combat.Data
{
    [Serializable]
    public class RuneRaritySprites
    {
        public RuneRarity rarity;
        public Sprite slot1;
        public Sprite slot2;
        public Sprite slot3;
        public Sprite slot4;
        public Sprite slot5;
        public Sprite slot6;

        public Sprite GetSpriteForSlot(RuneSlot slot)
        {
            return slot switch
            {
                RuneSlot.Slot1 => slot1,
                RuneSlot.Slot2 => slot2,
                RuneSlot.Slot3 => slot3,
                RuneSlot.Slot4 => slot4,
                RuneSlot.Slot5 => slot5,
                RuneSlot.Slot6 => slot6,
                _ => null
            };
        }
    }

    [CreateAssetMenu(fileName = "RuneRarityDatabase", menuName = "Soul Casters/Data/Rune Rarity Database")]
    public class RuneRarityDatabase : ScriptableObject
    {
        [SerializeField] private RuneRaritySprites[] raritySprites;

        public Sprite GetRarityBackground(RuneSlot slot, RuneRarity rarity)
        {
            foreach (var rarityData in raritySprites)
            {
                if (rarityData.rarity == rarity)
                {
                    return rarityData.GetSpriteForSlot(slot);
                }
            }

            Debug.LogWarning($"[RuneRarityDatabase] No sprite found for {rarity} in {slot}");
            return null;
        }

#if UNITY_EDITOR
        [ContextMenu("Auto-Assign Sprites")]
        private void AutoAssignSprites()
        {
            raritySprites = new RuneRaritySprites[5];

            raritySprites[0] = LoadRaritySprites(RuneRarity.Common, "Common", "Commen");
            raritySprites[1] = LoadRaritySprites(RuneRarity.Rare, "Rare");
            raritySprites[2] = LoadRaritySprites(RuneRarity.Heroic, "Heroic");
            raritySprites[3] = LoadRaritySprites(RuneRarity.Legendary, "Legendary");
            raritySprites[4] = LoadRaritySprites(RuneRarity.Ancient, "Ancient");

            UnityEditor.EditorUtility.SetDirty(this);
            Debug.Log("[RuneRarityDatabase] Auto-assigned all rarity sprites!");
        }

        private RuneRaritySprites LoadRaritySprites(RuneRarity rarity, string rarityName, string altName = null)
        {
            RuneRaritySprites sprites = new RuneRaritySprites { rarity = rarity };

            for (int slot = 1; slot <= 6; slot++)
            {
                string path = $"Assets/00 Soulcast/2D/Rarity/Runes/Slot {slot}/Slot {slot} {rarityName}.png";
                Sprite sprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(path);

                if (sprite == null && !string.IsNullOrEmpty(altName))
                {
                    path = $"Assets/00 Soulcast/2D/Rarity/Runes/Slot {slot}/Slot {slot} {altName}.png";
                    sprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(path);
                }

                switch (slot)
                {
                    case 1: sprites.slot1 = sprite; break;
                    case 2: sprites.slot2 = sprite; break;
                    case 3: sprites.slot3 = sprite; break;
                    case 4: sprites.slot4 = sprite; break;
                    case 5: sprites.slot5 = sprite; break;
                    case 6: sprites.slot6 = sprite; break;
                }

                if (sprite != null)
                {
                    Debug.Log($"[RuneRarityDatabase] Loaded {rarityName} Slot {slot}: {sprite.name}");
                }
                else
                {
                    Debug.LogWarning($"[RuneRarityDatabase] Could not load sprite for {rarityName} Slot {slot}");
                }
            }

            return sprites;
        }
#endif
    }
}

using System;
using UnityEngine;
using Soulcast.Combat.Data;

namespace Soulcast.Arena.UI.Data
{
    [Serializable]
    public class ArenaMonsterUiData
    {
        [SerializeField] private string internalId;
        [SerializeField] private string displayName;
        [SerializeField] private string element;
        [SerializeField] private int rarityStars;
        [SerializeField] private int level;
        [SerializeField] private int evolutionStage;
        [SerializeField] private Sprite portrait;
        [SerializeField] private MonsterData monsterData;
        [SerializeField] private Sprite elementIcon;

        public ArenaMonsterUiData()
        {
        }

        public ArenaMonsterUiData(string internalId, string displayName, string element, int rarityStars, int level, Sprite portrait = null)
            : this(internalId, displayName, element, rarityStars, level, 0, portrait, null)
        {
        }

        public ArenaMonsterUiData(string internalId, string displayName, string element, int rarityStars, int level, int evolutionStage, Sprite portrait = null, MonsterData monsterData = null, Sprite elementIcon = null)
        {
            this.internalId = internalId;
            this.displayName = displayName;
            this.element = element;
            this.rarityStars = rarityStars;
            this.level = level;
            this.evolutionStage = evolutionStage;
            this.portrait = portrait;
            this.monsterData = monsterData;
            this.elementIcon = elementIcon != null ? elementIcon : monsterData?.Element?.Icon;
        }

        public string InternalId
        {
            get => internalId;
            set => internalId = value;
        }

        public string DisplayName
        {
            get => displayName;
            set => displayName = value;
        }

        public string Element
        {
            get => element;
            set => element = value;
        }

        public int RarityStars
        {
            get => rarityStars;
            set => rarityStars = value;
        }

        public int Level
        {
            get => level;
            set => level = value;
        }

        public int EvolutionStage
        {
            get => evolutionStage;
            set => evolutionStage = value;
        }

        public Sprite Portrait
        {
            get => portrait;
            set => portrait = value;
        }

        public MonsterData MonsterData
        {
            get => monsterData;
            set => monsterData = value;
        }

        public Sprite ElementIcon
        {
            get => elementIcon != null ? elementIcon : monsterData?.Element?.Icon;
            set => elementIcon = value;
        }
    }
}

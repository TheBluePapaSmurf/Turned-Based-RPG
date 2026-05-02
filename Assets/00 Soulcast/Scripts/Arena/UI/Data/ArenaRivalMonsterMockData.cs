using System;
using UnityEngine;
using Soulcast.Combat.Data;

namespace Soulcast.Arena.UI.Data
{
    [Serializable]
    public class ArenaRivalMonsterMockData
    {
        [Tooltip("Sleep hier de MonsterData ScriptableObject in. Naam, ID, element en portrait komen hieruit.")]
        [SerializeField] private MonsterData monsterData;

        [Tooltip("Fallback ID als MonsterData nog niet is ingevuld.")]
        [SerializeField] private string fallbackInternalId;

        [Tooltip("Fallback naam als MonsterData nog niet is ingevuld.")]
        [SerializeField] private string fallbackDisplayName;

        [Tooltip("Fallback element als MonsterData nog niet is ingevuld.")]
        [SerializeField] private string fallbackElement = "Unknown";

        [Min(1)]
        [SerializeField] private int level = 1;

        [Range(1, 6)]
        [SerializeField] private int stars = 1;

        [Min(0)]
        [SerializeField] private int evolutionStage;

        public ArenaRivalMonsterMockData()
        {
        }

        public ArenaRivalMonsterMockData(string fallbackInternalId, string fallbackDisplayName, string fallbackElement, int level, int stars, int evolutionStage)
        {
            this.fallbackInternalId = fallbackInternalId;
            this.fallbackDisplayName = fallbackDisplayName;
            this.fallbackElement = fallbackElement;
            this.level = level;
            this.stars = stars;
            this.evolutionStage = evolutionStage;
        }

        public ArenaMonsterUiData ToUiData(int slotIndex)
        {
            int clampedEvolutionStage = GetClampedEvolutionStage();
            Sprite portrait = monsterData != null
                ? monsterData.GetPortraitForStage(clampedEvolutionStage)
                : null;

            return new ArenaMonsterUiData(
                GetInternalId(slotIndex),
                GetDisplayName(),
                GetElementName(),
                Mathf.Clamp(stars, 1, 6),
                Mathf.Max(1, level),
                clampedEvolutionStage,
                portrait,
                monsterData);
        }

        private int GetClampedEvolutionStage()
        {
            if (monsterData == null)
                return Mathf.Max(0, evolutionStage);

            return Mathf.Clamp(evolutionStage, 0, monsterData.MaxEvolutionStages);
        }

        private string GetInternalId(int slotIndex)
        {
            if (monsterData != null && !string.IsNullOrWhiteSpace(monsterData.MonsterId))
                return monsterData.MonsterId;

            if (!string.IsNullOrWhiteSpace(fallbackInternalId))
                return fallbackInternalId;

            return $"MOCK_RIVAL_MONSTER_{slotIndex}";
        }

        private string GetDisplayName()
        {
            if (monsterData != null && !string.IsNullOrWhiteSpace(monsterData.MonsterName))
                return monsterData.MonsterName;

            if (!string.IsNullOrWhiteSpace(fallbackDisplayName))
                return fallbackDisplayName;

            return "Unknown Monster";
        }

        private string GetElementName()
        {
            if (monsterData != null && monsterData.Element != null)
                return monsterData.Element.ElementName;

            return string.IsNullOrWhiteSpace(fallbackElement) ? "Unknown" : fallbackElement;
        }
    }
}

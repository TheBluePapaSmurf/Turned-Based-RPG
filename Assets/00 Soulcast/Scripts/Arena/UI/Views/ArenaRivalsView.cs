using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Soulcast.Arena.UI.Data;

namespace Soulcast.Arena.UI
{
    public class ArenaRivalsView : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Image backgroundPanel;
        [SerializeField] private Transform cardsContainer;
        [SerializeField] private ArenaRivalTeamCardView cardPrefab;
        [SerializeField] private ArenaTeamSelectionView teamSelectionView;
        [SerializeField] private TextMeshProUGUI emptyStateText;

        [Header("Mock Data")]
        [SerializeField] private bool useMockData = true;
        [SerializeField] private List<ArenaRivalTeamMockData> mockTeams = new List<ArenaRivalTeamMockData>();

        [Header("Style")]
        [SerializeField] private Color backgroundColor = new Color(0.071f, 0.043f, 0.180f, 1f);
        [SerializeField] private Color textColor = new Color(0.878f, 0.878f, 0.984f, 1f);

        [Header("Masking")]
        [SerializeField] private bool useRectMaskForScrollViewport = true;

        private readonly List<ArenaRivalTeamCardView> spawnedCards = new List<ArenaRivalTeamCardView>();
        private readonly List<ArenaRivalTeamUiData> currentTeams = new List<ArenaRivalTeamUiData>();

        private void Awake()
        {
            NormalizeScrollViewportMask();
            EnsureMockTeams();
            ApplyStyle();
        }

        private void OnEnable()
        {
            if (useMockData)
            {
                // TODO: Replace mock data with ArenaService.GetAvailableNpcTeams() or EnemyTeamManager output.
                SetTeams(BuildMockTeamUiData());
            }
            else
            {
                RenderTeams();
            }
        }

        public void SetTeams(IEnumerable<ArenaRivalTeamUiData> teams)
        {
            currentTeams.Clear();

            if (teams != null)
                currentTeams.AddRange(teams);

            RenderTeams();
        }

        private void RenderTeams()
        {
            ClearCards();

            bool hasTeams = currentTeams.Count > 0;
            if (emptyStateText != null)
            {
                emptyStateText.gameObject.SetActive(!hasTeams);
                emptyStateText.text = "No rivals available.";
                emptyStateText.color = textColor;
            }

            if (!hasTeams)
                return;

            if (cardsContainer == null || cardPrefab == null)
            {
                Debug.LogWarning("[ArenaRivalsView] Cards container or card prefab is not assigned.");
                return;
            }

            foreach (ArenaRivalTeamUiData team in currentTeams)
            {
                ArenaRivalTeamCardView card = Instantiate(cardPrefab, cardsContainer);
                card.Bind(team, HandleBattleClicked);
                spawnedCards.Add(card);
            }
        }

        private void HandleBattleClicked(ArenaRivalTeamUiData team)
        {
            if (teamSelectionView == null)
            {
                Debug.LogWarning("[ArenaRivalsView] Team selection view is not assigned.");
                return;
            }

            teamSelectionView.Open(team);
        }

        private void ClearCards()
        {
            for (int i = spawnedCards.Count - 1; i >= 0; i--)
            {
                if (spawnedCards[i] != null)
                    Destroy(spawnedCards[i].gameObject);
            }

            spawnedCards.Clear();
        }

        private void NormalizeScrollViewportMask()
        {
            if (!useRectMaskForScrollViewport || cardsContainer == null || cardsContainer.parent == null)
                return;

            GameObject viewportObject = cardsContainer.parent.gameObject;

            Mask stencilMask = viewportObject.GetComponent<Mask>();
            if (stencilMask != null)
            {
                stencilMask.enabled = false;
                Destroy(stencilMask);
            }

            if (viewportObject.GetComponent<RectMask2D>() == null)
                viewportObject.AddComponent<RectMask2D>();
        }

        private void EnsureMockTeams()
        {
            if (mockTeams.Count > 0)
                return;

            mockTeams.Add(CreateMockTeam(
                "arena_mock_bronze_wardens",
                "Bronze Wardens",
                "Bronze I",
                4200,
                false,
                new List<ArenaRivalMonsterMockData>
                {
                    new ArenaRivalMonsterMockData("mock_ember_imp", "Ember Imp", "Fire", 20, 3, 0),
                    new ArenaRivalMonsterMockData("mock_tide_wisp", "Tide Wisp", "Water", 19, 3, 0),
                    new ArenaRivalMonsterMockData("mock_stone_guard", "Stone Guard", "Earth", 22, 4, 1),
                    new ArenaRivalMonsterMockData("mock_gale_lancer", "Gale Lancer", "Wind", 21, 3, 0)
                }));

            mockTeams.Add(CreateMockTeam(
                "arena_mock_silver_shades",
                "Silver Shades",
                "Silver I",
                6800,
                false,
                new List<ArenaRivalMonsterMockData>
                {
                    new ArenaRivalMonsterMockData("mock_moonstalker", "Moonstalker", "Dark", 28, 4, 1),
                    new ArenaRivalMonsterMockData("mock_sun_adept", "Sun Adept", "Light", 27, 4, 1),
                    new ArenaRivalMonsterMockData("mock_frost_templar", "Frost Templar", "Water", 29, 4, 1),
                    new ArenaRivalMonsterMockData("mock_cinder_mage", "Cinder Mage", "Fire", 28, 4, 1)
                }));

            mockTeams.Add(CreateMockTeam(
                "arena_mock_gold_champion",
                "Gold Champion",
                "Gold I",
                9300,
                true,
                new List<ArenaRivalMonsterMockData>
                {
                    new ArenaRivalMonsterMockData("mock_void_knight", "Void Knight", "Dark", 35, 5, 2),
                    new ArenaRivalMonsterMockData("mock_aurora_priest", "Aurora Priest", "Light", 34, 5, 2),
                    new ArenaRivalMonsterMockData("mock_inferno_drake", "Inferno Drake", "Fire", 35, 5, 2),
                    new ArenaRivalMonsterMockData("mock_glacier_sage", "Glacier Sage", "Water", 35, 5, 2)
                }));
        }

        private List<ArenaRivalTeamUiData> BuildMockTeamUiData()
        {
            List<ArenaRivalTeamUiData> teams = new List<ArenaRivalTeamUiData>();

            foreach (ArenaRivalTeamMockData mockTeam in mockTeams)
            {
                if (mockTeam == null)
                    continue;

                teams.Add(mockTeam.ToUiData());
            }

            return teams;
        }

        private static ArenaRivalTeamMockData CreateMockTeam(
            string teamInternalId,
            string teamName,
            string rankTier,
            int teamPower,
            bool isBossTeam,
            List<ArenaRivalMonsterMockData> monsters)
        {
            return new ArenaRivalTeamMockData(teamInternalId, teamName, rankTier, teamPower, isBossTeam, monsters);
        }

        private void ApplyStyle()
        {
            if (backgroundPanel != null)
                backgroundPanel.color = backgroundColor;
        }

        private void OnValidate()
        {
            ApplyStyle();
        }
    }
}

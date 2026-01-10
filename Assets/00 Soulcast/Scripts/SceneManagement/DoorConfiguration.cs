using UnityEngine;

namespace Soulcast.SceneManagement
{
    [CreateAssetMenu(fileName = "New Door Configuration", menuName = "Soul Casters/Scene Management/Door Configuration")]
    public class DoorConfiguration : ScriptableObject
    {
        [Header("Door Identity")]
        [SerializeField] private string doorName;
        [TextArea(2, 4)]
        [SerializeField] private string description;

        [Header("Destination")]
        [SerializeField] private SceneReference targetScene;
        [SerializeField] private SpawnPointLabel targetSpawnLabel = SpawnPointLabel.A;

        [Header("Audio")]
        [SerializeField] private AudioClip transitionSound;

        public string DoorName => doorName;
        public SceneReference TargetScene => targetScene;
        public SpawnPointLabel TargetSpawnLabel => targetSpawnLabel;
        public AudioClip TransitionSound => transitionSound;

        private void OnValidate()
        {
            if (string.IsNullOrWhiteSpace(doorName))
            {
                doorName = name;
            }

            if (targetScene != null && !targetScene.IsValid)
            {
                Debug.LogWarning($"Door '{doorName}' has an invalid scene reference!", this);
            }
        }
    }
}

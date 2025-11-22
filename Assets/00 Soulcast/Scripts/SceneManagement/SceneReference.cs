using UnityEngine;

namespace Soulcast.SceneManagement
{
    [System.Serializable]
    public class SceneReference
    {
#if UNITY_EDITOR
        [SerializeField] private UnityEditor.SceneAsset sceneAsset;
#endif

        [SerializeField] private string scenePath;

        public string SceneName
        {
            get
            {
                if (string.IsNullOrEmpty(scenePath))
                    return string.Empty;

                int lastSlash = scenePath.LastIndexOf('/');
                if (lastSlash == -1)
                    return scenePath.Replace(".unity", "");

                string nameWithExtension = scenePath.Substring(lastSlash + 1);
                return nameWithExtension.Replace(".unity", "");
            }
        }

        public string ScenePath => scenePath;

        public bool IsValid => !string.IsNullOrEmpty(scenePath);

        public static implicit operator string(SceneReference sceneReference)
        {
            return sceneReference?.SceneName ?? string.Empty;
        }
    }
}

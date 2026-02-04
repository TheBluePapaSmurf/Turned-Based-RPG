using UnityEngine;

namespace Soulcast.Core
{
    public class UniqueIdentifier : MonoBehaviour
    {
        [SerializeField] private string uniqueId = "";
        
        public string UniqueId => uniqueId;
        
        private void OnValidate()
        {
            if (string.IsNullOrEmpty(uniqueId))
            {
                uniqueId = System.Guid.NewGuid().ToString();
            }
        }
        
#if UNITY_EDITOR
        private void Reset()
        {
            uniqueId = System.Guid.NewGuid().ToString();
        }
#endif
    }
}

using System.Collections.Generic;
using UnityEngine;

namespace Soulcast.Combat.Data
{
    [CreateAssetMenu(fileName = "ElementDatabase", menuName = "Soul Casters/Database/Element Database")]
    public class ElementDatabase : ScriptableObject
    {
        [SerializeField] private List<ElementData> elements = new List<ElementData>();
        
        public ElementData GetElementById(string elementId)
        {
            if (string.IsNullOrEmpty(elementId))
                return null;
                
            return elements.Find(e => e.ElementId == elementId);
        }
        
        public IReadOnlyList<ElementData> GetAllElements()
        {
            return elements.AsReadOnly();
        }
    }
}

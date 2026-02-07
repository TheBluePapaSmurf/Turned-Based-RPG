using System;
using System.Collections.Generic;
using UnityEngine;

namespace Soulcast.Tutorial
{
    [Serializable]
    public class TutorialProgressData
    {
        public string currentStepId = "";
        public List<string> completedSteps = new List<string>();
        public bool isCompleted;
        
        public int runesEquipped;
        public int enemiesDefeated;
        public Dictionary<string, int> itemsCollected = new Dictionary<string, int>();
        public Dictionary<string, string> customFlags = new Dictionary<string, string>();
    }
}

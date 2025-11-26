using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace Soulcast.MonsterSystem
{
    [CreateAssetMenu(fileName = "Player Combat Profile", menuName = "Monster System/Player Combat Profile")]
    public class PlayerCombatProfile : CombatEntityData
    {
        private const int DEFAULT_MAX_ACTION_SLOTS = 4;
        private const int DEFAULT_STARTING_LEVEL = 1;

        [Header("Player Customization")]
        [Tooltip("Current selected element - can be changed by player")]
        public ElementType currentElement = ElementType.Light;

        [Tooltip("Current selected role - can be changed by player")]
        public MonsterRole currentRole = MonsterRole.Balanced;

        [Header("Dynamic Action Slots")]
        [Tooltip("Actions player has unlocked and equipped")]
        public List<MonsterAction> equippedActions = new List<MonsterAction>();

        [Tooltip("Maximum number of actions player can equip")]
        public int maxActionSlots = DEFAULT_MAX_ACTION_SLOTS;

        [Header("Player Progression")]
        public int currentLevel = DEFAULT_STARTING_LEVEL;
        public int maxLevel = 60;
        public int currentExperience = 0;
        public int baseExperienceRequired = 100;
        public float experienceGrowthRate = 1.5f;

        [Header("Unlocked Content")]
        [Tooltip("All actions the player has discovered in the open world")]
        public List<MonsterAction> unlockedActions = new List<MonsterAction>();

        [Tooltip("Elements the player has unlocked")]
        public List<ElementType> unlockedElements = new List<ElementType> { ElementType.Light };

        [Tooltip("Roles the player has unlocked")]
        public List<MonsterRole> unlockedRoles = new List<MonsterRole> { MonsterRole.Balanced };

        public override List<MonsterAction> GetAvailableActions()
        {
            return new List<MonsterAction>(equippedActions);
        }

        public override ElementType GetCurrentElement() => currentElement;

        public override MonsterRole GetCurrentRole() => currentRole;

        public override MonsterStats GetStats(int level = 1)
        {
            MonsterStats baseStats = new MonsterStats(this, currentLevel, 1);
            return ApplyRoleBonusesToStats(baseStats, currentRole);
        }

        public bool CanEquipAction(MonsterAction action)
        {
            if (action == null)
            {
                Debug.LogWarning("Cannot equip null action");
                return false;
            }

            return unlockedActions.Contains(action) &&
                   equippedActions.Count < maxActionSlots &&
                   !equippedActions.Contains(action);
        }

        public bool EquipAction(MonsterAction action)
        {
            if (CanEquipAction(action))
            {
                equippedActions.Add(action);
                Debug.Log($"Equipped {action.actionName}");
                return true;
            }

            Debug.LogWarning($"Cannot equip {action?.actionName ?? "null action"}");
            return false;
        }

        public bool UnequipAction(MonsterAction action)
        {
            if (action != null && equippedActions.Contains(action))
            {
                equippedActions.Remove(action);
                Debug.Log($"Unequipped {action.actionName}");
                return true;
            }

            Debug.LogWarning($"Cannot unequip {action?.actionName ?? "null action"}");
            return false;
        }

        public bool UnlockAction(MonsterAction action)
        {
            if (action == null)
            {
                Debug.LogWarning("Cannot unlock null action");
                return false;
            }

            if (!unlockedActions.Contains(action))
            {
                unlockedActions.Add(action);
                Debug.Log($"🎉 Unlocked new action: {action.actionName}");
                return true;
            }

            Debug.Log($"Action {action.actionName} already unlocked");
            return false;
        }

        public bool SwitchElement(ElementType newElement)
        {
            if (unlockedElements.Contains(newElement))
            {
                currentElement = newElement;
                Debug.Log($"Switched to {newElement} element");
                return true;
            }

            Debug.LogWarning($"Element {newElement} is not unlocked");
            return false;
        }

        public bool SwitchRole(MonsterRole newRole)
        {
            if (unlockedRoles.Contains(newRole))
            {
                currentRole = newRole;
                Debug.Log($"Switched to {newRole} role");
                return true;
            }

            Debug.LogWarning($"Role {newRole} is not unlocked");
            return false;
        }

        public bool UnlockElement(ElementType element)
        {
            if (!unlockedElements.Contains(element))
            {
                unlockedElements.Add(element);
                Debug.Log($"🎉 Unlocked {element} element");
                return true;
            }

            return false;
        }

        public bool UnlockRole(MonsterRole role)
        {
            if (!unlockedRoles.Contains(role))
            {
                unlockedRoles.Add(role);
                Debug.Log($"🎉 Unlocked {role} role");
                return true;
            }

            return false;
        }

        public int GetExperienceRequiredForLevel(int level)
        {
            return Mathf.RoundToInt(baseExperienceRequired * Mathf.Pow(experienceGrowthRate, level - 1));
        }

        public bool AddExperience(int amount)
        {
            currentExperience += amount;
            bool leveledUp = false;

            while (currentExperience >= GetExperienceRequiredForLevel(currentLevel) && currentLevel < maxLevel)
            {
                currentExperience -= GetExperienceRequiredForLevel(currentLevel);
                currentLevel++;
                leveledUp = true;
                Debug.Log($"🎉 Level Up! Now level {currentLevel}");
            }

            return leveledUp;
        }

        [ContextMenu("Reset Player Progress")]
        public void ResetProgress()
        {
            currentLevel = DEFAULT_STARTING_LEVEL;
            currentExperience = 0;
            currentElement = ElementType.Light;
            currentRole = MonsterRole.Balanced;
            equippedActions.Clear();
            unlockedActions.Clear();
            unlockedElements = new List<ElementType> { ElementType.Light };
            unlockedRoles = new List<MonsterRole> { MonsterRole.Balanced };
            Debug.Log("Player progress reset to defaults");
        }
    }
}

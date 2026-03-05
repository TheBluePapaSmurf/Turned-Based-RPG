using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Soulcast.Puzzles
{
    /// <summary>
    /// Tracks multiple OreCartControllers and fires OnPuzzleCompleted when every cart has reached its goal.
    /// Attach to any GameObject in the OreCartPuzzle hierarchy.
    /// </summary>
    public class OreCartPuzzleManager : MonoBehaviour
    {
        [Header("Carts")]
        [Tooltip("All ore carts that must reach their goal to complete the puzzle.")]
        [SerializeField] private OreCartController[] carts;

        [Header("Events")]
        [SerializeField] private UnityEvent onPuzzleCompleted;
        [SerializeField] private UnityEvent onPuzzleReset;

        private readonly HashSet<OreCartController> cartsAtGoal = new HashSet<OreCartController>();
        private bool isPuzzleCompleted;

        /// <summary>Fired once when all carts have reached their goal.</summary>
        public event System.Action PuzzleCompleted;

        private void OnEnable()
        {
            foreach (OreCartController cart in carts)
            {
                if (cart == null) continue;
                cart.GoalReached += () => HandleCartGoalReached(cart);
                cart.GoalLeft += () => HandleCartGoalLeft(cart);
            }
        }

        private void OnDisable()
        {
            foreach (OreCartController cart in carts)
            {
                if (cart == null) continue;
                cart.GoalReached -= () => HandleCartGoalReached(cart);
                cart.GoalLeft -= () => HandleCartGoalLeft(cart);
            }
        }

        /// <summary>Called when a cart arrives at its goal position.</summary>
        private void HandleCartGoalReached(OreCartController cart)
        {
            cartsAtGoal.Add(cart);
            CheckPuzzleCompletion();
        }

        /// <summary>Called when a cart leaves its goal position.</summary>
        private void HandleCartGoalLeft(OreCartController cart)
        {
            cartsAtGoal.Remove(cart);

            if (isPuzzleCompleted)
            {
                isPuzzleCompleted = false;
                onPuzzleReset?.Invoke();
            }
        }

        /// <summary>Checks whether all registered carts are at their goal and completes the puzzle if so.</summary>
        private void CheckPuzzleCompletion()
        {
            if (isPuzzleCompleted) return;

            foreach (OreCartController cart in carts)
            {
                if (cart == null) continue;
                if (!cartsAtGoal.Contains(cart)) return;
            }

            isPuzzleCompleted = true;
            onPuzzleCompleted?.Invoke();
            PuzzleCompleted?.Invoke();
        }

        /// <summary>Resets all carts and the puzzle state.</summary>
        public void ResetPuzzle()
        {
            foreach (OreCartController cart in carts)
            {
                if (cart != null)
                    cart.ResetCart();
            }

            cartsAtGoal.Clear();
            isPuzzleCompleted = false;
            onPuzzleReset?.Invoke();
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (carts == null) return;

            int atGoal = cartsAtGoal.Count;
            int total = 0;

            foreach (OreCartController cart in carts)
            {
                if (cart != null) total++;
            }

            UnityEditor.Handles.Label(
                transform.position + Vector3.up * 1.5f,
                $"Puzzle: {atGoal}/{total} carts at goal"
            );
        }
#endif
    }
}

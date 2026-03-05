using System;
using UnityEngine;

namespace Soulcast.Puzzles
{
    /// <summary>
    /// Defines a single track path for the ore cart.
    /// Each track has a name and an ordered array of waypoints.
    /// </summary>
    [Serializable]
    public class TrackConfiguration
    {
        [Tooltip("Display name for this track (used in debug logs and editor gizmos).")]
        public string trackName;

        [Tooltip("Ordered waypoints for this track. Mark individual waypoints as 'Is Curve' to smooth corners.")]
        public WaypointSettings[] waypoints;
    }
}

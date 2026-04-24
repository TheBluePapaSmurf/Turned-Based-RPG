using System;
using UnityEngine;

namespace Soulcast.Dungeon.Data
{
    [CreateAssetMenu(fileName = "NewDungeonTileSet", menuName = "Soulcast/Dungeon/Tile Set")]
    public class DungeonTileSet : ScriptableObject
    {
        [Header("Floor Tiles")]
        public GameObject[] floorTiles;

        [Header("Wall Tiles")]
        public GameObject[] wallTiles;

        [Header("Inner Corner Tiles (concave, 1 wall neighbor)")]
        public GameObject innerCornerTile;

        [Header("Outer Corner Tiles (convex, 2 wall neighbors at 90 deg)")]
        public GameObject[] outerCornerTiles;

        [Header("Three-Way Corner Tiles (3 wall neighbors)")]
        public GameObject[] threeWayCornerTiles;

        [Header("Pillar Tiles")]
        public GameObject[] pillarTiles;

        [Header("Cave Wall (dead-end / fully enclosed)")]
        public GameObject caveWallTile;

        [Header("Raised Tiles")]
        public GameObject raisedFloorTile;
        public GameObject raisedWallTile;
        public GameObject raisedStairsTile;
        public GameObject raisedRampTile;

        [Header("Drop Tiles")]
        public GameObject dropFloorTile;
        public GameObject dropWallTile;
        public GameObject dropRampTile;

        [Header("Pit Tiles")]
        public GameObject pitFloorTile;
        public GameObject pitWallTile;

        [Header("Decoration Prefabs (Plops)")]
        public GameObject[] decorationPrefabs;
        [Range(0f, 1f)]
        public float decorationDensity = 0.15f;

        [Header("Lighting Prefabs")]
        public GameObject[] lightPrefabs;
        [Range(0f, 1f)]
        public float lightDensity = 0.1f;

        [Header("Wall Facing Direction")]
        [Tooltip("When enabled, walls are rotated 180 degrees so they face outward instead of inward.")]
        public bool reverseWallFacing = false;

        [Header("Scale Overrides")]
        public TileScaleOverride floorScale = new TileScaleOverride();
        public TileScaleOverride wallScale = new TileScaleOverride();
        public TileScaleOverride cornerScale = new TileScaleOverride();
        public TileScaleOverride pillarScale = new TileScaleOverride();
        public TileScaleOverride raisedScale = new TileScaleOverride();
        public TileScaleOverride dropScale = new TileScaleOverride();
        public TileScaleOverride pitScale = new TileScaleOverride();
        public TileScaleOverride decorationScale = new TileScaleOverride();
        public TileScaleOverride lightScale = new TileScaleOverride();

        /// <summary>
        /// Returns a random floor tile from the available options.
        /// </summary>
        public GameObject GetRandomFloorTile()
        {
            if (floorTiles == null || floorTiles.Length == 0)
                return null;

            return floorTiles[UnityEngine.Random.Range(0, floorTiles.Length)];
        }

        /// <summary>
        /// Returns a random wall tile variant.
        /// </summary>
        public GameObject GetRandomWallTile()
        {
            if (wallTiles == null || wallTiles.Length == 0)
                return null;

            return wallTiles[UnityEngine.Random.Range(0, wallTiles.Length)];
        }

        /// <summary>
        /// Returns a random outer corner tile variant.
        /// </summary>
        public GameObject GetRandomOuterCornerTile()
        {
            if (outerCornerTiles == null || outerCornerTiles.Length == 0)
                return null;

            return outerCornerTiles[UnityEngine.Random.Range(0, outerCornerTiles.Length)];
        }

        /// <summary>
        /// Returns a random three-way corner tile variant.
        /// </summary>
        public GameObject GetRandomThreeWayCornerTile()
        {
            if (threeWayCornerTiles == null || threeWayCornerTiles.Length == 0)
                return null;

            return threeWayCornerTiles[UnityEngine.Random.Range(0, threeWayCornerTiles.Length)];
        }

        /// <summary>
        /// Returns a random pillar tile variant.
        /// </summary>
        public GameObject GetRandomPillarTile()
        {
            if (pillarTiles == null || pillarTiles.Length == 0)
                return null;

            return pillarTiles[UnityEngine.Random.Range(0, pillarTiles.Length)];
        }

        /// <summary>
        /// Returns a random decoration prefab, or null if none assigned.
        /// </summary>
        public GameObject GetRandomDecoration()
        {
            if (decorationPrefabs == null || decorationPrefabs.Length == 0)
                return null;

            return decorationPrefabs[UnityEngine.Random.Range(0, decorationPrefabs.Length)];
        }

        /// <summary>
        /// Returns a random light prefab, or null if none assigned.
        /// </summary>
        public GameObject GetRandomLight()
        {
            if (lightPrefabs == null || lightPrefabs.Length == 0)
                return null;

            return lightPrefabs[UnityEngine.Random.Range(0, lightPrefabs.Length)];
        }

        /// <summary>
        /// Returns the extra wall rotation offset when reverseWallFacing is enabled (180 degrees).
        /// </summary>
        public float GetWallFacingOffset()
        {
            return reverseWallFacing ? 180f : 0f;
        }
    }

    [Serializable]
    public class TileScaleOverride
    {
        [Tooltip("When enabled, the custom scale below is applied to instantiated tiles of this category.")]
        public bool overrideScale = false;
        public Vector3 scale = Vector3.one;
    }
}

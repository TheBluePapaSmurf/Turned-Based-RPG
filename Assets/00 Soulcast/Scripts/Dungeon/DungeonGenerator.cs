using UnityEngine;
using Soulcast.Dungeon.Data;

namespace Soulcast.Dungeon
{
    public class DungeonGenerator : MonoBehaviour
    {
        [Header("Configuration")]
        public DungeonConfig dungeonConfig;

        [Header("Output")]
        public Transform dungeonRoot;

        // Bitmask constants for neighbor directions
        private const int NORTH = 1;  // +Z
        private const int EAST = 2;   // +X
        private const int SOUTH = 4;  // -Z
        private const int WEST = 8;   // -X

        /// <summary>
        /// Generates the dungeon based on the assigned config. Clears any existing dungeon first.
        /// </summary>
        public void GenerateDungeon()
        {
            if (dungeonConfig == null)
            {
                Debug.LogWarning("[DungeonGenerator] DungeonConfig is not assigned.");
                return;
            }

            if (dungeonConfig.tileSet == null)
            {
                Debug.LogWarning("[DungeonGenerator] TileSet is not assigned on the DungeonConfig.");
                return;
            }

            ClearDungeon();
            EnsureDungeonRoot();
            InitializeSeed();

            dungeonConfig.InitializeFloors();

            for (int floorIndex = 0; floorIndex < dungeonConfig.floors.Length; floorIndex++)
            {
                GenerateFloor(floorIndex);
            }

            Debug.Log($"[DungeonGenerator] Dungeon generated with {dungeonConfig.floors.Length} floor(s).");
        }

        /// <summary>
        /// Destroys all generated dungeon objects.
        /// </summary>
        public void ClearDungeon()
        {
            if (dungeonRoot == null)
                return;

            // Destroy children in reverse for safety
            for (int i = dungeonRoot.childCount - 1; i >= 0; i--)
            {
                GameObject child = dungeonRoot.GetChild(i).gameObject;
                if (Application.isPlaying)
                {
                    Destroy(child);
                }
                else
                {
                    DestroyImmediate(child);
                }
            }

            Debug.Log("[DungeonGenerator] Dungeon cleared.");
        }

        /// <summary>
        /// Creates the dungeon root transform if not assigned.
        /// </summary>
        private void EnsureDungeonRoot()
        {
            if (dungeonRoot != null)
                return;

            GameObject rootObject = new GameObject("DungeonRoot");
            rootObject.transform.SetParent(transform);
            rootObject.transform.localPosition = Vector3.zero;
            dungeonRoot = rootObject.transform;

#if UNITY_EDITOR
            UnityEditor.Undo.RegisterCreatedObjectUndo(rootObject, "Create Dungeon Root");
#endif
        }

        /// <summary>
        /// Initializes the random seed for reproducible generation.
        /// </summary>
        private void InitializeSeed()
        {
            int activeSeed = dungeonConfig.seed;
            if (activeSeed == 0)
            {
                activeSeed = System.Environment.TickCount;
                Debug.Log($"[DungeonGenerator] Using random seed: {activeSeed}");
            }
            Random.InitState(activeSeed);
        }

        /// <summary>
        /// Generates all tiles for a single floor.
        /// </summary>
        private void GenerateFloor(int floorIndex)
        {
            DungeonFloorData floorData = dungeonConfig.floors[floorIndex];
            DungeonTileSet tileSet = dungeonConfig.tileSet;
            float cellSize = dungeonConfig.cellSize;
            float verticalOffset = floorIndex * dungeonConfig.floorHeight;

            GameObject floorParent = new GameObject(floorData.floorName ?? $"Floor_{floorIndex}");
            floorParent.transform.SetParent(dungeonRoot);
            floorParent.transform.localPosition = new Vector3(0f, verticalOffset, 0f);

#if UNITY_EDITOR
            UnityEditor.Undo.RegisterCreatedObjectUndo(floorParent, "Create Floor");
#endif

            for (int y = 0; y < dungeonConfig.gridHeight; y++)
            {
                for (int x = 0; x < dungeonConfig.gridWidth; x++)
                {
                    DungeonGridCell cell = dungeonConfig.GetCell(floorIndex, x, y);
                    if (cell == null || !cell.IsOccupied())
                        continue;

                    Vector3 worldPosition = new Vector3(x * cellSize, 0f, y * cellSize);

                    // Place floor tile
                    PlaceFloorTile(tileSet, cell, worldPosition, floorParent.transform);

                    // Analyze neighbors and place wall/corner tiles
                    int wallMask = CalculateWallBitmask(floorIndex, x, y);
                    PlaceWallTiles(tileSet, wallMask, worldPosition, floorParent.transform);

                    // Place elevation tiles
                    PlaceElevationTiles(tileSet, cell, worldPosition, floorParent.transform);

                    // Place decorations
                    if (dungeonConfig.generateDecorations && cell.hasDecoration)
                    {
                        PlaceDecoration(tileSet, worldPosition, floorParent.transform);
                    }
                    else if (dungeonConfig.generateDecorations && Random.value < tileSet.decorationDensity)
                    {
                        PlaceDecoration(tileSet, worldPosition, floorParent.transform);
                    }

                    // Place lights
                    if (dungeonConfig.generateLighting && Random.value < tileSet.lightDensity)
                    {
                        PlaceLight(tileSet, worldPosition, floorParent.transform);
                    }
                }
            }

            // Place fixed props from room templates
            PlaceRoomTemplateProps(floorIndex, floorParent.transform, cellSize);
        }

        /// <summary>
        /// Places the appropriate floor tile at the given position.
        /// </summary>
        private void PlaceFloorTile(DungeonTileSet tileSet, DungeonGridCell cell, Vector3 position, Transform parent)
        {
            GameObject prefab;
            TileScaleOverride scaleOverride = tileSet.floorScale;

            // Select floor tile based on elevation
            if (cell.elevationLevel > 0 && tileSet.raisedFloorTile != null)
            {
                prefab = tileSet.raisedFloorTile;
                scaleOverride = tileSet.raisedScale;
            }
            else if (cell.elevationLevel < 0 && tileSet.pitFloorTile != null)
            {
                prefab = tileSet.pitFloorTile;
                scaleOverride = tileSet.pitScale;
            }
            else
            {
                prefab = tileSet.GetRandomFloorTile();
            }

            InstantiateTile(prefab, position, Quaternion.identity, parent, "Floor", scaleOverride);
        }

        /// <summary>
        /// Calculates a bitmask representing which cardinal neighbors are empty (walls needed).
        /// Bit 0=North, 1=East, 2=South, 3=West.
        /// </summary>
        private int CalculateWallBitmask(int floorIndex, int x, int y)
        {
            int mask = 0;

            // North (+Z)
            if (!IsCellOccupied(floorIndex, x, y + 1))
                mask |= NORTH;

            // East (+X)
            if (!IsCellOccupied(floorIndex, x + 1, y))
                mask |= EAST;

            // South (-Z)
            if (!IsCellOccupied(floorIndex, x, y - 1))
                mask |= SOUTH;

            // West (-X)
            if (!IsCellOccupied(floorIndex, x - 1, y))
                mask |= WEST;

            return mask;
        }

        /// <summary>
        /// Returns whether a cell at the given coordinates is occupied.
        /// </summary>
        private bool IsCellOccupied(int floorIndex, int x, int y)
        {
            if (x < 0 || x >= dungeonConfig.gridWidth || y < 0 || y >= dungeonConfig.gridHeight)
                return false;

            DungeonGridCell cell = dungeonConfig.GetCell(floorIndex, x, y);
            return cell != null && cell.IsOccupied();
        }

        /// <summary>
        /// Places wall and corner tiles based on the neighbor bitmask.
        /// </summary>
        private void PlaceWallTiles(DungeonTileSet tileSet, int wallMask, Vector3 position, Transform parent)
        {
            if (wallMask == 0)
                return; // Fully surrounded by floor - no walls needed

            int wallCount = CountBits(wallMask);

            switch (wallCount)
            {
                case 1:
                    // Single wall - place a wall tile with proper rotation
                    PlaceSingleWall(tileSet, wallMask, position, parent);
                    break;
                case 2:
                    // Two walls - check if adjacent (outer corner) or opposite (two walls)
                    PlaceDoubleWall(tileSet, wallMask, position, parent);
                    break;
                case 3:
                    // Three walls - three-way corner
                    PlaceThreeWayWall(tileSet, wallMask, position, parent);
                    break;
                case 4:
                    // Fully enclosed - cave wall or pillar
                    PlaceFullyEnclosedWall(tileSet, position, parent);
                    break;
            }
        }

        /// <summary>
        /// Places a single wall tile facing the empty neighbor direction, respecting wall facing reversal.
        /// </summary>
        private void PlaceSingleWall(DungeonTileSet tileSet, int wallMask, Vector3 position, Transform parent)
        {
            float yRotation = GetSingleWallRotation(wallMask) + tileSet.GetWallFacingOffset();
            Quaternion rotation = Quaternion.Euler(0f, yRotation, 0f);
            GameObject prefab = tileSet.GetRandomWallTile();
            InstantiateTile(prefab, position, rotation, parent, "Wall", tileSet.wallScale);
        }

        /// <summary>
        /// Places wall tiles for two adjacent or opposite empty neighbors, respecting wall facing reversal.
        /// </summary>
        private void PlaceDoubleWall(DungeonTileSet tileSet, int wallMask, Vector3 position, Transform parent)
        {
            // Check if the two walls are adjacent (outer corner) or opposite (corridor walls)
            bool isAdjacentPair = (wallMask == (NORTH | EAST)) ||
                                  (wallMask == (EAST | SOUTH)) ||
                                  (wallMask == (SOUTH | WEST)) ||
                                  (wallMask == (WEST | NORTH));

            if (isAdjacentPair)
            {
                // Outer corner tile
                float yRotation = GetOuterCornerRotation(wallMask) + tileSet.GetWallFacingOffset();
                Quaternion rotation = Quaternion.Euler(0f, yRotation, 0f);
                GameObject prefab = tileSet.GetRandomOuterCornerTile();
                InstantiateTile(prefab, position, rotation, parent, "OuterCorner", tileSet.cornerScale);
            }
            else
            {
                // Two opposite walls - place two individual wall tiles
                if ((wallMask & NORTH) != 0)
                {
                    PlaceSingleWall(tileSet, NORTH, position, parent);
                }
                if ((wallMask & SOUTH) != 0)
                {
                    PlaceSingleWall(tileSet, SOUTH, position, parent);
                }
                if ((wallMask & EAST) != 0)
                {
                    PlaceSingleWall(tileSet, EAST, position, parent);
                }
                if ((wallMask & WEST) != 0)
                {
                    PlaceSingleWall(tileSet, WEST, position, parent);
                }
            }
        }

        /// <summary>
        /// Places a three-way corner tile, respecting wall facing reversal.
        /// </summary>
        private void PlaceThreeWayWall(DungeonTileSet tileSet, int wallMask, Vector3 position, Transform parent)
        {
            float yRotation = GetThreeWayCornerRotation(wallMask) + tileSet.GetWallFacingOffset();
            Quaternion rotation = Quaternion.Euler(0f, yRotation, 0f);
            GameObject prefab = tileSet.GetRandomThreeWayCornerTile();
            InstantiateTile(prefab, position, rotation, parent, "ThreeWayCorner", tileSet.cornerScale);
        }

        /// <summary>
        /// Places a cave wall tile (fully enclosed cell).
        /// </summary>
        private void PlaceFullyEnclosedWall(DungeonTileSet tileSet, Vector3 position, Transform parent)
        {
            GameObject prefab = tileSet.caveWallTile;
            TileScaleOverride scaleOverride = tileSet.wallScale;
            if (prefab == null)
            {
                prefab = tileSet.GetRandomPillarTile();
                scaleOverride = tileSet.pillarScale;
            }
            InstantiateTile(prefab, position, Quaternion.identity, parent, "CaveWall", scaleOverride);
        }

        /// <summary>
        /// Places elevation-specific tiles (raised walls, drop ramps, stairs).
        /// </summary>
        private void PlaceElevationTiles(DungeonTileSet tileSet, DungeonGridCell cell, Vector3 position, Transform parent)
        {
            if (cell.cellType == CellType.Stairs)
            {
                GameObject stairsPrefab = tileSet.raisedStairsTile;
                if (stairsPrefab != null)
                {
                    Quaternion rotation = Quaternion.Euler(0f, cell.rotation, 0f);
                    InstantiateTile(stairsPrefab, position, rotation, parent, "Stairs", tileSet.raisedScale);
                }
            }
        }

        /// <summary>
        /// Places a random decoration at the given position with slight offset.
        /// </summary>
        private void PlaceDecoration(DungeonTileSet tileSet, Vector3 position, Transform parent)
        {
            GameObject prefab = tileSet.GetRandomDecoration();
            if (prefab == null)
                return;

            // Offset decoration randomly within the cell
            float halfCell = dungeonConfig.cellSize * 0.4f;
            Vector3 offset = new Vector3(
                Random.Range(-halfCell, halfCell),
                0f,
                Random.Range(-halfCell, halfCell)
            );

            Quaternion randomRotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            InstantiateTile(prefab, position + offset, randomRotation, parent, "Decoration", tileSet.decorationScale);
        }

        /// <summary>
        /// Places a random light at the given position.
        /// </summary>
        private void PlaceLight(DungeonTileSet tileSet, Vector3 position, Transform parent)
        {
            GameObject prefab = tileSet.GetRandomLight();
            if (prefab == null)
                return;

            InstantiateTile(prefab, position, Quaternion.identity, parent, "Light", tileSet.lightScale);
        }

        /// <summary>
        /// Places fixed props defined in room templates for a given floor.
        /// </summary>
        private void PlaceRoomTemplateProps(int floorIndex, Transform floorParent, float cellSize)
        {
            if (dungeonConfig.requiredRooms == null)
                return;

            // Room template prop placement requires scanning the grid for template cells
            // and matching them to their originating template.
            // For now, fixed props are placed when a room template is stamped via the editor.
        }

        /// <summary>
        /// Instantiates a tile prefab at the given position under the parent transform, applying optional scale override.
        /// </summary>
        private void InstantiateTile(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent, string label, TileScaleOverride scaleOverride = null)
        {
            if (prefab == null)
                return;

            GameObject instance;

#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                instance = (GameObject)UnityEditor.PrefabUtility.InstantiatePrefab(prefab, parent);
                if (instance != null)
                {
                    instance.transform.localPosition = position;
                    instance.transform.localRotation = rotation;
                    ApplyScaleOverride(instance, scaleOverride);
                    instance.isStatic = true;
                    UnityEditor.Undo.RegisterCreatedObjectUndo(instance, $"Place {label}");
                }
                return;
            }
#endif

            instance = Instantiate(prefab, parent);
            instance.transform.localPosition = position;
            instance.transform.localRotation = rotation;
            ApplyScaleOverride(instance, scaleOverride);
            instance.isStatic = true;
        }

        /// <summary>
        /// Applies a scale override to a tile instance if enabled.
        /// </summary>
        private void ApplyScaleOverride(GameObject instance, TileScaleOverride scaleOverride)
        {
            if (scaleOverride != null && scaleOverride.overrideScale)
            {
                instance.transform.localScale = scaleOverride.scale;
            }
        }

        /// <summary>
        /// Returns the Y-axis rotation for a single wall direction.
        /// </summary>
        private float GetSingleWallRotation(int wallMask)
        {
            return wallMask switch
            {
                NORTH => 0f,
                EAST => 90f,
                SOUTH => 180f,
                WEST => 270f,
                _ => 0f
            };
        }

        /// <summary>
        /// Returns the Y-axis rotation for an outer corner (two adjacent walls).
        /// </summary>
        private float GetOuterCornerRotation(int wallMask)
        {
            if (wallMask == (NORTH | EAST)) return 0f;
            if (wallMask == (EAST | SOUTH)) return 90f;
            if (wallMask == (SOUTH | WEST)) return 180f;
            if (wallMask == (WEST | NORTH)) return 270f;
            return 0f;
        }

        /// <summary>
        /// Returns the Y-axis rotation for a three-way corner.
        /// The rotation is based on which single direction is NOT a wall (the open side).
        /// </summary>
        private float GetThreeWayCornerRotation(int wallMask)
        {
            // The open direction determines the rotation
            int openDirection = ~wallMask & 0xF;
            return openDirection switch
            {
                SOUTH => 0f,    // Open to south, walls N/E/W
                WEST => 90f,    // Open to west, walls N/E/S
                NORTH => 180f,  // Open to north, walls E/S/W
                EAST => 270f,   // Open to east, walls N/S/W
                _ => 0f
            };
        }

        /// <summary>
        /// Counts the number of set bits in an integer.
        /// </summary>
        private int CountBits(int value)
        {
            int count = 0;
            while (value != 0)
            {
                count += value & 1;
                value >>= 1;
            }
            return count;
        }
    }
}

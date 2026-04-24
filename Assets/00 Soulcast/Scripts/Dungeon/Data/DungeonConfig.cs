using System;
using UnityEngine;

namespace Soulcast.Dungeon.Data
{
    [CreateAssetMenu(fileName = "NewDungeonConfig", menuName = "Soulcast/Dungeon/Dungeon Config")]
    public class DungeonConfig : ScriptableObject
    {
        [Header("Grid Dimensions")]
        public int gridWidth = 10;
        public int gridHeight = 10;
        public float cellSize = 6f;

        [Header("Multi-Floor")]
        public int numberOfFloors = 1;
        public float floorHeight = 6f;

        [Header("Theme")]
        public DungeonTileSet tileSet;

        [Header("Room Templates")]
        public DungeonRoomTemplate[] requiredRooms;
        public DungeonRoomTemplate[] optionalRooms;

        [Header("Generation")]
        public int seed = 0;
        public bool generateDecorations = true;
        public bool generateLighting = true;

        [Header("Grid Data (per floor)")]
        public DungeonFloorData[] floors;

        /// <summary>
        /// Initializes floor data arrays to match numberOfFloors and grid dimensions.
        /// </summary>
        public void InitializeFloors()
        {
            // If the floor count has changed, we create a new array.
            if (floors == null || floors.Length != numberOfFloors)
            {
                DungeonFloorData[] newFloors = new DungeonFloorData[numberOfFloors];
                for (int i = 0; i < numberOfFloors; i++)
                {
                    if (floors != null && i < floors.Length && floors[i] != null)
                    {
                        newFloors[i] = floors[i];
                    }
                    else
                    {
                        newFloors[i] = new DungeonFloorData
                        {
                            floorName = $"Floor {i + 1}",
                            width = gridWidth,
                            height = gridHeight,
                            cells = new DungeonGridCell[gridWidth * gridHeight]
                        };

                        for (int cellIndex = 0; cellIndex < newFloors[i].cells.Length; cellIndex++)
                        {
                            newFloors[i].cells[cellIndex] = new DungeonGridCell();
                        }
                    }
                }
                floors = newFloors;
            }

            // In either case, check if the current width/height match the configuration
            // and perform a smart 2D resize if they don't.
            for (int i = 0; i < floors.Length; i++)
            {
                EnsureFloorCellCount(floors[i]);
            }
        }

        /// <summary>
        /// Resizes a floor's cell array while preserving the 2D layout at the original (x,y) coordinates.
        /// </summary>
        private void EnsureFloorCellCount(DungeonFloorData floorData)
        {
            int requiredCount = gridWidth * gridHeight;
            
            // If dimensions haven't changed, we're done.
            if (floorData.width == gridWidth && floorData.height == gridHeight && floorData.cells != null && floorData.cells.Length == requiredCount)
                return;

            DungeonGridCell[] newCells = new DungeonGridCell[requiredCount];
            for (int i = 0; i < requiredCount; i++)
                newCells[i] = new DungeonGridCell();

            // Perform a 2D copy from old grid to new grid to keep tiles locked to (x,y)
            if (floorData.cells != null && floorData.cells.Length > 0)
            {
                int oldWidth = floorData.width;
                int oldHeight = floorData.height;

                // Handle cases where width/height might have been 0 (first initialization)
                if (oldWidth <= 0) oldWidth = gridWidth;
                if (oldHeight <= 0) oldHeight = gridHeight;

                int copyWidth = Mathf.Min(oldWidth, gridWidth);
                int copyHeight = Mathf.Min(oldHeight, gridHeight);

                for (int y = 0; y < copyHeight; y++)
                {
                    for (int x = 0; x < copyWidth; x++)
                    {
                        int oldIndex = y * oldWidth + x;
                        int newIndex = y * gridWidth + x;

                        if (oldIndex < floorData.cells.Length)
                            newCells[newIndex] = floorData.cells[oldIndex];
                    }
                }
            }

            floorData.cells = newCells;
            floorData.width = gridWidth;
            floorData.height = gridHeight;
        }

        /// <summary>
        /// Gets the cell at grid coordinates on a specific floor.
        /// </summary>
        public DungeonGridCell GetCell(int floorIndex, int x, int y)
        {
            if (floors == null || floorIndex < 0 || floorIndex >= floors.Length)
                return null;

            int index = y * gridWidth + x;
            DungeonFloorData floorData = floors[floorIndex];
            if (floorData.cells == null || index < 0 || index >= floorData.cells.Length)
                return null;

            return floorData.cells[index];
        }

        /// <summary>
        /// Sets the cell type at grid coordinates on a specific floor.
        /// </summary>
        public void SetCellType(int floorIndex, int x, int y, CellType cellType)
        {
            DungeonGridCell cell = GetCell(floorIndex, x, y);
            if (cell != null)
            {
                cell.cellType = cellType;
            }
        }
    }

    [Serializable]
    public class DungeonFloorData
    {
        public string floorName;
        public int width;  // Stored width for this data
        public int height; // Stored height for this data
        public DungeonGridCell[] cells;
    }
}

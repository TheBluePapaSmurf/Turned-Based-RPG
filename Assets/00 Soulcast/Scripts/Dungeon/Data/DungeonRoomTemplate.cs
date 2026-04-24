using UnityEngine;

namespace Soulcast.Dungeon.Data
{
    public enum RoomType
    {
        Normal,
        BossRoom,
        TreasureRoom,
        Entrance,
        Exit,
        Corridor
    }

    [CreateAssetMenu(fileName = "NewRoomTemplate", menuName = "Soulcast/Dungeon/Room Template")]
    public class DungeonRoomTemplate : ScriptableObject
    {
        public RoomType roomType;
        public int width = 3;
        public int height = 3;
        public bool[] cellData;

        [Header("Optional Overrides")]
        public DungeonTileSet tileSetOverride;
        public GameObject[] fixedProps;
        public Vector2Int[] fixedPropPositions;

        /// <summary>
        /// Returns whether the cell at (x, y) is occupied.
        /// </summary>
        public bool GetCell(int x, int y)
        {
            if (x < 0 || x >= width || y < 0 || y >= height)
                return false;

            int index = y * width + x;
            if (cellData == null || index >= cellData.Length)
                return false;

            return cellData[index];
        }

        /// <summary>
        /// Sets the cell at (x, y).
        /// </summary>
        public void SetCell(int x, int y, bool value)
        {
            if (x < 0 || x >= width || y < 0 || y >= height)
                return;

            EnsureCellDataSize();

            int index = y * width + x;
            cellData[index] = value;
        }

        /// <summary>
        /// Ensures the cellData array matches width * height.
        /// </summary>
        public void EnsureCellDataSize()
        {
            int requiredSize = width * height;
            if (cellData == null || cellData.Length != requiredSize)
            {
                bool[] newData = new bool[requiredSize];
                if (cellData != null)
                {
                    int copyLength = Mathf.Min(cellData.Length, requiredSize);
                    System.Array.Copy(cellData, newData, copyLength);
                }
                cellData = newData;
            }
        }

        /// <summary>
        /// Returns the CellType associated with this room template's RoomType.
        /// </summary>
        public CellType GetCellType()
        {
            return roomType switch
            {
                RoomType.BossRoom => CellType.BossRoom,
                RoomType.TreasureRoom => CellType.TreasureRoom,
                RoomType.Entrance => CellType.Entrance,
                RoomType.Exit => CellType.Exit,
                RoomType.Corridor => CellType.Corridor,
                _ => CellType.Floor
            };
        }
    }
}

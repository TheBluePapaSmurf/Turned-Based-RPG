using System;

namespace Soulcast.Dungeon.Data
{
    public enum CellType
    {
        Empty,
        Floor,
        Entrance,
        Exit,
        BossRoom,
        TreasureRoom,
        Corridor,
        Stairs
    }

    [Serializable]
    public class DungeonGridCell
    {
        public CellType cellType = CellType.Empty;
        public int rotation;
        public bool hasDecoration;
        public int elevationLevel;

        /// <summary>
        /// Returns whether this cell is any walkable type (not empty).
        /// </summary>
        public bool IsOccupied()
        {
            return cellType != CellType.Empty;
        }
    }
}

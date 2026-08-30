using UnityEngine;

namespace HippoLib.CommandPattern
{
    public class GridBoard
    {
        private readonly CellType[,] _cells;

        public int Width { get; }
        public int Height { get; }

        public GridBoard(int width, int height, CellType[] flatCells)
        {
            Width = width;
            Height = height;
            _cells = new CellType[width, height];

            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                    _cells[x, y] = flatCells[y * width + x];
        }

        public bool IsWalkable(Vector2Int pos)
        {
            if (!IsInBounds(pos)) return false;
            return _cells[pos.x, pos.y] != CellType.Wall;
        }

        public bool IsTarget(Vector2Int pos)
        {
            if (!IsInBounds(pos)) return false;
            return _cells[pos.x, pos.y] == CellType.Target;
        }

        public CellType GetCell(Vector2Int pos) => _cells[pos.x, pos.y];

        private bool IsInBounds(Vector2Int pos)
            => pos.x >= 0 && pos.x < Width && pos.y >= 0 && pos.y < Height;
    }
}

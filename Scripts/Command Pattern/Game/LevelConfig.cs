using System.Collections.Generic;
using UnityEngine;

namespace HippoLib.CommandPattern
{
    [CreateAssetMenu(fileName = "LevelConfig", menuName = "CommandPattern/Level Config")]
    public class LevelConfig : ScriptableObject
    {
        public int width = 7;
        public int height = 7;

        public CellType[] cells;

        public Vector2Int playerStart;
        public List<Vector2Int> boxStarts;
        public List<Vector2Int> targets;

        public GridBoard BuildBoard() => new GridBoard(width, height, cells);
    }
}

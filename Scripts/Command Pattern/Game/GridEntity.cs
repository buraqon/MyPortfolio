using UnityEngine;

namespace HippoLib.CommandPattern
{
    public class GridEntity : MonoBehaviour
    {
        [SerializeField] private float cellSize = 2f;

        public Vector2Int Position { get; private set; }

        public void Place(Vector2Int gridPos)
        {
            Position = gridPos;
            transform.position = GridToWorld(gridPos);
        }

        public void MoveTo(Vector2Int newPos)
        {
            Position = newPos;
            transform.position = GridToWorld(newPos);
        }

        private Vector3 GridToWorld(Vector2Int gridPos) => new(gridPos.x * cellSize, 0f, gridPos.y * cellSize);
    }

    public class EntityMove
    {
        private GridEntity entity;
        private Vector2Int from;
        private Vector2Int to;

        public EntityMove(GridEntity entity, Vector2Int from, Vector2Int to)
        {
            this.entity = entity;
            this.from = from;
            this.to = to;
        }

        public void Execute()
        {
            entity.MoveTo(to);
        }

        public void Undo()
        {
            entity.MoveTo(from);
        }

        public Vector2Int GetDirection()
        {
            return to - from;
        }
    }
}
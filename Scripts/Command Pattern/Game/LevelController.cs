using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace HippoLib.CommandPattern
{
    public class LevelController : MonoBehaviour
    {
        [Header("Level Data")]
        [SerializeField] private LevelConfig levelConfig;

        [Header("Prefabs")]
        [SerializeField] private GameObject floorPrefab;
        [SerializeField] private GameObject wallPrefab;
        [SerializeField] private GameObject targetPrefab;
        [SerializeField] private GameObject playerPrefab;
        [SerializeField] private GameObject boxPrefab;

        [Header("Settings")]
        [SerializeField] private float cellSize = 2f;

        public event Action OnWin;

        private GridBoard _board;
        private GridEntity _player;
        private readonly List<GridEntity> _boxes = new();
        private bool _isInitialized;

        [Inject]
        public void Construct(LevelConfig config)
        {
            levelConfig = config;
        }

        private void Start()
        {
            InitializeLevel();
        }

        public void InitializeLevel()
        {
            if (_isInitialized || levelConfig == null) return;
            _isInitialized = true;

            _board = levelConfig.BuildBoard();
            SpawnTiles();
            SpawnEntities();
        }

        public MoveCommand TryGetMoveCommand(Vector2Int direction)
        {
            if (_player == null || _board == null) return null;

            var playerTo = _player.Position + direction;

            if (!_board.IsWalkable(playerTo))
                return null;

            var playerMove = new EntityMove(_player, _player.Position, playerTo);

            var box = GetBoxAt(playerTo);
            if (box != null)
            {
                var boxTo = playerTo + direction;
                if (!_board.IsWalkable(boxTo) || GetBoxAt(boxTo) != null)
                    return null;

                var boxMove = new EntityMove(box, box.Position, boxTo);

                return new MoveCommand(this, playerMove, boxMove);
            }

            return new MoveCommand(this, playerMove, null);
        }

        public void CheckWin()
        {
            if (_board == null) return;

            foreach (var box in _boxes)
                if (!_board.IsTarget(box.Position))
                    return;

            OnWin?.Invoke();
        }

        public GridEntity GetBoxAt(Vector2Int pos)
        {
            foreach (var box in _boxes)
                if (box.Position == pos)
                    return box;
            return null;
        }

        private void SpawnTiles()
        {
            for (int y = 0; y < _board.Height; y++)
            {
                for (int x = 0; x < _board.Width; x++)
                {
                    var pos = new Vector2Int(x, y);
                    var worldPos = new Vector3(x * cellSize, 0f, y * cellSize);
                    var cell = _board.GetCell(pos);

                    if (cell == CellType.Wall)
                    {
                        Instantiate(wallPrefab, worldPos, Quaternion.identity, transform);
                    }
                    else
                    {
                        Instantiate(floorPrefab, worldPos, Quaternion.identity, transform);
                        if (cell == CellType.Target)
                            Instantiate(targetPrefab, worldPos, Quaternion.identity, transform);
                    }
                }
            }
        }

        private void SpawnEntities()
        {
            var playerGO = Instantiate(playerPrefab, Vector3.zero, Quaternion.identity, transform);
            _player = playerGO.GetComponent<GridEntity>();
            _player.Place(levelConfig.playerStart);

            foreach (var boxStart in levelConfig.boxStarts)
            {
                var boxGO = Instantiate(boxPrefab, Vector3.zero, Quaternion.identity, transform);
                var box = boxGO.GetComponent<GridEntity>();
                box.Place(boxStart);
                _boxes.Add(box);
            }
        }
    }
}
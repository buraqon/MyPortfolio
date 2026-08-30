using UnityEngine;

namespace HippoLib.CommandPattern
{
    public class MoveCommand : ICommand
    {
        private readonly LevelController _controller;

        private readonly EntityMove _playerMove;
        private readonly EntityMove _boxMove;

        public Vector2Int Direction { get; }
        public bool IsPush => _boxMove != null;

        public MoveCommand(LevelController controller, EntityMove playerMove, EntityMove boxMove)
        {
            _controller = controller;
            _playerMove = playerMove;
            _boxMove = boxMove;
            Direction = _playerMove.GetDirection(); 
        }

        public void Execute()
        {
            _playerMove.Execute();
            _boxMove?.Execute();
            _controller.CheckWin();
        }

        public void Undo()
        {
            _playerMove.Undo();
            _boxMove?.Undo();
        }
    }
}
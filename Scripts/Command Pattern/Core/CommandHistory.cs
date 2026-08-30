using System.Collections.Generic;

namespace HippoLib.CommandPattern
{
    public class CommandHistory
    {
        private readonly Stack<ICommand> _undoStack = new();
        private readonly Stack<ICommand> _redoStack = new();

        public int UndoCount => _undoStack.Count;
        public int RedoCount => _redoStack.Count;

        public void Push(ICommand command)
        {
            _undoStack.Push(command);
            _redoStack.Clear();
        }

        public bool TryUndo()
        {
            if (_undoStack.Count == 0) return false;
            var cmd = _undoStack.Pop();
            cmd.Undo();
            _redoStack.Push(cmd);
            return true;
        }

        public bool TryRedo()
        {
            if (_redoStack.Count == 0) return false;
            var cmd = _redoStack.Pop();
            cmd.Execute();
            _undoStack.Push(cmd);
            return true;
        }

        public IEnumerable<ICommand> UndoSnapshot() => _undoStack;
    }
}

using System;
using UnityEngine;

namespace HippoLib.CommandPattern
{
    public class CommandInvoker : MonoBehaviour
    {
        private readonly CommandHistory _history = new();

        public event Action OnHistoryChanged;

        public int MoveCount => _history.UndoCount;
        public int RedoCount => _history.RedoCount;

        public void Execute(ICommand command)
        {
            command.Execute();
            _history.Push(command);
            OnHistoryChanged?.Invoke();
        }

        public void Undo()
        {
            if (_history.TryUndo())
                OnHistoryChanged?.Invoke();
        }

        public void Redo()
        {
            if (_history.TryRedo())
                OnHistoryChanged?.Invoke();
        }

        public System.Collections.Generic.IEnumerable<ICommand> GetHistorySnapshot()
            => _history.UndoSnapshot();
    }
}

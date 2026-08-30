using UnityEngine;
using HippoLib.Runtime.Util;
using Zenject;

namespace HippoLib.CommandPattern
{
    public class InputHandler : MonoBehaviour
    {
        [SerializeField] private LevelController levelController;
        [SerializeField] private CommandInvoker invoker;

        [Inject]
        public void Construct(LevelController controller, CommandInvoker commandInvoker)
        {
            levelController = controller;
            invoker = commandInvoker;
        }

        private void Update()
        {
            if (levelController == null || invoker == null) return;

            if (InputWrapper.GetKeyDown(KeyCode.W) || InputWrapper.GetKeyDown(KeyCode.UpArrow))
                TryExecute(Vector2Int.up);
            else if (InputWrapper.GetKeyDown(KeyCode.S) || InputWrapper.GetKeyDown(KeyCode.DownArrow))
                TryExecute(Vector2Int.down);
            else if (InputWrapper.GetKeyDown(KeyCode.A) || InputWrapper.GetKeyDown(KeyCode.LeftArrow))
                TryExecute(Vector2Int.left);
            else if (InputWrapper.GetKeyDown(KeyCode.D) || InputWrapper.GetKeyDown(KeyCode.RightArrow))
                TryExecute(Vector2Int.right);
            else if (InputWrapper.GetKeyDown(KeyCode.Z))
                invoker.Undo();
            else if (InputWrapper.GetKeyDown(KeyCode.Y) || (InputWrapper.GetKey(KeyCode.LeftShift) && InputWrapper.GetKeyDown(KeyCode.Z)))
                invoker.Redo();
        }

        private void TryExecute(Vector2Int direction)
        {
            var command = levelController.TryGetMoveCommand(direction);
            if (command != null)
                invoker.Execute(command);
        }
    }
}

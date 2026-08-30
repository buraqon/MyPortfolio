using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using Zenject;

namespace HippoLib.CommandPattern
{
    [RequireComponent(typeof(UIDocument))]
    public class HistoryView : MonoBehaviour
    {
        [SerializeField] private CommandInvoker invoker;

        private UIDocument _uiDocument;
        private VisualElement _historyContainer;
        private Label _emptyLabel;

        [Inject]
        public void Construct(CommandInvoker commandInvoker)
        {
            invoker = commandInvoker;
            SubscribeEvents();
            RefreshHistory();
        }

        private void Awake()
        {
            _uiDocument = GetComponent<UIDocument>();
            InitVisualElements();
        }

        private void Start()
        {
            SubscribeEvents();
            RefreshHistory();
        }

        private void OnDestroy()
        {
            UnsubscribeEvents();
        }

        private void InitVisualElements()
        {
            if (_uiDocument == null) return;
            var root = _uiDocument.rootVisualElement;
            if (root == null) return;

            _historyContainer = root.Q<VisualElement>("history-container");
            _emptyLabel = root.Q<Label>("history-empty-label");
        }

        private void SubscribeEvents()
        {
            if (invoker != null)
            {
                invoker.OnHistoryChanged -= RefreshHistory;
                invoker.OnHistoryChanged += RefreshHistory;
            }
        }

        private void UnsubscribeEvents()
        {
            if (invoker != null)
                invoker.OnHistoryChanged -= RefreshHistory;
        }

        private void RefreshHistory()
        {
            if (_historyContainer == null || invoker == null) return;

            _historyContainer.Clear();

            var commands = new List<ICommand>(invoker.GetHistorySnapshot());
            bool isEmpty = commands.Count == 0;

            if (_emptyLabel != null)
                _emptyLabel.style.display = isEmpty ? DisplayStyle.Flex : DisplayStyle.None;

            if (isEmpty) return;

            for (int i = 0; i < commands.Count; i++)
            {
                var cmd = commands[i];
                int moveIndex = commands.Count - i;

                var item = new VisualElement();
                item.AddToClassList("history-item");
                if (i == 0) item.AddToClassList("history-item-latest");

                var label = new Label(FormatCommand(cmd));
                label.AddToClassList("history-item-label");

                var indexLabel = new Label($"#{moveIndex}");
                indexLabel.AddToClassList("history-item-index");

                item.Add(label);
                item.Add(indexLabel);

                _historyContainer.Add(item);
            }
        }

        private string FormatCommand(ICommand command)
        {
            if (command is MoveCommand move)
            {
                string arrow = GetArrow(move.Direction);
                string action = move.IsPush ? "Push" : "Move";
                return $"{arrow} {action}";
            }

            return command.GetType().Name;
        }

        private string GetArrow(Vector2Int dir)
        {
            if (dir == Vector2Int.up) return "↑";
            if (dir == Vector2Int.down) return "↓";
            if (dir == Vector2Int.left) return "←";
            if (dir == Vector2Int.right) return "→";
            return "•";
        }
    }
}

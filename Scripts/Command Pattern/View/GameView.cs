using UnityEngine;
using UnityEngine.UIElements;
using Zenject;

namespace HippoLib.CommandPattern
{
    [RequireComponent(typeof(UIDocument))]
    public class GameView : MonoBehaviour
    {
        [SerializeField] private CommandInvoker invoker;
        [SerializeField] private LevelController levelController;

        private UIDocument _uiDocument;
        private Label _moveCountLabel;
        private Label _undoCountLabel;
        private Label _redoCountLabel;
        private Button _btnUndo;
        private Button _btnRedo;
        private VisualElement _winOverlay;
        private Label _winStatsLabel;

        [Inject]
        public void Construct(CommandInvoker commandInvoker, LevelController controller)
        {
            invoker = commandInvoker;
            levelController = controller;
            SubscribeEvents();
            RefreshHUD();
        }

        private void Awake()
        {
            _uiDocument = GetComponent<UIDocument>();
            InitVisualElements();
        }

        private void Start()
        {
            SubscribeEvents();
            RefreshHUD();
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

            _moveCountLabel = root.Q<Label>("move-count-label");
            _undoCountLabel = root.Q<Label>("undo-count-label");
            _redoCountLabel = root.Q<Label>("redo-count-label");
            _btnUndo = root.Q<Button>("btn-undo");
            _btnRedo = root.Q<Button>("btn-redo");
            _winOverlay = root.Q<VisualElement>("win-overlay");
            _winStatsLabel = root.Q<Label>("win-stats-label");

            if (_btnUndo != null) _btnUndo.clicked += OnUndoClicked;
            if (_btnRedo != null) _btnRedo.clicked += OnRedoClicked;
        }

        private void SubscribeEvents()
        {
            if (invoker != null)
            {
                invoker.OnHistoryChanged -= RefreshHUD;
                invoker.OnHistoryChanged += RefreshHUD;
            }

            if (levelController != null)
            {
                levelController.OnWin -= ShowWinOverlay;
                levelController.OnWin += ShowWinOverlay;
            }
        }

        private void UnsubscribeEvents()
        {
            if (_btnUndo != null) _btnUndo.clicked -= OnUndoClicked;
            if (_btnRedo != null) _btnRedo.clicked -= OnRedoClicked;

            if (invoker != null)
                invoker.OnHistoryChanged -= RefreshHUD;

            if (levelController != null)
                levelController.OnWin -= ShowWinOverlay;
        }

        private void OnUndoClicked() => invoker?.Undo();
        private void OnRedoClicked() => invoker?.Redo();

        private void RefreshHUD()
        {
            if (invoker == null) return;

            if (_moveCountLabel != null)
                _moveCountLabel.text = $"Moves: {invoker.MoveCount}";

            if (_undoCountLabel != null)
                _undoCountLabel.text = $"Undo: {invoker.MoveCount}";

            if (_redoCountLabel != null)
                _redoCountLabel.text = $"Redo: {invoker.RedoCount}";

            if (_btnUndo != null)
                _btnUndo.SetEnabled(invoker.MoveCount > 0);

            if (_btnRedo != null)
                _btnRedo.SetEnabled(invoker.RedoCount > 0);
        }

        private void ShowWinOverlay()
        {
            if (_winOverlay != null)
                _winOverlay.RemoveFromClassList("hidden");

            if (_winStatsLabel != null && invoker != null)
                _winStatsLabel.text = $"Puzzle solved in {invoker.MoveCount} moves!";
        }
    }
}

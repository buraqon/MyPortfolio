using System.Text;
using UnityEngine;
using UnityEngine.UIElements;
using Zenject;

namespace HippoLib.MVC
{
    [RequireComponent(typeof(UIDocument))]
    public class StockWarningView : MonoBehaviour
    {
        public int Threshold = 2;

        private ShopModel _model;
        private VisualElement _warningBox;
        private Label _warningLabel;
        private readonly StringBuilder _sb = new();

        private bool _isBound;

        [Inject]
        public void Construct(ShopModel model)
        {
            _model = model;
        }

        private void Start()
        {
            BindUI();
        }

        public void Initialize(ShopModel model)
        {
            _model = model;
            BindUI();
        }

        private void BindUI()
        {
            if (_isBound || _model == null) return;

            var doc = GetComponent<UIDocument>();
            if (doc == null || doc.rootVisualElement == null) return;

            VisualElement root = doc.rootVisualElement;
            _warningBox = root.Q<VisualElement>("stock-warning-box");
            _warningLabel = root.Q<Label>("stock-warning-label");

            _model.OnStockChanged += OnStockChanged;

            _isBound = true;

            RefreshWarning();
        }

        private void OnDestroy()
        {
            if (_model == null) return;
            _model.OnStockChanged -= OnStockChanged;
        }

        private void OnStockChanged(Item item)
        {
            RefreshWarning();
        }

        private void RefreshWarning()
        {
            _sb.Clear();
            bool hasWarning = false;

            foreach (var item in _model.Inventory)
            {
                if (item.Stock < Threshold)
                {
                    hasWarning = true;
                    _sb.AppendLine($"⚠️ Low Stock: {item.Data.Name} ({item.Stock} left)");
                }
            }

            if (_warningBox != null)
            {
                if (hasWarning)
                {
                    _warningBox.RemoveFromClassList("hidden");
                    if (_warningLabel != null) _warningLabel.text = _sb.ToString().TrimEnd();
                }
                else
                {
                    _warningBox.AddToClassList("hidden");
                }
            }
        }
    }
}

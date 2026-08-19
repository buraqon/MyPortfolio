using UnityEngine;
using UnityEngine.UIElements;
using Zenject;

namespace HippoLib.MVC
{
    [RequireComponent(typeof(UIDocument))]
    public class DailyProfitView : MonoBehaviour
    {
        private ShopModel _model;
        private Label _profitLabel;
        private int _startOfDayGold;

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

            _startOfDayGold = _model.Gold;

            VisualElement root = doc.rootVisualElement;
            _profitLabel = root.Q<Label>("profit-label");

            _model.OnGoldChanged += RefreshProfit;
            _model.OnDayChanged += ResetStartOfDayGold;

            _isBound = true;

            RefreshProfit(_model.Gold);
        }

        private void OnDestroy()
        {
            if (_model == null) return;
            _model.OnGoldChanged -= RefreshProfit;
            _model.OnDayChanged -= ResetStartOfDayGold;
        }

        private void ResetStartOfDayGold(int day)
        {
            _startOfDayGold = _model.Gold;
            RefreshProfit(_model.Gold);
        }

        private void RefreshProfit(int currentGold)
        {
            if (_profitLabel == null) return;

            int profit = currentGold - _startOfDayGold;
            string prefix = profit >= 0 ? "+" : "";
            _profitLabel.text = $"Daily Profit: {prefix}{profit}g";

            _profitLabel.RemoveFromClassList("profit-positive");
            _profitLabel.RemoveFromClassList("profit-negative");
            _profitLabel.AddToClassList(profit >= 0 ? "profit-positive" : "profit-negative");
        }
    }
}

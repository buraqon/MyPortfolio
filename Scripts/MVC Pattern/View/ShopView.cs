using UnityEngine;
using UnityEngine.UIElements;
using Zenject;

namespace HippoLib.MVC
{
    [RequireComponent(typeof(UIDocument))]
    public class ShopView : MonoBehaviour
    {
        public VisualTreeAsset ItemRowTemplate;

        private ShopModel _model;
        private Label _goldLabel;
        private Label _dayLabel;
        private VisualElement _inventoryContainer;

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
            _goldLabel = root.Q<Label>("gold-label");
            _dayLabel = root.Q<Label>("day-label");
            _inventoryContainer = root.Q<VisualElement>("inventory-container");

            _model.OnGoldChanged += RefreshGold;
            _model.OnStockChanged += OnStockChanged;
            _model.OnDayChanged += RefreshDay;

            _isBound = true;

            RefreshGold(_model.Gold);
            RefreshDay(_model.Day);
            RefreshInventory();
        }

        private void OnDestroy()
        {
            if (_model == null) return;
            _model.OnGoldChanged -= RefreshGold;
            _model.OnStockChanged -= OnStockChanged;
            _model.OnDayChanged -= RefreshDay;
        }

        private void OnStockChanged(Item item)
        {
            RefreshInventory();
        }

        private void RefreshGold(int gold)
        {
            if (_goldLabel != null) _goldLabel.text = $"Gold: {gold}g";
        }

        private void RefreshDay(int day)
        {
            if (_dayLabel != null) _dayLabel.text = $"Day {day}";
        }

        private void RefreshInventory()
        {
            if (_inventoryContainer != null && ItemRowTemplate != null)
            {
                _inventoryContainer.Clear();
                foreach (Item item in _model.Inventory)
                {
                    VisualElement row = ItemRowTemplate.Instantiate();

                    Image iconImage = row.Q<Image>("item-icon");
                    Label detailsLabel = row.Q<Label>("item-details");

                    if (iconImage != null)
                    {
                        if (item.Data != null && item.Data.Icon != null)
                        {
                            iconImage.sprite = item.Data.Icon;
                            iconImage.RemoveFromClassList("hidden");
                        }
                        else
                        {
                            iconImage.AddToClassList("hidden");
                        }
                    }

                    if (detailsLabel != null)
                    {
                        detailsLabel.text = $"{item.Data?.Name}  |  Stock: {item.Stock}  |  Price: {item.Data?.BasePrice}g";
                    }

                    _inventoryContainer.Add(row);
                }
            }
        }
    }
}

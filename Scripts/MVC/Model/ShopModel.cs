using System;
using System.Collections.Generic;

namespace HippoLib.MVC
{
    public class ShopModel
    {
        public int Gold { get; private set; }
        public int Day { get; private set; }
        public IReadOnlyList<Item> Inventory => _inventory;
        public CustomerModel CurrentCustomer { get; private set; }

        public event Action<int> OnGoldChanged;
        public event Action<Item> OnStockChanged;
        public event Action<int> OnDayChanged;
        public event Action<CustomerModel> OnCustomerArrived;
        public event Action OnCustomerLeft;
        public event Action<Item, int> OnSaleAccepted;
        public event Action OnOfferRejected;
        public event Action<CustomerMood, int> OnHaggleStarted;

        private readonly List<Item> _inventory = new();
        private readonly float _minimumPriceRatio;

        public ShopModel(int startingGold, float minimumPriceRatio)
        {
            Gold = startingGold;
            Day = 1;
            _minimumPriceRatio = minimumPriceRatio;
        }

        public void AddItem(Item item)
        {
            _inventory.Add(item);
        }

        // Returns true if the sale went through; false if validation failed.
        public bool TrySellItem(Item item, int salePrice)
        {
            int floor = (int)(item.Data.BasePrice * _minimumPriceRatio);
            if (salePrice < floor) return false;
            if (!item.HasStock) return false;

            item.TryRemoveStock(1);
            Gold += salePrice;

            OnGoldChanged?.Invoke(Gold);
            OnStockChanged?.Invoke(item);
            OnSaleAccepted?.Invoke(item, salePrice);
            return true;
        }

        public void RejectCurrentOffer()
        {
            OnOfferRejected?.Invoke();
        }

        public void StartHaggle(CustomerMood mood, int attemptIndex)
        {
            OnHaggleStarted?.Invoke(mood, attemptIndex);
        }

        // Returns true if restock went through; false if not enough gold.
        public bool TryRestockItem(Item item, int quantity, int totalCost)
        {
            if (Gold < totalCost) return false;

            Gold -= totalCost;
            item.AddStock(quantity);

            OnGoldChanged?.Invoke(Gold);
            OnStockChanged?.Invoke(item);
            return true;
        }

        public void AdvanceDay()
        {
            Day++;
            OnDayChanged?.Invoke(Day);
        }

        public void SetCurrentCustomer(CustomerModel customer)
        {
            CurrentCustomer = customer;
            OnCustomerArrived?.Invoke(customer);
        }

        public void ClearCurrentCustomer()
        {
            CurrentCustomer = null;
            OnCustomerLeft?.Invoke();
        }
    }
}

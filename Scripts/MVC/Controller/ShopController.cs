using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace HippoLib.MVC
{
    public class ShopController : MonoBehaviour
    {
        [Header("Configuration")]
        public ShopConfig Config;

        public ShopModel Model { get; private set; }

        private Queue<CustomerData> _customerQueue = new();
        private int _customersServedToday;

        [Inject]
        public void Construct(ShopModel model, ShopConfig config)
        {
            Model = model;
            Config = config;
        }

        private void Start()
        {
            StartNewDay();
        }

        private void StartNewDay()
        {
            _customersServedToday = 0;
            RefillCustomerQueue();
            SpawnNextCustomer();
        }

        private void RefillCustomerQueue()
        {
            _customerQueue.Clear();
            if (Config.CustomerRoster == null || Config.CustomerRoster.Length == 0) return;

            foreach (var customerData in Config.CustomerRoster)
            {
                if (customerData != null)
                {
                    _customerQueue.Enqueue(customerData);
                }
            }
        }

        private void SpawnNextCustomer()
        {
            if (_customersServedToday >= Config.CustomersPerDay || _customerQueue.Count == 0)
            {
                Model.ClearCurrentCustomer();
                return;
            }

            CustomerData nextData = _customerQueue.Dequeue();
            Item desiredItem = FindItemInInventory(nextData.DesiredItem);

            if (desiredItem == null)
            {
                Debug.LogWarning($"[ShopController] Customer {nextData.Name} wants {nextData.DesiredItem?.Name}, but it's not in shop inventory.");
                SpawnNextCustomer();
                return;
            }

            CustomerModel customerModel = new CustomerModel(nextData, desiredItem);
            _customersServedToday++;
            Model.SetCurrentCustomer(customerModel);
        }

        private Item FindItemInInventory(ItemData itemData)
        {
            if (itemData == null) return null;
            foreach (var item in Model.Inventory)
            {
                if (item.Data == itemData) return item;
            }
            return null;
        }

        #region Player Action Handlers (Controller Entry Points)

        public void OnAcceptPressed()
        {
            CustomerModel customer = Model.CurrentCustomer;
            if (customer == null) return;

            if (Model.TrySellItem(customer.DesiredItem, customer.CurrentOffer))
            {
                Model.ClearCurrentCustomer();
                Invoke(nameof(SpawnNextCustomer), 1.5f);
            }
        }

        public void OnCounterPressed()
        {
            CustomerModel customer = Model.CurrentCustomer;
            if (customer == null) return;

            Model.StartHaggle(customer.Mood, customer.HaggleAttemptCount);
        }

        public void OnHagglePitchLocked(HaggleMinigameResult result)
        {
            CustomerModel customer = Model.CurrentCustomer;
            if (customer == null) return;

            bool counterSucceeded = customer.TryCounterOfferWithResult(result);
            if (!counterSucceeded && customer.HasWalkedAway)
            {
                // Customer walked away — let dialog show for 3 seconds before clearing
                Invoke(nameof(ClearAndSpawnNext), 3f);
            }
        }

        public void OnRejectPressed()
        {
            CustomerModel customer = Model.CurrentCustomer;
            if (customer == null) return;

            Model.RejectCurrentOffer();
            // Let the reject dialog show for 3 seconds before clearing
            Invoke(nameof(ClearAndSpawnNext), 3f);
        }

        private void ClearAndSpawnNext()
        {
            Model.ClearCurrentCustomer();
            Invoke(nameof(SpawnNextCustomer), 0.5f);
        }

        public void OnEndDayPressed()
        {
            if (Model.CurrentCustomer != null) return;

            Model.AdvanceDay();
            StartNewDay();
        }

        #endregion
    }
}

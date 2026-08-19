using UnityEngine;
using Zenject;

namespace HippoLib.MVC
{
    public class CustomerWorldView : MonoBehaviour
    {
        [Header("Prefab References")]
        [Tooltip("The empty parent prefab instantiated when a customer arrives.")]
        public GameObject CustomerParentPrefab;

        [Tooltip("Optional spawn position/rotation in the scene. If unassigned, defaults to this GameObject.")]
        public Transform SpawnPoint;

        private ShopModel _model;
        private GameObject _currentCustomerInstance;

        [Inject]
        public void Construct(ShopModel model)
        {
            Initialize(model);
        }

        public void Initialize(ShopModel model)
        {
            _model = model;

            _model.OnCustomerArrived += OnCustomerArrived;
            _model.OnCustomerLeft += OnCustomerLeft;

            if (_model.CurrentCustomer != null)
            {
                OnCustomerArrived(_model.CurrentCustomer);
            }
        }

        private void OnDestroy()
        {
            if (_model != null)
            {
                _model.OnCustomerArrived -= OnCustomerArrived;
                _model.OnCustomerLeft -= OnCustomerLeft;
            }

            ClearCustomerInstance();
        }

        private void OnCustomerArrived(CustomerModel customer)
        {
            ClearCustomerInstance();

            if (customer == null) return;

            Transform spawn = SpawnPoint;
            if (spawn == null)
            {
                var foundSpawn = GameObject.Find("Customer Spawn Point");
                spawn = foundSpawn != null ? foundSpawn.transform : transform;
            }

            // 1. Spawn the customer parent prefab
            if (CustomerParentPrefab != null)
            {
                _currentCustomerInstance = Instantiate(CustomerParentPrefab, spawn.position, spawn.rotation, spawn);
            }
            else
            {
                _currentCustomerInstance = new GameObject($"Customer_{customer.Name}");
                _currentCustomerInstance.transform.SetPositionAndRotation(spawn.position, spawn.rotation);
                _currentCustomerInstance.transform.SetParent(spawn);
            }

            // 2. Initialize CustomerActor if present on the prefab, or attach visual directly
            CustomerActor actor = _currentCustomerInstance.GetComponent<CustomerActor>();
            if (actor != null)
            {
                actor.Initialize(customer);
            }
            else if (customer.VisualPrefab != null)
            {
                Instantiate(customer.VisualPrefab, _currentCustomerInstance.transform);
            }
        }

        private void OnCustomerLeft()
        {
            ClearCustomerInstance();
        }

        private void ClearCustomerInstance()
        {
            if (_currentCustomerInstance != null)
            {
                Destroy(_currentCustomerInstance);
                _currentCustomerInstance = null;
            }
        }
    }
}

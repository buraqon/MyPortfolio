using UnityEngine;
using UnityEngine.UIElements;
using Zenject;

namespace HippoLib.MVC
{
    [RequireComponent(typeof(UIDocument))]
    public class ResponseButtonsView : MonoBehaviour
    {
        private ShopModel _model;
        private ShopController _controller;

        private Button _acceptButton;
        private Button _counterButton;
        private Button _rejectButton;
        private Button _endDayButton;

        private bool _isBound;

        [Inject]
        public void Construct(ShopModel model, ShopController controller)
        {
            _model = model;
            _controller = controller;
        }

        private void Start()
        {
            BindUI();
        }

        public void Initialize(ShopModel model, ShopController controller)
        {
            _model = model;
            _controller = controller;
            BindUI();
        }

        private void BindUI()
        {
            if (_isBound || _model == null) return;

            var doc = GetComponent<UIDocument>();
            if (doc == null || doc.rootVisualElement == null) return;

            VisualElement root = doc.rootVisualElement;
            _acceptButton = root.Q<Button>("btn-accept");
            _counterButton = root.Q<Button>("btn-counter");
            _rejectButton = root.Q<Button>("btn-reject");
            _endDayButton = root.Q<Button>("btn-end-day");

            RegisterButtonCallbacks();

            _model.OnCustomerArrived += OnCustomerArrived;
            _model.OnCustomerLeft += OnCustomerLeft;

            _isBound = true;

            SetHaggleButtonsActive(_model.CurrentCustomer != null);
        }

        private void OnDestroy()
        {
            if (_model == null) return;
            _model.OnCustomerArrived -= OnCustomerArrived;
            _model.OnCustomerLeft -= OnCustomerLeft;
        }

        private void OnCustomerArrived(CustomerModel customer) => SetHaggleButtonsActive(true);
        private void OnCustomerLeft() => SetHaggleButtonsActive(false);

        private void RegisterButtonCallbacks()
        {
            if (_acceptButton != null && _controller != null) _acceptButton.clicked += _controller.OnAcceptPressed;
            if (_counterButton != null && _controller != null) _counterButton.clicked += _controller.OnCounterPressed;
            if (_rejectButton != null && _controller != null) _rejectButton.clicked += _controller.OnRejectPressed;
            if (_endDayButton != null && _controller != null) _endDayButton.clicked += _controller.OnEndDayPressed;
        }

        private void SetHaggleButtonsActive(bool active)
        {
            if (_acceptButton != null) _acceptButton.SetEnabled(active);
            if (_counterButton != null) _counterButton.SetEnabled(active);
            if (_rejectButton != null) _rejectButton.SetEnabled(active);
            if (_endDayButton != null) _endDayButton.SetEnabled(!active);
        }
    }
}

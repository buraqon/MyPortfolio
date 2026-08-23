using UnityEngine;
using UnityEngine.UIElements;
using Zenject;

namespace HippoLib.MVC
{
    [RequireComponent(typeof(UIDocument))]
    public class CustomerView : MonoBehaviour
    {
        private ShopModel _model;
        private CustomerModel _currentCustomer;

        private Image _portraitImage;
        private Label _nameLabel;
        private Label _moodLabel;
        private Label _dialogueLabel;
        private Label _offerLabel;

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
            _portraitImage = root.Q<Image>("customer-portrait");
            _nameLabel = root.Q<Label>("customer-name-label");
            _moodLabel = root.Q<Label>("customer-mood-label");
            _dialogueLabel = root.Q<Label>("dialogue-label");
            _offerLabel = root.Q<Label>("offer-label");

            _model.OnCustomerArrived += ShowCustomer;
            _model.OnCustomerLeft += HideCustomer;
            _model.OnSaleAccepted += OnSaleAccepted;
            _model.OnOfferRejected += OnOfferRejected;

            _isBound = true;

            if (_model.CurrentCustomer != null)
            {
                ShowCustomer(_model.CurrentCustomer);
            }
            else
            {
                HideCustomer();
            }
        }

        private void OnDestroy()
        {
            if (_model == null) return;
            _model.OnCustomerArrived -= ShowCustomer;
            _model.OnCustomerLeft -= HideCustomer;
            _model.OnSaleAccepted -= OnSaleAccepted;
            _model.OnOfferRejected -= OnOfferRejected;
            UnsubscribeFromCustomer();
        }

        private void ShowCustomer(CustomerModel customer)
        {
            UnsubscribeFromCustomer();

            _currentCustomer = customer;
            _currentCustomer.OnOfferChanged += RefreshOffer;
            _currentCustomer.OnWalkedAway += OnCustomerWalkedAway;
            _currentCustomer.OnBudgetDepleted += OnCustomerBudgetDepleted;

            if (_portraitImage != null)
            {
                if (customer.Portrait != null)
                {
                    _portraitImage.sprite = customer.Portrait;
                    _portraitImage.RemoveFromClassList("hidden");
                }
                else
                {
                    _portraitImage.AddToClassList("hidden");
                }
            }

            if (_nameLabel != null) _nameLabel.text = customer.Name;
            if (_moodLabel != null) _moodLabel.text = $"[{customer.Mood}]";
            if (_dialogueLabel != null) _dialogueLabel.text = customer.ArrivalLine;
            RefreshOffer(customer.CurrentOffer);
        }

        private void HideCustomer()
        {
            UnsubscribeFromCustomer();
            if (_portraitImage != null) _portraitImage.AddToClassList("hidden");
            if (_nameLabel != null) _nameLabel.text = "No Customer";
            if (_moodLabel != null) _moodLabel.text = "";
            if (_dialogueLabel != null) _dialogueLabel.text = "Waiting for the next customer to enter...";
            if (_offerLabel != null) _offerLabel.text = "Current Offer: --";
        }

        private void OnCustomerWalkedAway()
        {
            if (_currentCustomer != null && _dialogueLabel != null)
                _dialogueLabel.text = _currentCustomer.WalkAwayLine;
        }

        private void OnCustomerBudgetDepleted()
        {
            if (_currentCustomer != null && _dialogueLabel != null)
                _dialogueLabel.text = _currentCustomer.BudgetDepletedLine;
        }

        private void OnSaleAccepted(Item item, int price)
        {
            if (_currentCustomer != null && _dialogueLabel != null)
                _dialogueLabel.text = _currentCustomer.AcceptLine;
        }

        private void OnOfferRejected()
        {
            if (_currentCustomer != null && _dialogueLabel != null)
                _dialogueLabel.text = _currentCustomer.RejectLine;
        }

        private void RefreshOffer(int offer)
        {
            if (_offerLabel != null) _offerLabel.text = $"Current Offer: {offer}g";
        }

        private void UnsubscribeFromCustomer()
        {
            if (_currentCustomer == null) return;
            _currentCustomer.OnOfferChanged -= RefreshOffer;
            _currentCustomer.OnWalkedAway -= OnCustomerWalkedAway;
            _currentCustomer.OnBudgetDepleted -= OnCustomerBudgetDepleted;
            _currentCustomer = null;
        }
    }
}

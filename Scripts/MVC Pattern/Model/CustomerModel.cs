using System;
using UnityEngine;

namespace HippoLib.MVC
{
    public class CustomerModel
    {
        // Immutable identity — delegate directly to the source ScriptableObject
        public string Name => _data.Name;
        public Sprite Portrait => _data.Portrait;
        public GameObject VisualPrefab => _data.VisualPrefab;
        public CustomerMood Mood => _data.Mood;
        public string ArrivalLine => _data.ArrivalLine;
        public string AcceptLine => _data.AcceptLine;
        public string RejectLine => _data.RejectLine;
        public string WalkAwayLine => _data.WalkAwayLine;
        public string BudgetDepletedLine => !string.IsNullOrEmpty(_data.BudgetDepletedLine)
            ? _data.BudgetDepletedLine
            : "That's my final offer! I can't pay any higher.";

        // Runtime state — mutable, owned by this model instance
        public Item DesiredItem { get; }
        public int CurrentOffer { get; private set; }
        public bool HasWalkedAway { get; private set; }
        public int HaggleAttemptCount { get; private set; }

        public bool IsBudgetDepleted => _budgetSpent >= _data.HaggleBudget;
        public bool CanHaggle => !HasWalkedAway && !IsBudgetDepleted && !_isNegotiationLocked;

        public event Action<int> OnOfferChanged;
        public event Action OnWalkedAway;
        public event Action OnBudgetDepleted;

        private readonly CustomerData _data;
        private int _budgetSpent;
        private bool _isNegotiationLocked;

        public CustomerModel(CustomerData data, Item desiredItem)
        {
            _data = data;
            DesiredItem = desiredItem;
            CurrentOffer = data.OpeningOffer;
        }

        public bool TryCounterOfferWithResult(HaggleMinigameResult result)
        {
            HaggleAttemptCount++;

            if (result == HaggleMinigameResult.Fail)
            {
                HasWalkedAway = true;
                OnWalkedAway?.Invoke();
                return false;
            }

            if (!CanHaggle)
            {
                OnBudgetDepleted?.Invoke();
                return false;
            }

            int baseStep = Math.Max(1, _data.HaggleBudget / 4);
            int multiplier = result == HaggleMinigameResult.Perfect ? 2 : 1;
            int desiredRaise = baseStep * multiplier;
            int raise = Math.Min(desiredRaise, _data.HaggleBudget - _budgetSpent);

            if (raise <= 0)
            {
                _isNegotiationLocked = true;
                OnBudgetDepleted?.Invoke();
                return false;
            }

            CurrentOffer += raise;
            _budgetSpent += raise;

            // Landing in the Orange (Fair) zone locks further negotiations
            if (result == HaggleMinigameResult.Fair)
            {
                _isNegotiationLocked = true;
            }

            OnOfferChanged?.Invoke(CurrentOffer);

            if (!CanHaggle)
            {
                OnBudgetDepleted?.Invoke();
            }

            return true;
        }

        public bool TryCounterOffer(int playerAskingPrice)
        {
            HaggleAttemptCount++;

            if (!CanHaggle)
            {
                OnBudgetDepleted?.Invoke();
                return false;
            }

            int baseStep = Math.Max(1, _data.HaggleBudget / 4);
            int raise = Math.Min(baseStep, _data.HaggleBudget - _budgetSpent);
            if (raise <= 0)
            {
                _isNegotiationLocked = true;
                OnBudgetDepleted?.Invoke();
                return false;
            }

            CurrentOffer += raise;
            _budgetSpent += raise;
            _isNegotiationLocked = true;
            OnOfferChanged?.Invoke(CurrentOffer);

            if (!CanHaggle)
            {
                OnBudgetDepleted?.Invoke();
            }

            return true;
        }

        public bool WillAcceptPrice(int price) => CurrentOffer >= price;
    }
}

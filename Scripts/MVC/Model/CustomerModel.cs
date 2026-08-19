using System;
using UnityEngine;

namespace HippoLib.MVC
{
    public class CustomerModel
    {
        public string Name { get; }
        public Sprite Portrait { get; }
        public GameObject VisualPrefab { get; }
        public Item DesiredItem { get; }
        public CustomerMood Mood { get; }
        public int CurrentOffer { get; private set; }
        public bool HasWalkedAway { get; private set; }

        public string ArrivalLine { get; }
        public string AcceptLine { get; }
        public string RejectLine { get; }
        public string WalkAwayLine { get; }

        public event Action<int> OnOfferChanged;
        public event Action OnWalkedAway;

        private readonly int _haggleBudget;
        private int _budgetSpent;
        private int _countersRemaining;

        public CustomerModel(CustomerData data, Item desiredItem)
        {
            Name = data.Name;
            Portrait = data.Portrait;
            VisualPrefab = data.VisualPrefab;
            DesiredItem = desiredItem;
            Mood = data.Mood;
            CurrentOffer = data.OpeningOffer;
            _haggleBudget = data.HaggleBudget;
            _countersRemaining = MaxCountersForMood(data.Mood);

            ArrivalLine = data.ArrivalLine;
            AcceptLine = data.AcceptLine;
            RejectLine = data.RejectLine;
            WalkAwayLine = data.WalkAwayLine;
        }

        // Returns true if the customer raised their offer; false if they walk away.
        public bool TryCounterOffer(int playerAskingPrice)
        {
            if (_countersRemaining <= 0 || _budgetSpent >= _haggleBudget)
            {
                HasWalkedAway = true;
                OnWalkedAway?.Invoke();
                return false;
            }

            int maxCounters = Math.Max(1, MaxCountersForMood(Mood));
            int baseStep = Math.Max(1, (_haggleBudget + maxCounters - 1) / maxCounters);
            int raise = Math.Min(baseStep, _haggleBudget - _budgetSpent);
            if (raise <= 0)
            {
                HasWalkedAway = true;
                OnWalkedAway?.Invoke();
                return false;
            }

            CurrentOffer += raise;
            _budgetSpent += raise;
            _countersRemaining--;
            OnOfferChanged?.Invoke(CurrentOffer);
            return true;
        }

        public bool WillAcceptPrice(int price) => CurrentOffer >= price;

        private static int MaxCountersForMood(CustomerMood mood) => mood switch
        {
            CustomerMood.Friendly => 3,
            CustomerMood.Neutral => 2,
            CustomerMood.Impatient => 1,
            _ => 2
        };

        private static int StepRaiseForMood(CustomerMood mood) => mood switch
        {
            CustomerMood.Friendly => 8,
            CustomerMood.Neutral => 5,
            CustomerMood.Impatient => 3,
            _ => 5
        };
    }
}

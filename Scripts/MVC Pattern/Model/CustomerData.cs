using UnityEngine;

namespace HippoLib.MVC
{
    [CreateAssetMenu(fileName = "CustomerData_New", menuName = "MVC Shop/Customer Data")]
    public class CustomerData : ScriptableObject
    {
        public string Name;
        public Sprite Portrait;
        [Tooltip("3D Visual Prefab to instantiate as the visual child for this customer.")]
        public GameObject VisualPrefab;
        public ItemData DesiredItem;
        [Tooltip("The price the customer opens with — always below base price.")]
        public int OpeningOffer;
        [Tooltip("Maximum total gold the customer will add across all counter-offers.")]
        public int HaggleBudget;
        public CustomerMood Mood;
        [TextArea]
        public string ArrivalLine;
        [TextArea]
        public string AcceptLine;
        [TextArea]
        public string RejectLine;
        [TextArea]
        public string WalkAwayLine;
        [TextArea]
        public string BudgetDepletedLine;
    }
}

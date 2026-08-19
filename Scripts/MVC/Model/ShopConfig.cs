using UnityEngine;

namespace HippoLib.MVC
{
    [CreateAssetMenu(fileName = "ShopConfig", menuName = "MVC Shop/Shop Config")]
    public class ShopConfig : ScriptableObject
    {
        [Tooltip("Gold the player starts with on Day 1.")]
        public int StartingGold = 100;
        [Tooltip("Items available in the shop. Each entry seeds one runtime Item.")]
        public ItemData[] Items;
        [Tooltip("Customers that will visit each day, in order. Loops when exhausted.")]
        public CustomerData[] CustomerRoster;
        [Tooltip("How many customers visit per day.")]
        public int CustomersPerDay = 3;
        [Tooltip("Minimum sell price as a fraction of base price (0.5 = never sell below half price).")]
        [Range(0f, 1f)]
        public float MinimumPriceRatio = 0.5f;
    }
}

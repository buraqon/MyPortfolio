using UnityEngine;

namespace HippoLib.MVC
{
    [CreateAssetMenu(fileName = "ItemData_New", menuName = "MVC Shop/Item Data")]
    public class ItemData : ScriptableObject
    {
        public string Name;
        public int BasePrice;
        public int StartingStock;
        public Sprite Icon;
    }
}

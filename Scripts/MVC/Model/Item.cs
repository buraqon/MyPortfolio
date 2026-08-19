namespace HippoLib.MVC
{
    public class Item
    {
        public ItemData Data { get; }
        public int Stock { get; private set; }

        public Item(ItemData data)
        {
            Data = data;
            Stock = data.StartingStock;
        }

        public bool HasStock => Stock > 0;

        public void AddStock(int amount) => Stock += amount;

        public bool TryRemoveStock(int amount)
        {
            if (Stock < amount) return false;
            Stock -= amount;
            return true;
        }
    }
}

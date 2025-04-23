public class InventorySlotData
{
    public string ItemId { get; set; } // Храним ID предмета вместо объекта Item
    public int Amount { get; set; }

    public InventorySlotData()
    {
        ItemId = null;
        Amount = 0;
    }
}
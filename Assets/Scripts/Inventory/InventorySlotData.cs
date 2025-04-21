public class InventorySlotData
{
    public Item Item { get; set; }
    public int Amount { get; set; }

    public InventorySlotData()
    {
        Item = null;
        Amount = 0;
    }
}
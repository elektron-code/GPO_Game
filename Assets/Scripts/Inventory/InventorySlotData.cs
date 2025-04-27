public class InventorySlotData
{
    /// <summary>
    /// Возвращает и задаёт ID предмета.
    /// </summary>
    public string ItemId { get; set; }

    /// <summary>
    /// Возвращает и задаёт количество предмета.
    /// </summary>
    public int Amount { get; set; }

    /// <summary>
    /// Создаёт экземпляр класса <see cref="InventorySlotData"/>
    /// </summary>
    public InventorySlotData()
    {
        ItemId = null;
        Amount = 0;
    }
}
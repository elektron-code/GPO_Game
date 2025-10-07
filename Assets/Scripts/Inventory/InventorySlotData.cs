/// <summary>
/// Хранит информацию о предмете в слоте инвентаря.
/// </summary>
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
    /// Создаёт экземпляр класса <see cref="InventorySlotData"/>.
    /// </summary>
    public InventorySlotData()
    {
        ItemId = null;
        Amount = 0;
    }

    /// <summary>
    /// Создаёт экземпляр класса <see cref="InventorySlotData"/>.
    /// </summary>
    /// <param name="itemId">Id предмета.</param>
    /// <param name="amount">Количество предмета.</param>
    public InventorySlotData(string itemId, int amount)
    {
        ItemId = itemId;
        Amount = amount;
    }
    
    /// <summary>
    /// Создаёт копию объекта класса <see cref="InventorySlotData"/>.
    /// </summary>
    /// <param name="data"></param>
    public InventorySlotData(InventorySlotData data)
    {
        ItemId = data.ItemId;
        Amount = data.Amount;
    }


}
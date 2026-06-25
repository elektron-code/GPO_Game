using System.Collections.Generic;

/// <summary>
/// Интерфейс для управления данными инвентаря.
/// </summary>
public interface IInventory
{
    /// <summary>
    /// Возвращает список с данными в слотах инвентаря.
    /// </summary>
    List<InventorySlotData> Slots { get; }

    /// <summary>
    /// Возвращает размер инвентаря.
    /// </summary>
    int InventorySize { get; }

    /// <summary>
    /// Максимальное количество предмета в одном слоте.
    /// </summary>
    int MaxStackSize { get; }

    /// <summary>
    /// Добавляет предмет в инвентарь.
    /// </summary>
    /// <param name="itemId">Id добавляемого предмета.</param>
    /// <param name="amount">Количество добавляемого предмета.</param>
    /// <returns>true, если предмет добавлен, иначе false.</returns>
    bool AddItem(string itemId, int amount = 1);

    /// <summary>
    /// Удаляет предмет из инвентаря.
    /// </summary>
    /// <param name="itemId">Id удаляемого предмета.</param>
    /// <param name="amount">Количество удаляемого предмета.</param>
    /// <returns>true, если предмет удалён, иначе false.</returns>
    bool RemoveItem(string itemId, int amount = 1);

    /// <summary>
    /// Удаляет предмет из слота инвентаря.
    /// </summary>
    /// <param name="slotId">Индекс слота.</param>
    /// <returns>true, если предмет удалён, иначе false.</returns>
    bool RemoveItemAtSlot(int slotId);

    /// <summary>
    /// Удаляет указанное количество предмета из слота инвентаря.
    /// </summary>
    /// <param name="slotId">Индекс слота.</param>
    /// <param name="amount">Количество для удаления.</param>
    /// <returns>true, если предметы удалены, иначе false.</returns>
    bool RemoveItemAtSlot(int slotId, int amount);

    /// <summary>
    /// Полностью перемещает стопку предметов из одного слота в другой.
    /// </summary>
    /// <param name="sourceSlotIndex">Индекс исходного слота.</param>
    /// <param name="destinationSlotIndex">Индекс целевого слота.</param>
    /// <returns>true, если перемещение выполнено, иначе false.</returns>
    bool MoveItem(int sourceSlotIndex, int destinationSlotIndex);

    /// <summary>
    /// Перемещает часть стопки предметов из одного слота в другой.
    /// </summary>
    /// <param name="sourceSlotIndex">Индекс исходного слота.</param>
    /// <param name="destinationSlotIndex">Индекс целевого слота.</param>
    /// <param name="amount">Количество для перемещения.</param>
    /// <returns>true, если перемещение выполнено, иначе false.</returns>
    bool MoveItem(int sourceSlotIndex, int destinationSlotIndex, int amount);

    /// <summary>
    /// Возвращает ID предмета из слота.
    /// </summary>
    /// <param name="slotIndex">Индекс слота.</param>
    /// <returns>ID предмета или null, если слот пуст.</returns>
    string GetItemId(int slotIndex);

    /// <summary>
    /// Возвращает количество предмета в слоте.
    /// </summary>
    /// <param name="slotIndex">Индекс слота.</param>
    /// <returns>Количество предмета.</returns>
    int GetItemCount(int slotIndex);

    /// <summary>
    /// Возвращает общее количество предмета в инвентаре.
    /// </summary>
    /// <param name="itemId">ID предмета.</param>
    /// <returns>Общее количество предмета.</returns>
    int GetItemCount(string itemId);

    /// <summary>
    /// Проверяет, достаточно ли предметов в инвентаре.
    /// </summary>
    /// <param name="itemId">ID предмета.</param>
    /// <param name="amount">Необходимое количество.</param>
    /// <returns>true, если предметов достаточно, иначе false.</returns>
    bool HasEnoughItems(string itemId, int amount);
}
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Обрабатывает перетаскивание предметов между слотами инвентаря.
/// </summary>
public class InventoryDragDropHandler 
{
    private IInventory _inventory;
    private IInventoryCursor _cursor;
    private IItemCatalog _itemCatalog;
    private InventoryUIManager _uiManager;

    public static InventoryDragDropHandler Instance { get; private set; }

    public InventoryDragDropHandler(IInventory inventory, 
                                    IInventoryCursor inventoryCursor,
                                    IItemCatalog itemCatalog, 
                                    InventoryUIManager inventoryUIManager)
    {
        _inventory = inventory;
        _cursor = inventoryCursor;
        _itemCatalog = itemCatalog;
        _uiManager = inventoryUIManager;

        Instance = this;
    }
    /// <summary>
    /// Обрабатывает нажатие на слот инвентаря.
    /// </summary>
    /// <param name="slotIndex">Id нажатого слота.</param>
    /// <param name="eventData"></param>
    public void HandleSlotClick(int slotIndex, PointerEventData eventData)
    {
        bool hasCursorItem = _cursor.HasItem();
        string cursorItemId = _cursor.GetItemId();
        int cursorAmount = _cursor.GetAmount();

        string slotItemId = _inventory.GetItemId(slotIndex);
        int slotAmount = _inventory.GetItemCount(slotIndex);

        if (eventData.button == PointerEventData.InputButton.Left) // ЛКМ
        {
            if (Input.GetKey(KeyCode.LeftShift)) // Shift + ЛКМ
            {
                HandleShiftLeftClick(slotIndex, hasCursorItem, cursorItemId,
                                   cursorAmount, slotItemId, slotAmount);
            }
            else // Обычный ЛКМ
            {
                HandleLeftClick(slotIndex, hasCursorItem, cursorItemId,
                              cursorAmount, slotItemId, slotAmount);
            }
        }
        else if (eventData.button == PointerEventData.InputButton.Right) // ПКМ
        {
            if (Input.GetKey(KeyCode.LeftShift)) // Shift + ПКМ
            {
                HandleShiftRightClick(slotIndex, hasCursorItem, cursorItemId,
                                    cursorAmount, slotItemId, slotAmount);
            }
            else if (Input.GetKey(KeyCode.LeftControl)) // Ctrl + ПКМ
            {
                HandleControlRightClick(slotIndex, hasCursorItem, cursorItemId,
                                      cursorAmount, slotItemId, slotAmount);
            }
            else // Обычный ПКМ
            {
                HandleRightClick(slotIndex, hasCursorItem, cursorItemId,
                               cursorAmount, slotItemId, slotAmount);
            }
        }
        _uiManager.Slots[slotIndex].OnPointerEnter(eventData);
    }

    /// <summary>
    /// Обрабатывает нажатие лкм.
    /// </summary>
    /// <param name="slotIndex">Id слота из которого берём предмет.</param>
    /// <param name="hasCursorItem">Флаг о наличии перетаскиваемого предмета.</param>
    /// <param name="cursorItemId">Id перетаскиваемого предмета.</param>
    /// <param name="cursorAmount">Количество перетаскиваемого предмета.</param>
    /// <param name="slotItemId">Id предмета в слоте.</param>
    /// <param name="slotAmount">Количество предметов в слоте.</param>
    private void HandleLeftClick(int slotIndex, bool hasCursorItem,
                               string cursorItemId, int cursorAmount,
                               string slotItemId, int slotAmount)
    {
        if (hasCursorItem)
        {
            // Есть предмет на курсоре
            if (string.IsNullOrEmpty(slotItemId))
            {
                // Слот пустой - кладем всю стопку
                _inventory.Slots[slotIndex].ItemId = cursorItemId;
                _inventory.Slots[slotIndex].Amount = cursorAmount;
                _cursor.ClearCursor();
            }
            else if (slotItemId == cursorItemId)
            {
                // Тот же предмет - пытаемся добавить к существующей стопке
                Item item = _itemCatalog.GetItem(slotItemId);
                if (item != null && item.IsStackable)
                {
                    int spaceLeft = _inventory.MaxStackSize - slotAmount;
                    int amountToAdd = Mathf.Min(cursorAmount, spaceLeft);

                    _inventory.Slots[slotIndex].Amount += amountToAdd;

                    if (cursorAmount - amountToAdd > 0)
                    {
                        // Остаток остается на курсоре
                        _cursor.SetCursorItem(cursorItemId, cursorAmount - amountToAdd);
                    }
                    else
                    {
                        _cursor.ClearCursor();
                    }
                }
            }
            else
            {
                // Разные предметы - меняем местами
                string tempItemId = slotItemId;
                int tempAmount = slotAmount;

                _inventory.Slots[slotIndex].ItemId = cursorItemId;
                _inventory.Slots[slotIndex].Amount = cursorAmount;

                _cursor.SetCursorItem(tempItemId, tempAmount);
            }
        }
        else
        {
            // Нет предмета на курсоре - берем всю стопку
            if (!string.IsNullOrEmpty(slotItemId))
            {
                _cursor.SetCursorItem(slotItemId, slotAmount);
                _inventory.Slots[slotIndex].ItemId = null;
                _inventory.Slots[slotIndex].Amount = 0;
            }
        }

        _uiManager.UpdateSlot(slotIndex);
    }

    /// <summary>
    /// Обрабатывает нажатие пкм.
    /// </summary>
    /// <param name="slotIndex">Id слота из которого берём предмет.</param>
    /// <param name="hasCursorItem">Флаг о наличии перетаскиваемого предмета.</param>
    /// <param name="cursorItemId">Id перетаскиваемого предмета.</param>
    /// <param name="cursorAmount">Количество перетаскиваемого предмета.</param>
    /// <param name="slotItemId">Id предмета в слоте.</param>
    /// <param name="slotAmount">Количество предметов в слоте.</param>
    private void HandleRightClick(int slotIndex, bool hasCursorItem,
                            string cursorItemId, int cursorAmount,
                            string slotItemId, int slotAmount)
    {
        if (hasCursorItem)
        {
            // Есть предмет на курсоре
            if (string.IsNullOrEmpty(slotItemId))
            {
                // Слот пустой - кладем один предмет
                _inventory.Slots[slotIndex].ItemId = cursorItemId;
                _inventory.Slots[slotIndex].Amount = 1;

                if (cursorAmount - 1 > 0)
                {
                    _cursor.SetCursorItem(cursorItemId, cursorAmount - 1);
                }
                else
                {
                    _cursor.ClearCursor();
                }
            }
            else if (slotItemId == cursorItemId)
            {
                // Тот же предмет - добавляем один к стопке
                Item item = _itemCatalog.GetItem(slotItemId);
                if (item != null && item.IsStackable && slotAmount < _inventory.MaxStackSize)
                {
                    _inventory.Slots[slotIndex].Amount += 1;

                    if (cursorAmount - 1 > 0)
                    {
                        _cursor.SetCursorItem(cursorItemId, cursorAmount - 1);
                    }
                    else
                    {
                        _cursor.ClearCursor();
                    }
                }
            }
            // Если разные предметы - ничего не делаем
        }
        else
        {
            // Нет предмета на курсоре - берем ОДИН предмет из стопки
            if (!string.IsNullOrEmpty(slotItemId))
            {
                if (slotAmount > 1)
                {
                    // Если в стопке больше одного предмета - берем один, остальное оставляем
                    _cursor.SetCursorItem(slotItemId, 1);
                    _inventory.Slots[slotIndex].Amount = slotAmount - 1;
                }
                else
                {
                    // Если в стопке только один предмет - берем весь
                    _cursor.SetCursorItem(slotItemId, 1);
                    _inventory.Slots[slotIndex].ItemId = null;
                    _inventory.Slots[slotIndex].Amount = 0;
                }
            }
        }
        _uiManager.UpdateSlot(slotIndex);
    }

    /// <summary>
    /// Обрабатывает нажатие shift + лкм.
    /// </summary>
    /// <param name="slotIndex">Id слота из которого берём предмет.</param>
    /// <param name="hasCursorItem">Флаг о наличии перетаскиваемого предмета.</param>
    /// <param name="cursorItemId">Id перетаскиваемого предмета.</param>
    /// <param name="cursorAmount">Количество перетаскиваемого предмета.</param>
    /// <param name="slotItemId">Id предмета в слоте.</param>
    /// <param name="slotAmount">Количество предметов в слоте.</param>
    private void HandleShiftLeftClick(int slotIndex, bool hasCursorItem,
                                    string cursorItemId, int cursorAmount,
                                    string slotItemId, int slotAmount)
    {
        // Shift+ЛКМ - быстрая переброска между инвентарем и хотбаром (первые 10 слотов)
        // Реализовать по необходимости
    }

    /// <summary>
    /// Обрабатывает нажатие shift + пкм.
    /// </summary>
    /// <param name="slotIndex">Id слота из которого берём предмет.</param>
    /// <param name="hasCursorItem">Флаг о наличии перетаскиваемого предмета.</param>
    /// <param name="cursorItemId">Id перетаскиваемого предмета.</param>
    /// <param name="cursorAmount">Количество перетаскиваемого предмета.</param>
    /// <param name="slotItemId">Id предмета в слоте.</param>
    /// <param name="slotAmount">Количество предметов в слоте.</param>
    private void HandleShiftRightClick(int slotIndex, bool hasCursorItem,
                                 string cursorItemId, int cursorAmount,
                                 string slotItemId, int slotAmount)
    {
        if (hasCursorItem && !string.IsNullOrEmpty(slotItemId) &&
            cursorItemId == slotItemId)
        {
            if (!_itemCatalog.GetItem(slotItemId).IsStackable) return;
            // Добавляем один предмет к курсору из стопки
            if (slotAmount >= 1 && cursorAmount < _inventory.MaxStackSize)
            {
                _inventory.Slots[slotIndex].Amount -= 1;
                _cursor.SetCursorItem(cursorItemId, cursorAmount + 1);

                // Если в слоте не осталось предметов - очищаем его
                if (_inventory.Slots[slotIndex].Amount <= 0)
                {
                    _inventory.Slots[slotIndex].ItemId = null;
                    _inventory.Slots[slotIndex].Amount = 0;
                }

                _uiManager.UpdateSlot(slotIndex);
            }
        }
    }

    /// <summary>
    /// Обрабатывает разделение стопки надвое путём нажатия пкм + ctrl.
    /// </summary>
    /// <param name="slotIndex">Id слота из которого берём предмет.</param>
    /// <param name="hasCursorItem">Флаг о наличии перетаскиваемого предмета.</param>
    /// <param name="cursorItemId">Id перетаскиваемого предмета.</param>
    /// <param name="cursorAmount">Количество перетаскиваемого предмета.</param>
    /// <param name="slotItemId">Id предмета в слоте.</param>
    /// <param name="slotAmount">Количество предметов в слоте.</param>
    private void HandleControlRightClick(int slotIndex, bool hasCursorItem,
                                       string cursorItemId, int cursorAmount,
                                       string slotItemId, int slotAmount)
    {
        if (!hasCursorItem && !string.IsNullOrEmpty(slotItemId))
        {
            // Берем половину стопки
            int amountToTake = Mathf.CeilToInt(slotAmount / 2f);
            int remainingAmount = slotAmount - amountToTake;

            _cursor.SetCursorItem(slotItemId, amountToTake);
            _inventory.Slots[slotIndex].Amount = remainingAmount;
            _uiManager.UpdateSlot(slotIndex);
        }
    }
}

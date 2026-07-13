using UnityEngine;
using UnityEngine.EventSystems;
using VContainer;

/// <summary>
/// Обрабатывает перетаскивание предметов между инвентарём игрока и хранилищем.
/// </summary>
public class StorageInputHandler : MonoBehaviour
{
    [Inject] private IInventory _playerInventory;
    [Inject] private IInventoryCursor _cursor;
    [Inject] private IItemCatalog _itemCatalog;

    private Storage _currentStorage;

    public void SetCurrentStorage(Storage storage)
    {
        _currentStorage = storage;
    }

    /// <summary>
    /// Обрабатывает нажатие на слот (определяет, какой это слот и вызывает соответствующий метод).
    /// </summary>
    public void HandleSlotClick(int slotIndex, PointerEventData eventData, bool isInventorySlot)
    {
        if (_currentStorage == null) return;

        if (isInventorySlot)
        {
            HandlePlayerSlotClick(slotIndex, eventData);
        }
        else
        {
            HandleStorageSlotClick(slotIndex, eventData);
        }
    }

    // ===== Обработка кликов по слотам хранилища =====

    private void HandleStorageSlotClick(int slotIndex, PointerEventData eventData)
    {
        bool hasCursorItem = _cursor.HasItem();
        string cursorItemId = _cursor.GetItemId();
        int cursorAmount = _cursor.GetAmount();

        string slotItemId = _currentStorage.Inventory.GetItemId(slotIndex);
        int slotAmount = _currentStorage.Inventory.GetItemCount(slotIndex);

        if (eventData.button == PointerEventData.InputButton.Left) // ЛКМ
        {
            if (Input.GetKey(KeyCode.LeftShift)) // Shift + ЛКМ
            {
                HandleStorageShiftLeftClick(slotIndex, hasCursorItem, cursorItemId,
                    cursorAmount, slotItemId, slotAmount);
            }
            else // Обычный ЛКМ
            {
                HandleStorageLeftClick(slotIndex, hasCursorItem, cursorItemId,
                    cursorAmount, slotItemId, slotAmount);
            }
        }
        else if (eventData.button == PointerEventData.InputButton.Right) // ПКМ
        {
            if (Input.GetKey(KeyCode.LeftShift)) // Shift + ЛКМ
            {
                HandleStorageShiftRightClick(slotIndex, hasCursorItem, cursorItemId,
                    cursorAmount, slotItemId, slotAmount);
            }
            else // Обычный ЛКМ
            {
                HandleStorageRightClick(slotIndex, hasCursorItem, cursorItemId,
                                        cursorAmount, slotItemId, slotAmount);
            }
        }
    }

    private void HandleStorageLeftClick(int slotIndex, bool hasCursorItem,
        string cursorItemId, int cursorAmount,
        string slotItemId, int slotAmount)
    {
        if (hasCursorItem) // Есть предмет на курсоре
        {
            if (string.IsNullOrEmpty(slotItemId))
            {
                // Слот пустой - кладем всю стопку из курсора в хранилище
                _currentStorage.Inventory.AddItemToSlot(cursorItemId, cursorAmount, slotIndex);
                
                _cursor.ClearCursor();
                   
            }
            else if (slotItemId == cursorItemId)
            {
                // Тот же предмет - пытаемся добавить к существующей стопке
                Item item = _itemCatalog.GetItem(slotItemId);
                if (item != null && item.IsStackable)
                {
                    int spaceLeft = _currentStorage.Inventory.MaxStackSize - slotAmount;
                    int amountToAdd = Mathf.Min(cursorAmount, spaceLeft);

                    if (amountToAdd > 0)
                    {
                        _currentStorage.Inventory.RemoveItemAtSlot(slotIndex);
                        _currentStorage.Inventory.AddItemToSlot(cursorItemId, slotAmount + amountToAdd, slotIndex);

                        if (cursorAmount - amountToAdd > 0)
                        {
                            _cursor.SetCursorItem(cursorItemId, cursorAmount - amountToAdd);
                        }
                        else
                        {
                            _cursor.ClearCursor();
                        }
                    }
                }
            }
            else
            {
                // Удаляем предмет из хранилища
                _currentStorage.Inventory.RemoveItemAtSlot(slotIndex);

                // Добавляем предмет с курсора в хранилище
                _currentStorage.Inventory.AddItemToSlot(cursorItemId, cursorAmount, slotIndex);

                _cursor.SetCursorItem(slotItemId, slotAmount);
            }
        }
        else // Нет предмета на курсоре
        {
            if (!string.IsNullOrEmpty(slotItemId))
            {
                // Берём всю стопку из хранилища на курсор
                _cursor.SetCursorItem(slotItemId, slotAmount);
                _currentStorage.Inventory.RemoveItemAtSlot(slotIndex);
            }
        }
    }

    private void HandleStorageRightClick(int slotIndex, bool hasCursorItem,
        string cursorItemId, int cursorAmount,
        string slotItemId, int slotAmount)
    {
        if (hasCursorItem) // Есть предмет на курсоре
        {
            if (string.IsNullOrEmpty(slotItemId))
            {
                // Слот пустой - кладем один предмет из курсора в хранилище
                if (_currentStorage.Inventory.Slots[slotIndex].ItemId == null )
                {
                    _currentStorage.Inventory.AddItemToSlot(cursorItemId, 1, slotIndex);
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
            else if (slotItemId == cursorItemId)
            {
                // Тот же предмет - добавляем один к стопке
                Item item = _itemCatalog.GetItem(slotItemId);
                if (item != null && item.IsStackable && slotAmount < _currentStorage.Inventory.MaxStackSize)
                {
                    _currentStorage.Inventory.RemoveItemAtSlot(slotIndex);
                    _currentStorage.Inventory.AddItemToSlot(cursorItemId, slotAmount + 1, slotIndex);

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
        else // Нет предмета на курсоре
        {
            if (!string.IsNullOrEmpty(slotItemId))
            {
                if (slotAmount > 1)
                {
                    // В стопке больше одного - берем один, остальное оставляем
                    _cursor.SetCursorItem(slotItemId, 1);
                    _currentStorage.Inventory.RemoveItemAtSlot(slotIndex, 1);
                }
                else if (slotAmount == 1)
                {
                    // В стопке один предмет - берем весь
                    _cursor.SetCursorItem(slotItemId, 1);
                    _currentStorage.Inventory.RemoveItemAtSlot(slotIndex);
                }
            }
        }
    }

    private void HandleStorageShiftLeftClick(int slotIndex, bool hasCursorItem,
        string cursorItemId, int cursorAmount,
        string slotItemId, int slotAmount)
    {
        // Shift + ЛКМ - быстрая переброска предмета в инвентарь игрока (или обратно, если предмет на курсоре)
        if (hasCursorItem)  return;

        // Если нет предмета на курсоре - быстрая переброска из хранилища в инвентарь игрока
        if (string.IsNullOrEmpty(slotItemId)) return;
        if (!_playerInventory.CanBeAdded(slotItemId)) return;

        // Удаляем из хранилища
        _currentStorage.Inventory.RemoveItemAtSlot(slotIndex);

        // Добавляем в инвентарь игрока
        int added = _playerInventory.AddItem(slotItemId, slotAmount);

        // Если добавили не всё - возвращаем остаток в хранилище
        if (added < slotAmount)
        {
            _currentStorage.Inventory.AddItem(slotItemId, slotAmount - added);
        }
    }

    private void HandleStorageShiftRightClick(int slotIndex, bool hasCursorItem,
        string cursorItemId, int cursorAmount,
        string slotItemId, int slotAmount)
    {
        if (!hasCursorItem) return;

        if (cursorItemId == slotItemId)
        {
            _cursor.SetCursorItem(cursorItemId, cursorAmount + 1);

            _currentStorage.Inventory.RemoveItemAtSlot(slotIndex, 1);
        }
    }

    // ===== Обработка кликов по слотам инвентаря игрока =====

    private void HandlePlayerSlotClick(int slotIndex, PointerEventData eventData)
    {
        bool hasCursorItem = _cursor.HasItem();
        string cursorItemId = _cursor.GetItemId();
        int cursorAmount = _cursor.GetAmount();

        string slotItemId = _playerInventory.GetItemId(slotIndex);
        int slotAmount = _playerInventory.GetItemCount(slotIndex);

        if (eventData.button == PointerEventData.InputButton.Left) // ЛКМ
        {
            if (Input.GetKey(KeyCode.LeftShift)) // Shift + ЛКМ
            {
                HandlePlayerShiftLeftClick(slotIndex, hasCursorItem, cursorItemId,
                    cursorAmount, slotItemId, slotAmount);
            }
            else // Обычный ЛКМ
            {
                HandlePlayerLeftClick(slotIndex, hasCursorItem, cursorItemId,
                    cursorAmount, slotItemId, slotAmount);
            }
        }
        else if (eventData.button == PointerEventData.InputButton.Right) // ПКМ
        {
            if (Input.GetKey(KeyCode.LeftShift)) // Shift +  ПКМ
            {
                HandlePlayerShiftRightClick(slotIndex, hasCursorItem, cursorItemId,
                    cursorAmount, slotItemId, slotAmount);
            }
            else
            {
                HandlePlayerRightClick(slotIndex, hasCursorItem, cursorItemId,
                    cursorAmount, slotItemId, slotAmount);
            }
        }
    }

    private void HandlePlayerLeftClick(int slotIndex, bool hasCursorItem,
        string cursorItemId, int cursorAmount,
        string slotItemId, int slotAmount)
    {
        if (hasCursorItem) // Есть предмет на курсоре
        {
            if (string.IsNullOrEmpty(slotItemId))
            {
                // Слот пустой - кладем всю стопку из курсора в инвентарь игрока
                _playerInventory.AddItemToSlot(cursorItemId, cursorAmount, slotIndex);
                
                _cursor.ClearCursor();
            }
            else if (slotItemId == cursorItemId)
            {
                // Тот же предмет - пытаемся добавить к существующей стопке
                Item item = _itemCatalog.GetItem(slotItemId);
                if (item != null && item.IsStackable)
                {
                    int spaceLeft = _playerInventory.MaxStackSize - slotAmount;
                    int amountToAdd = Mathf.Min(cursorAmount, spaceLeft);

                    if (amountToAdd > 0)
                    {
                        _playerInventory.RemoveItemAtSlot(slotIndex);
                        _playerInventory.AddItemToSlot(cursorItemId, slotAmount + amountToAdd, slotIndex);

                        if (cursorAmount - amountToAdd > 0)
                        {
                            _cursor.SetCursorItem(cursorItemId, cursorAmount - amountToAdd);
                        }
                        else
                        {
                            _cursor.ClearCursor();
                        }
                    }
                }
            }
            else
            {
                // Разные предметы - меняем местами
                _playerInventory.RemoveItemAtSlot(slotIndex);

                _playerInventory.AddItemToSlot(cursorItemId, cursorAmount, slotIndex);
                
                _cursor.SetCursorItem(slotItemId, slotAmount);
                    
            }
        }
        else // Нет предмета на курсоре
        {
            if (!string.IsNullOrEmpty(slotItemId))
            {
                // Берём всю стопку из инвентаря на курсор
                _cursor.SetCursorItem(slotItemId, slotAmount);
                _playerInventory.RemoveItemAtSlot(slotIndex);
            }
        }
    }

    private void HandlePlayerRightClick(int slotIndex, bool hasCursorItem,
        string cursorItemId, int cursorAmount,
        string slotItemId, int slotAmount)
    {
        if (hasCursorItem) // Есть предмет на курсоре
        {
            if (string.IsNullOrEmpty(slotItemId))
            {
                // Слот пустой - кладем один предмет из курсора в инвентарь игрока
                _playerInventory.AddItemToSlot(cursorItemId, 1, slotIndex);
                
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
                if (item != null && item.IsStackable && slotAmount < _playerInventory.MaxStackSize)
                {
                    _playerInventory.RemoveItemAtSlot(slotIndex);
                    _playerInventory.AddItemToSlot(cursorItemId, slotAmount + 1, slotIndex);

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
        else // Нет предмета на курсоре
        {
            if (!string.IsNullOrEmpty(slotItemId))
            {
                if (slotAmount > 1)
                {
                    _cursor.SetCursorItem(slotItemId, 1);
                    _playerInventory.RemoveItemAtSlot(slotIndex, 1);
                }
                else
                {
                    _cursor.SetCursorItem(slotItemId, 1);
                    _playerInventory.RemoveItemAtSlot(slotIndex);
                }
            }
        }
    }

    private void HandlePlayerShiftLeftClick(int slotIndex, bool hasCursorItem,
        string cursorItemId, int cursorAmount,
        string slotItemId, int slotAmount)
    {
        // Shift + ЛКМ - быстрая переброска предмета в хранилище 
        if (hasCursorItem) return; 
        
        // Если нет предмета на курсоре - быстрая переброска из инвентаря игрока в хранилище
        if (string.IsNullOrEmpty(slotItemId)) return;

        // Добавляем в хранилище
        int added = _currentStorage.Inventory.AddItem(slotItemId, slotAmount);

        if (added == 0) return;

        if (added < slotAmount)
        {
            _playerInventory.RemoveItemAtSlot(slotIndex, added);
            return;
        }

        // Удаляем из инвентаря игрока
        _playerInventory.RemoveItemAtSlot(slotIndex);
    }

    private void HandlePlayerShiftRightClick(int slotIndex, bool hasCursorItem,
        string cursorItemId, int cursorAmount,
        string slotItemId, int slotAmount)
    {
        if (!hasCursorItem) return;

        if (cursorAmount + 1 > _playerInventory.MaxStackSize) return;

        if (cursorItemId == slotItemId)
        {
            _cursor.SetCursorItem(cursorItemId, cursorAmount + 1);

            _playerInventory.RemoveItemAtSlot(slotIndex, 1);
        }
    }
}
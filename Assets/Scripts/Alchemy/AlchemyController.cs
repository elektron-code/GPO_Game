using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class AlchemyController : MonoBehaviour
{
    private struct AlchemySlotData
    {
        public string ItemId;
        public int ItemAmount;
        public int MaxStackSize; // Максимальное количество предметов в слоте
    }

    private AlchemySlotData[] _slotsData = new AlchemySlotData[0];

    private AlchemySystem _alchemySystem;

    private List<AlchemySlot> _slots = new List<AlchemySlot>();

    private int _slotsCount = 5;

    public AlchemyRules Rules;

    public GameObject AlchemySlotPrefab;

    public Transform SlotsPanel;

    public Transform SlotsPanel2;

    public static AlchemyController Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;

            // Инициализируем максимальный размер стопки для каждого слота
            _slotsData = new AlchemySlotData[_slotsCount];

            for (int i = 0; i < _slotsCount; i++)
            {
                _slotsData[i].MaxStackSize = 999;
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        _alchemySystem = new AlchemySystem(Rules);
        InitializeSlots();
    }

    private void InitializeSlots()
    {
        for (int i = 0; i < _slotsCount; i++)
        {
            Transform panel = (i < 3) ? SlotsPanel : SlotsPanel2;
            GameObject slotGO = Instantiate(AlchemySlotPrefab, panel);

            AlchemySlot slot = slotGO.GetComponent<AlchemySlot>();
            slot.SlotIndex = i;
            _slots.Add(slot);
        }
        UpdateSlotsUI();
    }

    private void UpdateSlotsUI()
    {
        for (int i = 0; i < _slotsCount; i++)
        {
            _slots[i].SetItem(_slotsData[i].ItemId, _slotsData[i].ItemAmount);
        }
    }

    private void UpdateSlotUI(int slotIndex)
    {
        _slots[slotIndex].SetItem(_slotsData[slotIndex].ItemId, _slotsData[slotIndex].ItemAmount);
    }

    /// <summary>
    /// Обрабатывает нажатие на слот алхимии.
    /// </summary>
    /// <param name="slotIndex">Id нажатого слота.</param>
    /// <param name="eventData"></param>
    public void HandleSlotClick(int slotIndex, PointerEventData eventData)
    {
        bool hasCursorItem = InventoryCursor.Instance.HasItem();
        string cursorItemId = InventoryCursor.Instance.GetItemId();
        int cursorAmount = InventoryCursor.Instance.GetAmount();

        if (hasCursorItem)
        {
            Item item = ItemController.Instance.GetItem(cursorItemId);

            if (!(item is Ingredient)) return;
        }
        
        string slotItemId = _slotsData[slotIndex].ItemId;
        int slotAmount = _slotsData[slotIndex].ItemAmount;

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
        // Обновляем UI после всех операций
        UpdateSlotUI(slotIndex);
        _slots[slotIndex].OnPointerEnter(eventData);
    }

    /// <summary>
    /// Возвращает Id предмета из из заданного слота инвентаря.
    /// </summary>
    /// <param name="slotNumber"></param>
    /// <returns></returns>
    public string GetItemIdFromSlot(int slotNumber)
    {
        return _slotsData[slotNumber].ItemId;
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
                // Слот пустой - кладем всю стопку, но не больше максимального размера
                int amountToPlace = Mathf.Min(cursorAmount, _slotsData[slotIndex].MaxStackSize);

                _slotsData[slotIndex].ItemId = cursorItemId;
                _slotsData[slotIndex].ItemAmount = amountToPlace;

                if (cursorAmount - amountToPlace > 0)
                {
                    // Остаток остается на курсоре
                    InventoryCursor.Instance.SetCursorItem(cursorItemId, cursorAmount - amountToPlace);
                }
                else
                {
                    InventoryCursor.Instance.ClearCursor();
                }
            }
            else if (slotItemId == cursorItemId)
            {
                // Тот же предмет - пытаемся добавить к существующей стопке
                Item item = ItemController.Instance.GetItem(slotItemId);
                if (item != null && item.IsStackable)
                {
                    int spaceLeft = _slotsData[slotIndex].MaxStackSize - slotAmount;
                    int amountToAdd = Mathf.Min(cursorAmount, spaceLeft);

                    if (amountToAdd > 0)
                    {
                        _slotsData[slotIndex].ItemAmount += amountToAdd;

                        if (cursorAmount - amountToAdd > 0)
                        {
                            // Остаток остается на курсоре
                            InventoryCursor.Instance.SetCursorItem(cursorItemId, cursorAmount - amountToAdd);
                        }
                        else
                        {
                            InventoryCursor.Instance.ClearCursor();
                        }
                    }
                }
            }
            else
            {
                // Разные предметы - меняем местами, но учитываем максимальный размер
                string tempItemId = slotItemId;
                int tempAmount = slotAmount;

                // Проверяем, поместится ли предмет с курсора в слот
                int amountFromCursor = Mathf.Min(cursorAmount, _slotsData[slotIndex].MaxStackSize);

                _slotsData[slotIndex].ItemId = cursorItemId;
                _slotsData[slotIndex].ItemAmount = amountFromCursor;

                // Возвращаем старый предмет на курсор
                InventoryCursor.Instance.SetCursorItem(tempItemId, tempAmount);
            }
        }
        else
        {
            // Нет предмета на курсоре - берем всю стопку
            if (!string.IsNullOrEmpty(slotItemId))
            {
                InventoryCursor.Instance.SetCursorItem(slotItemId, slotAmount);
                _slotsData[slotIndex].ItemId = null;
                _slotsData[slotIndex].ItemAmount = 0;
            }
        }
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
                _slotsData[slotIndex].ItemId = cursorItemId;
                _slotsData[slotIndex].ItemAmount = 1;

                if (cursorAmount - 1 > 0)
                {
                    InventoryCursor.Instance.SetCursorItem(cursorItemId, cursorAmount - 1);
                }
                else
                {
                    InventoryCursor.Instance.ClearCursor();
                }
            }
            else if (slotItemId == cursorItemId)
            {
                // Тот же предмет - добавляем один к стопке, если не превышает максимум
                Item item = ItemController.Instance.GetItem(slotItemId);
                if (item != null && item.IsStackable && slotAmount < _slotsData[slotIndex].MaxStackSize)
                {
                    _slotsData[slotIndex].ItemAmount += 1;

                    if (cursorAmount - 1 > 0)
                    {
                        InventoryCursor.Instance.SetCursorItem(cursorItemId, cursorAmount - 1);
                    }
                    else
                    {
                        InventoryCursor.Instance.ClearCursor();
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
                    InventoryCursor.Instance.SetCursorItem(slotItemId, 1);
                    _slotsData[slotIndex].ItemAmount = slotAmount - 1;
                }
                else
                {
                    // Если в стопке только один предмет - берем весь
                    InventoryCursor.Instance.SetCursorItem(slotItemId, 1);
                    _slotsData[slotIndex].ItemId = null;
                    _slotsData[slotIndex].ItemAmount = 0;
                }
            }
        }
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
        // Для алхимии Shift+ЛКМ - быстрое перемещение в инвентарь
        if (!hasCursorItem && !string.IsNullOrEmpty(slotItemId))
        {
            // Возвращаем предмет в инвентарь
            bool added = InventoryController.Instance.AddItemToInventory(slotItemId, slotAmount);
            if (added)
            {
                _slotsData[slotIndex].ItemId = null;
                _slotsData[slotIndex].ItemAmount = 0;
            }
        }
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
            if (!ItemController.Instance.GetItem(slotItemId).IsStackable) return;

            // Добавляем один предмет к курсору из стопки
            if (slotAmount >= 1 && cursorAmount < _slotsData[slotIndex].MaxStackSize)
            {
                _slotsData[slotIndex].ItemAmount -= 1;
                InventoryCursor.Instance.SetCursorItem(cursorItemId, cursorAmount + 1);

                // Если в слоте не осталось предметов - очищаем его
                if (_slotsData[slotIndex].ItemAmount <= 0)
                {
                    _slotsData[slotIndex].ItemId = null;
                    _slotsData[slotIndex].ItemAmount = 0;
                }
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

            InventoryCursor.Instance.SetCursorItem(slotItemId, amountToTake);
            _slotsData[slotIndex].ItemAmount = remainingAmount;

            // Если ничего не осталось - очищаем слот
            if (_slotsData[slotIndex].ItemAmount <= 0)
            {
                _slotsData[slotIndex].ItemId = null;
            }
        }
    }

    /// <summary>
    /// Возвращает все предметы из слотов алхимии в инвентарь
    /// </summary>
    public void ReturnAllItemsToInventory()
    {
        for (int i = 0; i < _slotsCount; i++)
        {
            if (!string.IsNullOrEmpty(_slotsData[i].ItemId))
            {
                InventoryController.Instance.AddItemToInventory(_slotsData[i].ItemId, _slotsData[i].ItemAmount);
                _slotsData[i].ItemId = null;
                _slotsData[i].ItemAmount = 0;
            }
        }
        UpdateSlotsUI();
        InventoryController.Instance.UpdateInventoryUI();
    }

    /// <summary>
    /// Создаёт зелье на основе текущих ингредиентов в слотах <see cref="AlchemySlot"/>.
    /// </summary>
    public void CreatePotion()
    {
        // Собираем ингредиенты и запоминаем их слоты
        List<(Ingredient ingredient, int slotIndex)> items = new List<(Ingredient, int)>();

        for (int i = 0; i < _slotsData.Length; i++)
        {
            if (!string.IsNullOrEmpty(_slotsData[i].ItemId))
            {
                Ingredient ingredient = null;
                try
                {
                    ingredient = (Ingredient)ItemController.Instance.GetItem(_slotsData[i].ItemId);
                }
                catch { }
                if (ingredient != null)
                {
                    items.Add((ingredient, i));
                }
            }
        }

        if (items.Count == 0)
        {
            Debug.Log("Нет ингредиентов");
            return;
        }

        // Варка в зависимости от количества
        PotionEffect effect = items.Count switch
        {
            1 => _alchemySystem.BrewPotion(items[0].ingredient),
            2 => _alchemySystem.BrewPotion(items[0].ingredient, items[1].ingredient),
            3 => _alchemySystem.BrewPotion(
                    _alchemySystem.BrewPotion(items[0].ingredient, items[1].ingredient),
                    items[2].ingredient),
            4 => CreateComposite(items),
            5 => CreateComposite(items),
            _ => null
        };

        if (effect != null)
        {
            string potionId = _alchemySystem.CreatePotion(effect);

            if (!string.IsNullOrEmpty(potionId))
            {
                // Расходуем ингредиенты
                foreach (var (_, slotIndex) in items)
                {
                    if (_slotsData[slotIndex].ItemAmount > 1)
                    {
                        _slotsData[slotIndex].ItemAmount--;
                    }
                    else
                    {
                        _slotsData[slotIndex].ItemId = null;
                        _slotsData[slotIndex].ItemAmount = 0;
                    }
                    UpdateSlotUI(slotIndex);
                }
                InventoryController.Instance.AddItemToInventory(potionId);
                Debug.Log($"Создано зелье: {potionId}");
            }
        }
        else
        {
            Debug.Log("Неудачная комбинация! Ингредиенты потрачены зря...");
            // Ингредиенты все равно тратятся (обычная логика алхимии)
            foreach (var (_, slotIndex) in items)
            {
                if (_slotsData[slotIndex].ItemAmount > 1)
                {
                    _slotsData[slotIndex].ItemAmount--;
                }
                else
                {
                    _slotsData[slotIndex].ItemId = null;
                    _slotsData[slotIndex].ItemAmount = 0;
                }
                UpdateSlotUI(slotIndex);
            }
        }
    }

    /// <summary>
    /// Создаёт зелье из 4 или 5 ингредиентов.
    /// </summary>
    /// <param name="items"></param>
    /// <returns></returns>
    private PotionEffect CreateComposite(List<(Ingredient ingredient, int slotIndex)> items)
    {
        PotionEffect effect;
        if (items.Count == 4)
        {
            effect = _alchemySystem.BrewPotion(
                _alchemySystem.BrewPotion(items[0].ingredient, items[1].ingredient),
                _alchemySystem.BrewPotion(items[2].ingredient, items[3].ingredient));
            if (effect != null)
            {
                return effect;
            }
            else
            {
                effect = _alchemySystem.BrewPotion(
                    _alchemySystem.BrewPotion(_alchemySystem.BrewPotion(items[0].ingredient, 
                    items[1].ingredient),items[2].ingredient), items[3].ingredient);
            }
        }
        // Иначе их 5
        else 
        {
            effect = _alchemySystem.BrewPotion(
                _alchemySystem.BrewPotion(items[0].ingredient, items[1].ingredient),
                _alchemySystem.BrewPotion(items[2].ingredient, items[3].ingredient));
            if (effect != null)
            {
                return _alchemySystem.BrewPotion(effect, items[4].ingredient);
            }
            else
            {
                effect = _alchemySystem.BrewPotion(
                    _alchemySystem.BrewPotion(_alchemySystem.BrewPotion(items[0].ingredient,
                    items[1].ingredient), items[2].ingredient), items[3].ingredient);
                effect = _alchemySystem.BrewPotion(effect, items[4].ingredient);
            }
        }
        return effect;
    }
}
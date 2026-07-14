using System.Collections.Generic;
using UnityEngine;
using VContainer;
using VContainer.Unity;

public class StorageUIManager : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject _slotPrefab; // Один префаб для всех слотов

    [Header("Containers")]
    [SerializeField] private Transform _storageSlotsContainer;
    [SerializeField] private Transform _playerSlotsContainer;

    [Header("UI")]
    [SerializeField] private GameObject _storagePanel;
    [SerializeField] private GameObject _menuCanvas;
    [SerializeField] private GameObject _hotbarPanel;

    [Header("Pool Settings")]
    [SerializeField] private int _maxStorageSlots = 40;
    [SerializeField] private int _maxPlayerSlots = 60;

    [Inject] private IInventory _playerInventory;
    [Inject] private IItemCatalog _itemCatalog;
    [Inject] private IGameStateController _gameStateController;
    [Inject] private ITooltipService _tooltipService;
    [Inject] private StorageInputHandler _inputHandler;
    [Inject] private IObjectResolver _container;

    private List<StorageSlot> _storageSlots = new List<StorageSlot>();
    private List<StorageSlot> _playerSlots = new List<StorageSlot>();
    private Storage _currentStorage;
    private bool _isOpen = true;

    public bool IsOpen => _isOpen;

    private void Awake()
    {
        CreateSlotPool();
    }

    private void Start()
    {
        CloseStorage();
    }

    private void CreateSlotPool()
    {
        // Создаём пул слотов для сундука
        for (int i = 0; i < _maxStorageSlots; i++)
        {
            GameObject slotGO = _container.Instantiate(_slotPrefab, _storageSlotsContainer);
            StorageSlot slot = slotGO.GetComponent<StorageSlot>();
            slot.Configure(i, false);
            slot.SetActive(false);
            _storageSlots.Add(slot);
        }

        // Создаём пул слотов для инвентаря игрока
        for (int i = 0; i < _maxPlayerSlots; i++)
        {
            GameObject slotGO = _container.Instantiate(_slotPrefab, _playerSlotsContainer);
            StorageSlot slot = slotGO.GetComponent<StorageSlot>();
            slot.Configure(i, true);
            slot.SetActive(false);
            _playerSlots.Add(slot);
        }
    }

    public void OpenStorage(Storage storage)
    {
        _currentStorage = storage;
        _isOpen = true;

        _menuCanvas.SetActive(true);
        _hotbarPanel.SetActive(false);
        _storagePanel.SetActive(true);

        // Настраиваем слоты
        SetupStorageSlots(storage.Size);
        SetupPlayerSlots();

        // Устанавливаем текущее хранилище в InputHandler
        _inputHandler.SetCurrentStorage(storage);

        // Подписываемся на события
        storage.Inventory.OnSlotChanged += UpdateStorageSlot;
        _playerInventory.OnSlotChanged += UpdatePlayerSlot;

        // Первоначальное обновление
        UpdateAllSlots();

        _gameStateController.SwitchState(GameState.Interaction);
    }

    public void CloseStorage()
    {
        if (!_isOpen) return;

        _isOpen = false;

        _storagePanel.SetActive(false);
        _hotbarPanel.SetActive(true);
        _menuCanvas.SetActive(false);

        _tooltipService.HideTooltip();

        // Отписываемся от событий
        if (_currentStorage != null)
        {
            _currentStorage.Inventory.OnSlotChanged -= UpdateStorageSlot;
            _currentStorage = null;
        }
        _playerInventory.OnSlotChanged -= UpdatePlayerSlot;

        _inputHandler.SetCurrentStorage(null);

        // Очищаем слоты
        ClearAllSlots();

        _gameStateController.SwitchState(GameState.Exploring);
    }

    private void SetupStorageSlots(int size)
    {
        for (int i = 0; i < _storageSlots.Count; i++)
        {
            bool active = i < size;
            _storageSlots[i].SetActive(active);
        }
    }

    private void SetupPlayerSlots()
    {
        int playerSize = _playerInventory.InventorySize;
        for (int i = 0; i < _playerSlots.Count; i++)
        {
            bool active = i < playerSize;
            _playerSlots[i].SetActive(active);
        }
    }

    private void UpdateAllSlots()
    {
        // Обновляем слоты сундука
        for (int i = 0; i < _storageSlots.Count && i < _currentStorage.Size; i++)
        {
            if (_storageSlots[i].IsActive)
                UpdateStorageSlot(i);
        }

        // Обновляем слоты инвентаря игрока
        for (int i = 0; i < _playerSlots.Count && i < _playerInventory.InventorySize; i++)
        {
            if (_playerSlots[i].IsActive)
                UpdatePlayerSlot(i);
        }
    }

    private void UpdateStorageSlot(int slotIndex)
    {
        if (slotIndex >= _storageSlots.Count) return;
        if (!_storageSlots[slotIndex].IsActive) return;

        string itemId = _currentStorage.Inventory.GetItemId(slotIndex);
        int amount = _currentStorage.Inventory.GetItemCount(slotIndex);
        Item item = _itemCatalog.GetItem(itemId);

        _storageSlots[slotIndex].SetItem(item, amount);
    }

    private void UpdatePlayerSlot(int slotIndex)
    {
        if (slotIndex >= _playerSlots.Count) return;
        if (!_playerSlots[slotIndex].IsActive) return;

        string itemId = _playerInventory.GetItemId(slotIndex);
        int amount = _playerInventory.GetItemCount(slotIndex);
        Item item = _itemCatalog.GetItem(itemId);

        _playerSlots[slotIndex].SetItem(item, amount);
    }

    private void ClearAllSlots()
    {
        foreach (StorageSlot slot in _storageSlots)
            slot.ClearSlot();
        foreach (StorageSlot slot in _playerSlots)
            slot.ClearSlot();
    }

    private void OnDestroy()
    {
        if (_currentStorage != null)
        {
            _currentStorage.Inventory.OnSlotChanged -= UpdateStorageSlot;
        }
        _playerInventory.OnSlotChanged -= UpdatePlayerSlot;
    }
}
using UnityEngine;
using VContainer;

public class Storage : MonoBehaviour
{
    [Inject] private IItemCatalog _catalog;
    [Inject] private IGameStateController _gameStateController;
    [Inject] private StorageUIManager _uiManager;

    [SerializeField] private int _size = 20;
    [SerializeField] private float _interactionRadius = 3f;
    [SerializeField] private KeyCode _interactionKey = KeyCode.F;

    private StorageInventory _inventory; 
    private bool _isOpen = false;
    private Transform _player;

    public int Size => _size;

    public StorageInventory Inventory => _inventory;

    private void Awake()
    {
        _inventory = new StorageInventory(_size, _catalog);

        PlayerEvents.OnPlayerSpawned += SetPlayer;
    }

    private void SetPlayer(Transform transform)
    {
        _player = transform;

    }

    private void Update()
    {
        if (_player == null) return;

        // Проверяем расстояние до игрока
        float distance = Vector2.Distance(transform.position, _player.position);

        if (distance <= _interactionRadius)
        {
            // Обработка нажатия
            if (Input.GetKeyDown(_interactionKey))
            {
                ToggleStorage();
            }
        }
    }

    public void ToggleStorage()
    {
        if (_isOpen)
            CloseStorage();
        else
            OpenStorage();
    }

    public void OpenStorage()
    {
        if (_isOpen) return;

        _isOpen = true;
        _gameStateController?.SwitchState(GameState.Inventory);
        _uiManager.OpenStorage(this);

    }

    public void CloseStorage()
    {
        if (!_isOpen) return;

        _isOpen = false;
        _gameStateController?.SwitchState(GameState.Exploring);
        _uiManager.CloseStorage();
    }

}

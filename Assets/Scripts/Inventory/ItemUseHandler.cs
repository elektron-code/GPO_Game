using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using VContainer;

public class ItemUseHandler : MonoBehaviour
{
    [Inject] private IGameInput _gameInput;
    [Inject] private IInventory _inventory;
    [Inject] private IItemCatalog _itemCatalog;
    [Inject] private HotbarSelectionManager _selectionManager;
    [Inject] private IGameStateController _gameStateController;
    [Inject] private ISFXPlayer _sfxPlayer;

    [SerializeField] public Animator Animator;

    /// <summary>
    /// Возвращает выбранный предмет инвентаря. 
    /// </summary>
    /// <returns></returns>
    private Item ActiveItem => _itemCatalog.GetItem(_inventory.GetItemId(_selectionManager.SelectedSlot));

    void Start()
    {
        InicializeInput();
    }

    /// <summary>
    /// Подписываемся на события клика ЛКМ и ПКМ.
    /// </summary>
    private void InicializeInput()
    {
        _gameInput.GetAction("Global_Input", "LeftClick").performed += OnLeftClickPerformed;
        _gameInput.GetAction("Global_Input", "RightClick").performed += OnRightClickPerformed;
    }

    private void OnDestroy()
    {
        _gameInput.GetAction("Global_Input", "LeftClick").performed -= OnLeftClickPerformed;
        _gameInput.GetAction("Global_Input", "RightClick").performed -= OnRightClickPerformed;
    }

    /// <summary>
    /// Обработка ЛКМ - Атака, добыча ресурсов.
    /// </summary>
    /// <param name="context"></param>
    private void OnLeftClickPerformed(InputAction.CallbackContext context)
    {
        //Если игрок сейчас не может атаковать (находится в инвентаре и т.д.)
        if (_gameStateController.CurrentState != GameState.Exploring) return;

        // Если нажали на UI элемент (хотбар, хп бар, и пр.) - клик не обрабатываем
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

        //Обрабатываем только при нажатии клавиши. 
        //Если не делать эту проверку, то код отработает дважды - при нажатии и отжатии клавиши.

        Item activeItem = ActiveItem;
        if (activeItem != null)
        {
            switch (activeItem.Type)
            {
                case ItemType.Resource:
                    //Debug.Log("Это не может атаковать.");
                    return;
                case ItemType.Weapon:
                    if(activeItem.PrimaryAction.CanPerform(gameObject))
                        activeItem.PrimaryAction.Perform(gameObject, _sfxPlayer);
                    return;
                case ItemType.Tool:
                    if (activeItem.PrimaryAction.CanPerform(gameObject))
                        activeItem.PrimaryAction.Perform(gameObject);
                    return;
                case ItemType.Ingredient:
                    Debug.Log("Это не может атаковать!");
                    return;
                default:
                    return;
            }
        }
        
    }

    /// <summary>
    /// Обработка ПКМ - Использование зелий, еды.
    /// </summary>
    /// <param name="context"></param>
    private void OnRightClickPerformed(InputAction.CallbackContext context)
    {
        //Если игрок сейчас не может атаковать (находится в инвентаре и т.д.)
        if (_gameStateController.CurrentState != GameState.Exploring) return;

        // Если нажали на UI элемент (хотбар, хп бар, и пр.) - клик не обрабатываем
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

        //Обрабатываем только при нажатии клавиши. 
        //Если не делать эту проверку, то код отработает дважды - при нажатии и отжатии клавиши.

        Item activeItem = ActiveItem;
        if (activeItem != null)
        {
            switch (activeItem.Type)
            {
                case ItemType.Resource:
                    Debug.Log("Это не может быть исспользовано.");
                    return;
                case ItemType.Weapon:
                    Debug.Log("Спецприём!");
                    return;
                case ItemType.Tool:
                    Debug.Log("Это так не может!");
                    return;
                case ItemType.Ingredient:
                    Debug.Log("Это тоже так не может");
                    return;
                case ItemType.Food:
                    if (activeItem.SecondaryAction.CanPerform(gameObject))
                    {
                        activeItem.SecondaryAction.Perform(gameObject, _sfxPlayer);
                        _inventory.RemoveItemAtSlot(_selectionManager.SelectedSlot, 1);
                    }
                    return;
                case ItemType.Potion:
                    if (activeItem.SecondaryAction.CanPerform(gameObject))
                    {
                        activeItem.SecondaryAction.Perform(gameObject, _sfxPlayer);
                        _inventory.RemoveItemAtSlot(_selectionManager.SelectedSlot, 1);
                    }
                    return;
                default:
                    return;
            }
        }
    }
}

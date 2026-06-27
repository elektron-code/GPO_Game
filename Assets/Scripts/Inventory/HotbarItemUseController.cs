using UnityEngine;
using UnityEngine.InputSystem;

public class HotbarItemUseController : MonoBehaviour
{
    [SerializeField] public Animator Animator;
    void Start()
    {
        InicializeInput();
    }

    /// <summary>
    /// Подписываемся на события клика ЛКМ и ПКМ.
    /// </summary>
    private void InicializeInput()
    {
        GameInput.Instance.GetAction("Global_Input", "LeftClick").performed += OnLeftClickPerformed;
        GameInput.Instance.GetAction("Global_Input", "RightClick").performed += OnRightClickPerformed;
    }

    private void OnDestroy()
    {
        GameInput.Instance.GetAction("Global_Input", "LeftClick").performed -= OnLeftClickPerformed;
        GameInput.Instance.GetAction("Global_Input", "RightClick").performed -= OnRightClickPerformed;
    }

    /// <summary>
    /// Обработка ЛКМ - Атака, добыча ресурсов.
    /// </summary>
    /// <param name="context"></param>
    private void OnLeftClickPerformed(InputAction.CallbackContext context)
    {
        //Если игрок сейчас не может атаковать (находится в инвентаре и т.д.)
        if (GameStateController.Instance.CurrentState != GameState.Exploring) return;
        
        //Обрабатываем только при нажатии клавиши. 
        //Если не делать эту проверку, то код отработает дважды - при нажатии и отжатии клавиши.
        
        Item activeItem = GetActiveItem();
        if (activeItem != null)
        {
            switch (activeItem.Type)
            {
                case ItemType.Resource:
                    Debug.Log("Это не может атаковать.");
                    return;
                case ItemType.Weapon:
                    activeItem.PrimaryAction.Perform(gameObject);

                    return;
                case ItemType.Tool:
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
        if (GameStateController.Instance.CurrentState != GameState.Exploring) return;
        
        //Обрабатываем только при нажатии клавиши. 
        //Если не делать эту проверку, то код отработает дважды - при нажатии и отжатии клавиши.

        Item activeItem = GetActiveItem();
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
                    activeItem.SecondaryAction.Perform(gameObject);
                    InventoryController.Instance.RemoveItemFromInventorySlot(HotbarSelectionManager.Instance.SelectedSlot, 1);
                    return;
                default:
                    return;
            }
        }
    }

    /// <summary>
    /// Возвращает выбранный предмет инвентаря. Null если слот пуст.
    /// </summary>
    /// <returns></returns>
    private Item GetActiveItem()
    {
        return ItemCatalog.Instance.GetItem(InventoryController.Instance.GetItemIdFromSlot
            (HotbarSelectionManager.Instance.SelectedSlot));
    }
}

using UnityEngine;
using UnityEngine.InputSystem;

public class HotbarItemUseController : MonoBehaviour
{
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
    }

    private void OnDestroy()
    {
        GameInput.Instance.GetAction("Global_Input", "LeftClick").performed -= OnLeftClickPerformed;
    }

    /// <summary>
    /// Обработка ЛКМ - Атака, добыча ресурсов.
    /// </summary>
    /// <param name="context"></param>
    private void OnLeftClickPerformed(InputAction.CallbackContext context)
    {
        Debug.Log("Left Click!");
        Item activeItem = GetActiveItem();
        if (activeItem != null)
        {
            switch (activeItem.Type)
            {
                case ItemType.Resource:
                    return;
                case ItemType.Weapon:
                    return ;
                case ItemType.Tool:
                    return;
                case ItemType.Ingredient:
                    return ;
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
        Item activeItem = GetActiveItem();
        if (activeItem != null)
        {
            switch (activeItem.Type)
            {
                case ItemType.Resource:
                    return;
                case ItemType.Weapon:
                    return;
                case ItemType.Tool:
                    return;
                case ItemType.Ingredient:
                    return;
                default:
                    return;
            }
        }
        Debug.Log("Right Click!");
    }

    /// <summary>
    /// Возвращает выбранный предмет инвентаря. Null если слот пуст.
    /// </summary>
    /// <returns></returns>
    private Item GetActiveItem()
    {
        return ItemController.Instance.GetItem(InventoryController.Instance.GetItemIdFromSlot
            (HotbarController.Instance.SelectedSlot));
    }
}

using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Контроллер контекстного меню.
/// </summary>
public class ContextMenuController : MonoBehaviour, IPointerClickHandler, IPointerExitHandler
{
    [SerializeField] private GameObject _contextMenuPanel; // ItemsContextMenu
    //[SerializeField] public GameObject clickedSlot;

    /// <summary>
    /// Добавляет меню как дочерний объект.
    /// </summary>
    /// <param name="eventData"></param>
    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            //clickedSlot = eventData.pointerCurrentRaycast.gameObject;
            _contextMenuPanel.transform.position = eventData.position;
            _contextMenuPanel.SetActive(true);
            transform.SetAsLastSibling();
            _contextMenuPanel.transform.SetParent(transform);
        }
    }

    /// <summary>
    /// Убирает контекстное меню при покидании курсором мыши области предмета.
    /// </summary>
    /// <param name="eventData"></param>
    public void OnPointerExit(PointerEventData eventData)
    {
        CloseMenu();
    }

    public void CloseMenu()
    {
        _contextMenuPanel.SetActive(false);
    }
}
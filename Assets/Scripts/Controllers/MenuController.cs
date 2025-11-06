using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Управляет открытием и закрытием меню.
/// </summary>
public class MenuController : MonoBehaviour
{
    /// <summary>
    /// Имя Action Map, где находится действие "ToggleMenu".
    /// </summary>
    private string _actionMapName = "UI"; 

    /// <summary>
    /// Имя действия для открытия инвентаря.
    /// </summary> 
    private string _inventoryActionName = "ToggleMenu";

    /// <summary>
    /// Имя действия для открытия карты.
    /// </summary>
    private string _mapActionName = "ToggleMap";

    /// <summary>
    /// Индекс вкладки инвентаря.
    /// </summary>
    private int _inventoryTabIndex = 0;

    /// <summary>
    /// Индекс вкладки карты.
    /// </summary>
    private int _mapTabIndex = 1;

    /// <summary>
    /// Флаг, показывающий, открыто ли меню.
    /// </summary>
    private bool _isMenuOpen = false;

    /// <summary>
    /// Ссылка на GameObject меню.
    /// </summary>
    [SerializeField] private GameObject MenuCanvas;

    /// <summary>
    /// Ссылка на TabsCoontroller.
    /// </summary>
    [SerializeField] private TabsController TabsController;

    /// <summary>
    /// Ссылка на GameObject хотбара..
    /// </summary>
    [SerializeField] private GameObject HotbarPanel;

    /// <summary>
    /// Точка доступа к состоянию меню.
    /// </summary>
    public bool IsMenuOpen { get { return _isMenuOpen; } }

    private void Start()
    {
        MenuCanvas.SetActive(false);
    }

    /// <summary>
    /// Подписывается на событие 'performed' действия, указанного в actionMapName и actionName,
    /// для открытия/закрытия меню.
    /// </summary>
    private void OnEnable()
    {
        GameInput.Instance.GetAction(_actionMapName, _inventoryActionName).performed += OnToggleInventory;
        GameInput.Instance.GetAction(_actionMapName, _mapActionName).performed += OnToggleMap;
    }

    /// <summary>
    /// Отписывается от события 'performed' действия, указанного в actionMapName и actionName,
    /// чтобы избежать утечек памяти и нежелательного поведения при отключении объекта.
    /// </summary>
    private void OnDisable()
    {
        GameInput.Instance.GetAction(_actionMapName, _inventoryActionName).performed -= OnToggleInventory;
        GameInput.Instance.GetAction(_actionMapName, _mapActionName).performed -= OnToggleMap;
    }

    private void OnToggleInventory(InputAction.CallbackContext context)
    {
        ToggleMenu(_inventoryTabIndex);
    }

    private void OnToggleMap(InputAction.CallbackContext context)
    {
        ToggleMenu(_mapTabIndex);
    }

    /// <summary>
    /// Переключает видимость меню (включает или выключает).
    /// </summary>
    /// <param name="context">Контекст действия (не используется).</param>
    private void ToggleMenu(int tabIndex)
    {
        _isMenuOpen = !_isMenuOpen; 

        if (_isMenuOpen)
        {
            HotbarPanel.SetActive(false);

            MenuCanvas.SetActive(true);
            TabsController.ActivateTab(tabIndex);
            Time.timeScale = 0;
        }
        else
        {
            HotbarPanel.SetActive(true);

            MenuCanvas.SetActive(false);
            Time.timeScale = 1;
        }
        InventoryController.Instance.ReturnCursorItemToInventory();
    }
}
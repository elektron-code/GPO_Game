using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    /// <summary>
    /// Ссылка на GameObject меню.
    /// </summary>
    [SerializeField] private GameObject MenuCanvas;

    /// <summary>
    /// Ссылка на TabsCoontroller.
    /// </summary>
    [SerializeField] private TabsController _tabsController;

    /// <summary>
    /// Ссылка на GameObject хотбара.
    /// </summary>
    [SerializeField] private GameObject _hotbarPanel;
    
    /// <summary>
    /// Ссылка на GameObject хотбара..
    /// </summary>
    [SerializeField] private InventoryPagesController _inventoryPagesController;

    /// <summary>
    /// Имя Action Map, где находится действие "ToggleMenu".
    /// </summary>
    private string _actionMapName = "UI";

    /// <summary>
    /// Имя действия для открытия инвентаря.
    /// </summary> 
    private string _inventoryActionName = "ToggleInventory";

    /// <summary>
    /// Имя действия для открытия карты.
    /// </summary>
    private string _mapActionName = "ToggleMap";

    /// <summary>
    /// Имя действия для открытия меню.
    /// </summary> 
    private string _menuActionName = "ToggleMenu";

    /// <summary>
    /// Индекс вкладки инвентаря.
    /// </summary>
    private int _inventoryTabIndex = 0;

    /// <summary>
    /// Индекс вкладки карты.
    /// </summary>
    private int _mapTabIndex = 1;

    /// <summary>
    /// Индекс вкладки меню.
    /// </summary>
    private int _menuTabIndex = 2;

    /// <summary>
    /// Флаг, показывающий, открыто ли меню.
    /// </summary>
    private bool _isMenuOpen = false; 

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
        GameInput.Instance.GetAction(_actionMapName, _menuActionName).performed += OnToggleMenu;
    }

    /// <summary>
    /// Отписывается от события 'performed' действия, указанного в actionMapName и actionName,
    /// чтобы избежать утечек памяти и нежелательного поведения при отключении объекта.
    /// </summary>
    private void OnDisable()
    {
        if (GameInput.Instance == null) return; 

        GameInput.Instance.GetAction(_actionMapName, _inventoryActionName).performed -= OnToggleInventory;
        GameInput.Instance.GetAction(_actionMapName, _mapActionName).performed -= OnToggleMap;
        GameInput.Instance.GetAction(_actionMapName, _menuActionName).performed -= OnToggleMenu;
    }


    private void OnToggleInventory(InputAction.CallbackContext context)
    {
        ToggleMenu(_inventoryTabIndex);
        if (_inventoryPagesController.ActiveTabNo != 0)
        {
            _inventoryPagesController.SetActiveTab(0);
        }
    }

    private void OnToggleMap(InputAction.CallbackContext context)
    {
        ToggleMenu(_mapTabIndex);
    }

    private void OnToggleMenu(InputAction.CallbackContext context)
    {
        ToggleMenu(_menuTabIndex);
    }

    /// <summary>
    /// Переключает видимость меню (включает или выключает).
    /// </summary>
    /// <param name="context">Контекст действия (не используется).</param>
    private void ToggleMenu(int tabIndex)
    {
        _isMenuOpen = !_isMenuOpen; 

        if (_isMenuOpen || _tabsController.getActivateTab() != tabIndex)
        {
            _hotbarPanel.SetActive(false);

            MenuCanvas.SetActive(true);
            _tabsController.SetActiveTab(tabIndex);
            Time.timeScale = 0;
        }
        else
        {
            _hotbarPanel.SetActive(true);

            MenuCanvas.SetActive(false);
            Time.timeScale = 1;
        }
        InventoryController.Instance.ReturnCursorItemToInventory();
    }

    public bool IsMenuOpen { get { return _isMenuOpen; } }

    public void ContinueGame()
    {
        _isMenuOpen = false;
        MenuCanvas.SetActive(false);
        Time.timeScale = 1;
    }

    public void ExitGame()
    {
        _isMenuOpen = false;
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 2);
    }
}
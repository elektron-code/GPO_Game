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
    /// Ссылка на объект, переключающий вкладки (крафт, экипировка) внутри инвентаря.
    /// </summary>
    [SerializeField] private InventoryPagesController _inventoryPagesController;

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

    private int _activeTab;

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
        GameInput.Instance.GetAction("Player", "ToggleInventory").performed += OnToggleInventory;
        GameInput.Instance.GetAction("Player", "ToggleMap").performed += OnToggleMap;
        GameInput.Instance.GetAction("Player", "ToggleMenu").performed += OnToggleMenu;
        GameInput.Instance.GetAction("Inventory", "CloseInventory").performed += ClosePage;
        GameInput.Instance.GetAction("Map", "CloseMap").performed += ClosePage;
        GameInput.Instance.GetAction("InGameMenu", "CloseInGameMenu").performed += ClosePage;
    }

    /// <summary>
    /// Отписывается от события 'performed' действия, указанного в actionMapName и actionName,
    /// чтобы избежать утечек памяти и нежелательного поведения при отключении объекта.
    /// </summary>
    private void OnDisable()
    {
        GameInput.Instance.GetAction("Player", "ToggleInventory").performed -= OnToggleInventory;
        GameInput.Instance.GetAction("Player", "ToggleMap").performed -= OnToggleMap;
        GameInput.Instance.GetAction("Player", "ToggleMenu").performed -= OnToggleMenu;
        GameInput.Instance.GetAction("Inventory", "CloseInventory").performed -= ClosePage;
        GameInput.Instance.GetAction("Map", "CloseMap").performed -= ClosePage;
        GameInput.Instance.GetAction("InGameMenu", "CloseInGameMenu").performed -= ClosePage;
    }


    private void OnToggleInventory(InputAction.CallbackContext context)
    {
        ToggleMenu(_inventoryTabIndex);
        if (_inventoryPagesController.ActiveTabNo != 0)
        {
            _inventoryPagesController.SetActiveTab(0);
        }
        GameStateController.Instance.SwitchState(GameState.Inventory);
    }

    private void OnToggleMap(InputAction.CallbackContext context)
    {
        ToggleMenu(_mapTabIndex);
        GameStateController.Instance.SwitchState(GameState.Map);
    }

    private void OnToggleMenu(InputAction.CallbackContext context)
    {
        ToggleMenu(_menuTabIndex);
        GameStateController.Instance.SwitchState(GameState.InGameMenu);
    }

    private void ClosePage(InputAction.CallbackContext context)
    {
        CloseMenu();
        GameStateController.Instance.SwitchState(GameState.Exploring);
    }

    /// <summary>
    /// Переключает видимость вкладок (включает или выключает).
    /// </summary>
    /// <param name="context">Контекст действия (не используется).</param>
    private void ToggleMenu(int tabIndex)
    {
        if (_isMenuOpen)
        {
            return;
        }
        else if (!_isMenuOpen || _tabsController.getActiveTab() != tabIndex)
        {
            _hotbarPanel.SetActive(false);

            MenuCanvas.SetActive(true);
            _tabsController.SetActiveTab(tabIndex);
            _activeTab = tabIndex;
        }
    }

    private void CloseMenu()
    {
        //if (_isMenuOpen)
        //{
            _hotbarPanel.SetActive(true);

            MenuCanvas.SetActive(false);
             
            if (_activeTab == 0) //если инвентарь, то открепляем перетаскиваемый предмет.
            {
                InventoryController.Instance.ReturnCursorItemToInventory();
            }

            _activeTab = -1;

            _isMenuOpen = false;
        //}
        
    }

    public bool IsMenuOpen { get { return _isMenuOpen; } }

    public void ContinueGame()
    {
        _isMenuOpen = false;
        MenuCanvas.SetActive(false);
    }

    public void ExitGame()
    {
        _isMenuOpen = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 2);
    }
}
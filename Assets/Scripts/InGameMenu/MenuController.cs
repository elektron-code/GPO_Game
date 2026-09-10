using UnityEngine;
using UnityEngine.InputSystem;
using VContainer;

public class MenuController : MonoBehaviour
{
    [Inject] private IGameStateController _gameStateController;
    [Inject] private ITooltipService _toolTipService;
    [Inject] private IGameInput _gameInput;
    [Inject] private ItemDropHandler _dropHandler;
    [Inject] private InventoryPagesController _inventoryPagesController;

    /// <summary>
    /// Ссылка на GameObject меню.
    /// </summary>
    [SerializeField] 
    private GameObject MenuCanvas;

    /// <summary>
    /// Ссылка на TabsCoontroller.
    /// </summary>
    [SerializeField] 
    private TabsController _tabsController;

    /// <summary>
    /// Ссылка на GameObject хотбара.
    /// </summary>
    [SerializeField] 
    private GameObject _hotbarPanel;

    /// <summary>
    /// Индекс вкладки инвентаря.
    /// </summary>
    private int _inventoryTabIndex = 0;

    /// <summary>
    /// Индекс вкладки карты.
    /// </summary>
    private int _mapTabIndex = 1;

    /// <summary>
    /// Индекс вкладки внутриигрового меню.
    /// </summary>
    private int _menuTabIndex = 2;

    /// <summary>
    /// Флаг, показывающий, открыто ли меню.
    /// </summary>
    private bool _isMenuOpen = false;

    private int _activeTab;

    public bool IsMenuOpen => _isMenuOpen;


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
        _gameInput.GetAction("Player", "ToggleInventory").performed += OnToggleInventory;
        _gameInput.GetAction("Player", "ToggleMap").performed += OnToggleMap;
        _gameInput.GetAction("Player", "ToggleMenu").performed += OnToggleMenu;
        _gameInput.GetAction("Inventory", "CloseInventory").performed += ClosePage;
        _gameInput.GetAction("Map", "CloseMap").performed += ClosePage;
        _gameInput.GetAction("InGameMenu", "CloseInGameMenu").performed += ClosePage;
    }

    /// <summary>
    /// Отписывается от события 'performed' действия, указанного в actionMapName и actionName,
    /// чтобы избежать утечек памяти и нежелательного поведения при отключении объекта.
    /// </summary>
    private void OnDisable()
    {
        _gameInput.GetAction("Player", "ToggleInventory").performed -= OnToggleInventory;
        _gameInput.GetAction("Player", "ToggleMap").performed -= OnToggleMap;
        _gameInput.GetAction("Player", "ToggleMenu").performed -= OnToggleMenu;
        _gameInput.GetAction("Inventory", "CloseInventory").performed -= ClosePage;
        _gameInput.GetAction("Map", "CloseMap").performed -= ClosePage;
        _gameInput.GetAction("InGameMenu", "CloseInGameMenu").performed -= ClosePage;
    }


    private void OnToggleInventory(InputAction.CallbackContext context)
    {
        ToggleMenu(_inventoryTabIndex);
        if (_inventoryPagesController.ActiveTabNo != 0)
        {
            _inventoryPagesController.SetActiveTab(0);
        }
        _gameStateController.SwitchState(GameState.Inventory);
    }

    private void OnToggleMap(InputAction.CallbackContext context)
    {
        ToggleMenu(_mapTabIndex);
        _gameStateController.SwitchState(GameState.Map);
    }

    private void OnToggleMenu(InputAction.CallbackContext context)
    {
        ToggleMenu(_menuTabIndex);
        _gameStateController.SwitchState(GameState.InGameMenu);
    }

    private void ClosePage(InputAction.CallbackContext context)
    {
        AlchemyController.Instance.ReturnAllItemsToInventory();

        CloseMenu();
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

    public void CloseMenu()
    {
        if (_activeTab == 0) //если инвентарь, то открепляем перетаскиваемый предмет.
        {
            _dropHandler.ReturnCursorItemToInventory();
        }

        //Скрываем активную вкладку и сбрасываем "флаг"
        _tabsController.SetActiveTab(_activeTab, false);
        _activeTab = -1;

        _gameStateController.SwitchState(GameState.Exploring);

        _hotbarPanel.SetActive(true);

        MenuCanvas.SetActive(false);
             
        _toolTipService.HideTooltip();

        _activeTab = -1;

        _isMenuOpen = false;
    }

}
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer;

/// <summary>
/// Управляет переключением активного слота хотбара.
/// </summary>
public class HotbarSelectionManager : MonoBehaviour
{
    private IGameInput _gameInput;
    private MenuController _menuController;

    /// <summary>
    /// Список слотов.
    /// </summary>
    public List<HotbarSlot> HotbarSlots;

    /// <summary>
    /// Текущий выбранный слот.
    /// </summary>
    public int SelectedSlot = 0;

    /// <summary>
    /// Для обратной совместимости.
    /// </summary>
    public static HotbarSelectionManager Instance { get; private set; }

    [Inject]
    public void Construct(IGameInput gameInput, 
                          MenuController menuController, 
                          InventoryUIManager inventoryUIManager)
    {
        _gameInput = gameInput;
        _menuController = menuController;

        HotbarSlots = inventoryUIManager.HotbarSlots;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    private void OnEnable()
    {
        _gameInput.GetAction("Player", "ToggleHotbar").performed += OnHotbarPressed;
        _gameInput.GetAction("Player", "ScrollWheel").performed += OnScrollHotbar;
        UpdateSelectionVisual();
    }

    private void OnDisable()
    {
        var toggleAction = _gameInput?.GetAction("Player", "ToggleHotbar");
        if (toggleAction != null)
        {
            toggleAction.performed -= OnHotbarPressed;
        }

        var scrollAction = _gameInput?.GetAction("Player", "ScrollWheel");
        if (scrollAction != null)
        {
            scrollAction.performed -= OnScrollHotbar;
        }
    }

    /// <summary>
    /// Обрабатывает нажатие клавиш клавиатуры.
    /// </summary>
    /// <param name="context"></param>
    private void OnHotbarPressed(InputAction.CallbackContext context)
    {
        // Фильтруем только нажатия (значение > 0), игнорируем отпускания (значение = 0)
        if (context.ReadValue<float>() > 0.1f)
        {
            var control = context.control;

            int newIndex = control.name switch
            {
                "1" => 0,
                "2" => 1,
                "3" => 2,
                "4" => 3,
                "5" => 4,
                "6" => 5,
                "7" => 6,
                "8" => 7,
                "9" => 8,
                "0" => 9,
                _ => SelectedSlot
            };
            SelectSlot(newIndex);
        }
    }

    /// <summary>
    /// Обрабатывает скролл колёсика мыши.
    /// </summary>
    /// <param name="context"></param>
    private void OnScrollHotbar(InputAction.CallbackContext context)
    {
        if (_menuController.IsMenuOpen) return;

        float scroll = context.ReadValue<Vector2>().y;

        // Игнорируем очень маленькие значения (шум)
        if (Mathf.Abs(scroll) < 0.1f) return;

        int direction = Mathf.RoundToInt(Mathf.Sign(scroll));
        int newIndex = SelectedSlot - direction; // минус потому что скролл "вверх" обычно уменьшает индекс

        // Зацикливаем
        if (newIndex < 0)
            newIndex = HotbarSlots.Count - 1;
        else if (newIndex >= HotbarSlots.Count)
            newIndex = 0;

        SelectSlot(newIndex);
    }

    /// <summary>
    /// Обновляет активный селектор.
    /// </summary>
    private void UpdateSelectionVisual()
    {
        for (int i = 0; i < HotbarSlots.Count; i++)
        {
            HotbarSlots[i].SelectorImage.enabled = SelectedSlot == i ? true : false;
        }
    }

    /// <summary>
    /// Управляет переключением активного слота.
    /// </summary>
    /// <param name="index"></param>
    public void SelectSlot(int index)
    {
        if (SelectedSlot == index || _menuController.IsMenuOpen)
        {
            return;
        }
        SelectedSlot = index;
        UpdateSelectionVisual();
    }
}

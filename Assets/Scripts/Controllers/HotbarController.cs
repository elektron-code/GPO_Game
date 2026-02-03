using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Управляет слотами хотбара.
/// </summary>
public class HotbarController : MonoBehaviour
{
    /// <summary>
    /// Список слотов.
    /// </summary>
    public List<HotbarSlot> HotbarSlots;

    /// <summary>
    /// Текущий выбранный слот.
    /// </summary>
    public int SelectedSlot = 0;

    /// <summary>
    /// Глобальная точка доступа к <see cref="HotbarController"/>.
    /// </summary>
    public static HotbarController Instance { get; private set; }

    /// <summary>
    /// Ссылка на <see cref="MenuController"/>.
    /// </summary>
    [SerializeField] private MenuController _menuController;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject); // Сохраняем между сценами
        }
    }

    private void OnEnable()
    {
        GameInput.Instance.GetAction("Player", "ToggleHotbar").performed += OnHotbarPressed;
        GameInput.Instance.GetAction("Player", "ScrollWheel").performed += OnScrollHotbar;
        UpdateSelectionVisual();
    }

    private void OnDisable()
    {
        var toggleAction = GameInput.Instance?.GetAction("UI", "ToggleHotbar");
        if (toggleAction != null)
        {
            toggleAction.performed -= OnHotbarPressed;
        }

        var scrollAction = GameInput.Instance?.GetAction("UI", "ScrollWheel");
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
            SetSelectedIndex(newIndex);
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

        SetSelectedIndex(newIndex);
    }

    /// <summary>
    /// Управляет переключением активного слота.
    /// </summary>
    /// <param name="index"></param>
    public void SetSelectedIndex(int index)
    {
        if (SelectedSlot == index || _menuController.IsMenuOpen)
        {
            return;
        }
        SelectedSlot = index;
        UpdateSelectionVisual();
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
}

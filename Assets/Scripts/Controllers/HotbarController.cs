using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class HotbarController : MonoBehaviour
{
    public List<HotbarSlot> HotbarSlots;

    private int currentIndex = 0;

    public static HotbarController Instance { get; private set; }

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
        GameInput.Instance.GetAction("UI", "ToggleHotbar").performed += OnHotbarPressed;
        GameInput.Instance.GetAction("UI", "ScrollWheel").performed += OnScrollHotbar;
        UpdateSelectionVisual();
    }

    private void OnDisable()
    {
        GameInput.Instance.GetAction("UI", "ToggleHotbar").performed -= OnHotbarPressed;
        GameInput.Instance.GetAction("UI", "ScrollWheel").performed -= OnScrollHotbar;
    }

    private void OnHotbarPressed(InputAction.CallbackContext context)
    {
        var control = context.control;

        // Определяем индекс по нажатой клавише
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
            _ => currentIndex
        };

        SetSelectedIndex(newIndex);
    }

    private void SetSelectedIndex(int index)
    {
        if (currentIndex == index)
        {
            return;
        }
        currentIndex = index;
        UpdateSelectionVisual();
        Debug.Log($"Selected hotbar slot: {currentIndex + 1}");
    }

    private void UpdateSelectionVisual()
    {
        for (int i = 0; i < HotbarSlots.Count; i++)
        {
            HotbarSlots[i].SelectorImage.enabled = currentIndex == i ? true : false;
        }
    }

    private void OnScrollHotbar(InputAction.CallbackContext context)
    {
        float scroll = context.ReadValue<Vector2>().y;
        int direction = scroll > 0 ? -1 : 1;

        int newIndex = currentIndex + direction;
        if (newIndex < 0) newIndex = HotbarSlots.Count - 1;
        if (newIndex >= HotbarSlots.Count) newIndex = 0;

        SetSelectedIndex(newIndex);
    }
}

using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Управляет отображением подсказок о предмете в инвентаре.
/// </summary>
public class TooltipController : MonoBehaviour
{
    /// <summary>
    /// Ссылка на GameObject подсказки.
    /// </summary>
    [SerializeField]
    private GameObject _tooltip;

    /// <summary>
    /// Ссылка на текст подсказки.
    /// </summary>
    [SerializeField]
    private TextMeshProUGUI _itemNameText;

    /// <summary>
    /// Ссылка на текст подсказки.
    /// </summary>
    [SerializeField]
    private TextMeshProUGUI _itemDescriptionText;

    /// <summary>
    /// Отступ от курсора.
    /// </summary>
    [SerializeField]
    private Vector2 _cursorOffset = new Vector2(20f, -20f);

    /// <summary>
    /// Корутина для управления передвижением подсказки.
    /// </summary>
    private Coroutine _followCursorCoroutine;

    /// <summary>
    /// Кэшированный RectTransform подсказки для оптимизации.
    /// </summary>
    private RectTransform _tooltipRect;

    /// <summary>
    /// Глобальная точка доступа к <see cref="TooltipController"/>.
    /// </summary>
    public static TooltipController Instance;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
            _tooltipRect = _tooltip.GetComponent<RectTransform>();
        }
    }

    /// <summary>
    /// Управляет перемещением подсказки за курсором с проверкой границ.
    /// </summary>
    private System.Collections.IEnumerator FollowCursor()
    {
        while (_tooltip.activeInHierarchy)
        {
            // Даем время на обновление Layout, чтобы размеры подсказки стали актуальными
            yield return null;

            // Получаем желаемую позицию (курсор + отступ)
            Vector2 desiredPosition = (Vector2)Input.mousePosition + _cursorOffset;

            // Корректируем позицию с учетом границ экрана
            Vector2 finalPosition = GetValidPosition(desiredPosition);

            _tooltip.transform.position = finalPosition;

            yield return null;
        }
    }

    /// <summary>
    /// Вычисляет валидную позицию, чтобы подсказка не выходила за границы экрана.
    /// </summary>
    private Vector2 GetValidPosition(Vector2 desiredPosition)
    {
        // Получаем размеры подсказки
        float tooltipWidth = _tooltipRect.rect.width;
        float tooltipHeight = _tooltipRect.rect.height;

        // Получаем границы экрана в координатах экрана
        float screenWidth = Screen.width;
        float screenHeight = Screen.height;

        Vector2 finalPosition = desiredPosition;

        // Проверка правого края
        if (finalPosition.x + tooltipWidth > screenWidth)
        {
            finalPosition.x = screenWidth - tooltipWidth;
        }

        // Проверка левого края
        if (finalPosition.x < 0)
        {
            finalPosition.x = 0;
        }

        // Проверка верхнего края
        if (finalPosition.y + tooltipHeight > screenHeight)
        {
            finalPosition.y = screenHeight - tooltipHeight;
        }

        // Проверка нижнего края
        if (finalPosition.y < 0)
        {
            finalPosition.y = 0;
        }

        return finalPosition;
    }

    /// <summary>
    /// Отображает подсказку.
    /// </summary>
    public void ShowTooltip(Item item)
    {
        if (item == null) return;

        // Устанавливаем текст
        _itemNameText.text = item.Name;
        _itemDescriptionText.text = item.Description + GetDescription(item);

        // Активируем подсказку
        _tooltip.SetActive(true);

        // Принудительно обновляем Layout, чтобы размеры стали актуальными
        LayoutRebuilder.ForceRebuildLayoutImmediate(_tooltipRect);

        // Запускаем корутину для следования за курсором
        if (_followCursorCoroutine != null)
            StopCoroutine(_followCursorCoroutine);
        _followCursorCoroutine = StartCoroutine(FollowCursor());
    }

    private string GetDescription(Item item)
    {
        if (item is Ingredient ingredient)
        {
            return "\nАтрибут: " + ingredient.Attribute.ToString();
        }
        else if (item is Potion potion)
        {
            return "\nСила эффекта: " + potion.GetPotionEffect.Power + "\nДлительность: " + potion.GetPotionEffect.GetDuration;
        }
        return "";
    }

    /// <summary>
    /// Скрывает подсказку.
    /// </summary>
    public void HideTooltip()
    {
        _tooltip.SetActive(false);
    }
}
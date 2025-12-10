using Newtonsoft.Json.Serialization;
using TMPro;
using Unity.VisualScripting.ReorderableList;
using UnityEngine;

/// <summary>
/// Управляет отображением подсказок о предмете в инвентаре.
/// </summary>
public class TooltipController : MonoBehaviour
{
    /// <summary>
    /// Ссылка на GameObject подсказки.
    /// </summary>
    [SerializeField] private GameObject _tooltip;

    /// <summary>
    /// Ссылка на тект подсказки.
    /// </summary>
    [SerializeField] private TextMeshProUGUI _itemNameText;

    /// <summary>
    /// Корутина для управления передвижением подсказки.
    /// </summary>
    private Coroutine _followCursorCoroutine;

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
            DontDestroyOnLoad(this.gameObject); // Сохраняем между сценами
        }
    }

    /// <summary>
    /// Управляет перемещением подсказки за курсором.
    /// </summary>
    /// <returns></returns>
    private System.Collections.IEnumerator FollowCursor()
    {
        while (_tooltip.activeInHierarchy)
        {
            _tooltip.transform.position = (Vector2)Input.mousePosition;
            yield return null; // Ждем следующий кадр
        }
    }

    /// <summary>
    /// Отображает подсказку.
    /// </summary>
    /// <param name="item"></param>
    public void ShowTooltip(Item item)
    {
        if (item == null) return;

        _itemNameText.text = item.Name;

        _tooltip.SetActive(true);

        // Запускаем корутину для следования за курсором
        if (_followCursorCoroutine != null)
            StopCoroutine(_followCursorCoroutine);
        _followCursorCoroutine = StartCoroutine(FollowCursor());
    }

    public void ShowExtendedTooltip(Item item, string line)
    {
        if (item == null) return;

        _itemNameText.text = item.Name + "\n";

        if (item.Type == ItemType.Ingredient)
        {
            _itemNameText.text += "Attributes:\n" + line;
        }

        _tooltip.SetActive(true);

        // Запускаем корутину для следования за курсором
        if (_followCursorCoroutine != null)
            StopCoroutine(_followCursorCoroutine);
        _followCursorCoroutine = StartCoroutine(FollowCursor());
    }

    /// <summary>
    /// Скрывает подсказку.
    /// </summary>
    public void HideTooltip()
    {
        _tooltip.SetActive(false);
    }
}

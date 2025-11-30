using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Управляет открытием и закрытием списка.
/// </summary>
public class ActiveQuestsListController : MonoBehaviour
{
    /// <summary>
    /// Имя Action Map, где находится действие "ToggleActiveQuestsList".
    /// </summary>
    private string _actionMapName = "UI";

    /// <summary>
    /// Имя действия для открытия списка.
    /// </summary>
    private string _activeQuestsListActionName = "ToggleActiveQuestsList";

    /// <summary>
    /// Флаг для открытия списка.
    /// </summary>
    private bool _isListOpen = false;

    /// <summary>
    /// Ссылка на gameObject списка.
    /// </summary>
    [SerializeField] private GameObject ListCanvas;

    /// <summary>
    /// Точка доступа к состоянию списка.
    /// </summary>
    public bool IsListOpen { get { return _isListOpen; } }

    private void Start()
    {
        ListCanvas.SetActive(false);
    }

    /// <summary>
    /// Подписывается на событие 'performed' действия, указанного в actionMapName и actionName,
    /// для открытия/закрытия меню.
    /// </summary>
    private void OnEnable()
    {
        GameInput.Instance.GetAction(_actionMapName, _activeQuestsListActionName).performed += OnToggleQuestsList;
    }

    /// <summary>
    /// Отписывается от события 'performed' действия, указанного в actionMapName и actionName,
    /// чтобы избежать утечек памяти и нежелательного поведения при отключении объекта.
    /// </summary>
    private void OnDisable()
    {
        GameInput.Instance.GetAction(_actionMapName, _activeQuestsListActionName).performed -= OnToggleQuestsList;
    }

    private void OnToggleQuestsList(InputAction.CallbackContext context)
    {
        ToggleList();
    }

    /// <summary>
    /// Переключает видимость списка.
    /// </summary>
    private void ToggleList()
    {
        _isListOpen = !_isListOpen;
        if (_isListOpen)
        {
            ListCanvas.SetActive(true);
            Time.timeScale = 0f;
        }
        else
        {
            ListCanvas.SetActive(false);
            Time.timeScale = 1f;

        }
    }
}

using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Управляет открытием и закрытием списка.
/// </summary>
public class ActiveQuestsListController : MonoBehaviour
{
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
        GameInput.Instance.GetAction("Player", "ToggleActiveQuestsList").performed += OnToggleQuestsList;
        GameInput.Instance.GetAction("QuestBoard", "CloseQuestBoard").performed += OnToggleQuestsList;
    }

    /// <summary>
    /// Отписывается от события 'performed' действия, указанного в actionMapName и actionName,
    /// чтобы избежать утечек памяти и нежелательного поведения при отключении объекта.
    /// </summary>
    private void OnDisable()
    {
        GameInput.Instance.GetAction("Player", "ToggleActiveQuestsList").performed -= OnToggleQuestsList;
        GameInput.Instance.GetAction("QuestBoard", "CloseQuestBoard").performed -= OnToggleQuestsList;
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
            GameStateController.Instance.SwitchState(GameState.QuestBoard);
        }
        else
        {
            ListCanvas.SetActive(false);
            GameStateController.Instance.SwitchState(GameState.Exploring);
        }
    }
}

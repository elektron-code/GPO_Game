using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Unity.VisualScripting;

/// <summary>
/// Определяет поведение при нажатии на кнопку квеста.
/// </summary>
public class QuestButton : MonoBehaviour, IPointerClickHandler
{
    /// <summary>
    /// Название квеста.
    /// </summary>
    [SerializeField] private TMP_Text _questName;

    /// <summary>
    /// Описание квеста.
    /// </summary>
    private TMP_Text _questDescription;

    private TMP_Text _questDetails;

    /// <summary>
    /// Объект квеста.
    /// </summary>
    private QuestBase _quest;

    private void Start()
    {
        Transform questDetailsParent = GameObject.Find("Backing").transform;

        _questDescription = questDetailsParent.Find("QuestDescription").GetComponent<TMP_Text>();

        _questDetails = questDetailsParent.Find("QuestDetails").GetComponent<TMP_Text>();
    }

    /// <summary>
    /// Инициализирует объект квеста.
    /// </summary>
    /// <param name="quest">объект QuestBase.</param>
    public void Initialize(QuestBase quest)
    {
        // Просто сохраняем ссылку на оригинальный квест
        _quest = quest;

        // Заполняем UI элементы данными из оригинала
        if (_questName != null)
        {
            _questName.text = quest.QuestName;
        }
        else
        {
            Debug.LogWarning("QuestButton: _questName не назначен в инспекторе");
        }

        // Если есть поле для описания в кнопке - заполняем его
        if (_questDescription != null)
        {
            _questDescription.text = quest.QuestDescription;
        }

        if (_questDetails != null)
        {
            _questDetails.text = quest.GetProgressString();
        }

        Debug.Log($"QuestButton инициализирован: {quest.QuestName}");
    }

    public QuestBase GetQuest()
    {
        return _quest;
    }

    /// <summary>
    /// Обновляет описание квеста при нажатии на кнопку квеста.
    /// </summary>
    /// <param name="eventData"></param>
    public void OnPointerClick(PointerEventData eventData)
    {
        //_questDescription.text = _quest.QuestDescription;
        
        if (_questDescription != null)
        {
            _questDescription.text = _quest.QuestDescription;
        }
        if (_questDetails != null)
        {
            _questDetails.text = _quest.GetProgressString();
        }
        else
        {
            Debug.Log("questDetails null");
        }

    }
}

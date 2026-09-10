using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CustomButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler
{
    private Image _buttonImage;

    /// <summary>
    /// Исходный размер спрайта предмета в слоте.
    /// </summary>
    private Vector2 _originalScale;

    /// <summary>
    /// Коэффициент уменьшения спрайта предмета при нажатии.
    /// </summary>
    private float _scaleFactor2 = 0.9f;

    /// <summary>
    /// Флаг, показывает, наведён ли указатель на кнопку.
    /// </summary>
    private bool _pointed;

    /// <summary>
    /// Флаг, показывает, нажата ли кнопка.
    /// </summary>
    private bool _pressed;

    /// <summary>
    /// Исходный цвет кнопки.
    /// </summary>
    private Color _originalColor;

    /// <summary>
    /// Новый цвет кнопки (перекрашиваем при наведении).
    /// </summary>
    private Color _pointedColor = new Color(0.85f, 0.85f, 0.85f);

    /// <summary>
    /// Назначаем скрипт (метод), срабатывающий при нажатии на кнопку.
    /// </summary>
    public UnityEvent OnClick;

    private void Awake()
    {
        _buttonImage = GetComponent<Image>();
        _originalScale = _buttonImage.transform.localScale;
        _originalColor = _buttonImage.color;
    }

    public void OnPointerDown(PointerEventData data)
    {
        _pressed = true;
        _buttonImage.transform.localScale = _originalScale * _scaleFactor2;
    }

    public void OnPointerUp(PointerEventData data)
    {
        _pressed = false;
        _buttonImage.transform.localScale = _originalScale;
        if (_pointed)
        {
            OnClick?.Invoke();
        }
        else
        {
            OnPointerExit(data);
        }
    }

    public void OnPointerEnter(PointerEventData data)
    {
        _buttonImage.color = _pointedColor;
        _pointed = true;
    }

    public void OnPointerExit(PointerEventData data)
    {
        if (!_pressed)
        {
            _buttonImage.color = _originalColor;
        }
        _pointed = false;
    }
}

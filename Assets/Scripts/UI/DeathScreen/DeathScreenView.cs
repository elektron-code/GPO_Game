using System;
using System.Collections;
using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Содержит логику экрана смерти.
/// </summary>
public class DeathScreenView : MonoBehaviour
{
    /// <summary>
    /// Объект canvas.
    /// </summary>
    [SerializeField] private CanvasGroup _canvasGroup;

    /// <summary>
    /// Объект кнопки для респавна.
    /// </summary>
    [SerializeField] private Button _respawnButton;

    /// <summary>
    /// Объект кнопки для выхода в главное меню.
    /// </summary>
    [SerializeField] private Button _exitToMenuButton;

    /// <summary>
    /// Продолжительность затухания.
    /// </summary>
    [SerializeField] private float _fadeDuration = 0.5f;

    /// <summary>
    /// Событие запроса на воскрешение.
    /// </summary>
    public event Action OnRespawnRequested; 

    /// <summary>
    /// Событие запроса на выход в главное меню.
    /// </summary>
    public event Action OnExitToMenuRequested;

    private void Awake()
    {
        if (_canvasGroup == null)
            _canvasGroup = GetComponent<CanvasGroup>();

        // Подписываем кнопки
        if (_respawnButton != null)
            _respawnButton.onClick.AddListener(() => OnRespawnRequested?.Invoke());

        if (_exitToMenuButton != null)
            _exitToMenuButton.onClick.AddListener(() => OnExitToMenuRequested?.Invoke());

        HideInstant();
    }

    /// <summary>
    /// Плавный показ экрана смерти.
    /// </summary>
    public void Show()
    {
        gameObject.SetActive(true);
        _canvasGroup.blocksRaycasts = true;

        // Используем PrimeTween 
        Tween.Alpha(_canvasGroup, endValue: 1f, duration: _fadeDuration, ease: Ease.InOutQuad,
            useUnscaledTime: true);
    }

    /// <summary>
    /// Плавное скрытие экрана смерти.
    /// </summary>
    public void Hide()
    {
        _canvasGroup.blocksRaycasts = false;
        Tween.Alpha(_canvasGroup, endValue: 0f, duration: _fadeDuration, ease: Ease.InOutQuad,
            useUnscaledTime: true)
             .OnComplete(() => gameObject.SetActive(false));
    }

    /// <summary>
    /// Мгновенное скрытие без анимации.
    /// </summary>
    public void HideInstant()
    {
        _canvasGroup.alpha = 0f;
        _canvasGroup.blocksRaycasts = false;
        gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        if (_respawnButton != null) _respawnButton.onClick.RemoveAllListeners();
        if (_exitToMenuButton != null) _exitToMenuButton.onClick.RemoveAllListeners();
    }
}

using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoadingScreen : MonoBehaviour, ILoadingScreen
{
    [SerializeField] private Slider _progressSlider;
    [SerializeField] private TMP_Text _progressText;
    [SerializeField] private TMP_Text _loadingMessage;

    [Header("Settings")]
    [SerializeField] private float _showDelay = 0.5f; // Задержка перед показом

    private CanvasGroup _canvasGroup;
    private bool _isVisible = false;

    private void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        if (_canvasGroup == null)
            _canvasGroup = gameObject.AddComponent<CanvasGroup>();

        _canvasGroup.alpha = 0f;
        gameObject.SetActive(false);
    }

    public void SetProgress(float progress)
    {
        if (_progressSlider != null)
            _progressSlider.value = Mathf.Clamp01(progress);

        if (_progressText != null)
            _progressText.text = Mathf.RoundToInt(progress * 100) + "%";
    }

    public void SetText(string message)
    {
        if (_loadingMessage != null)
            _loadingMessage.text = message;
    }

    public void Show()
    {
        if (_isVisible) return;

        gameObject.SetActive(true);
        _canvasGroup.alpha = 1f;
        _isVisible = true;
    }

    public void Hide()
    {
        if (!_isVisible) return;

        _isVisible = false;
        _canvasGroup.alpha = 0f;
        gameObject.SetActive(false);
    }
}

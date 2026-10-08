using UnityEngine;
using TMPro;
using VContainer;

/// <summary>
/// UI системы наград.
/// </summary>
public class CoinsUI : MonoBehaviour
{
    /// <summary>
    /// Текстовое поле, отображающее количество монет.
    /// </summary>
    [SerializeField] private TextMeshProUGUI _coinsText;

    [Inject] private EconomyManager _economyManager;

    private void Start()
    {
        _economyManager.OnCoinsChanged += UpdateCoinsText;
    }

    /// <summary>
    /// Обновляет UI количества монет.
    /// </summary>
    /// <param name="newAmount"></param>
    private void UpdateCoinsText(int newAmount)
    {
        _coinsText.text = newAmount.ToString();
    }

    /// <summary>
    /// Отписывает от события при уничтожении.
    /// </summary>
    private void OnDestroy()
    {
        if (_economyManager != null)
        {
            _economyManager.OnCoinsChanged -= UpdateCoinsText;
        }
    }
}

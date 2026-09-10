using UnityEngine;
using TMPro;

/// <summary>
/// UI системы наград.
/// </summary>
public class CoinsUI : MonoBehaviour
{
    /// <summary>
    /// Текстовое поле, отображающее количество монет.
    /// </summary>
    [SerializeField] private TextMeshProUGUI _coinsText;

    private void Start()
    {
        EconomyManager.Instance.OnCoinsChanged += UpdateCoinsText;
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
        if (EconomyManager.Instance != null)
        {
            EconomyManager.Instance.OnCoinsChanged -= UpdateCoinsText;
        }
    }
}

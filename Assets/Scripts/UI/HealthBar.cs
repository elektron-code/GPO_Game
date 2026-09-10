using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// UI часть системы здоровья.
/// </summary>
public class HealthBar : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Slider HealthSlider;
    [SerializeField] private TextMeshProUGUI HealthText;

    [Header("Format")]
    [SerializeField] private string _textFormat = "{0}|{1}";

    private IHealthData _healthData;

    /// <summary>
    /// Обновление здоровья.
    /// </summary>
    /// <param name="health"></param>
    private void HealthChanged(float currentHealth, float maxHealth)
    {
        if (HealthSlider.maxValue != maxHealth)
        {
            HealthSlider.maxValue = maxHealth;
        }
        if (HealthSlider.value != currentHealth)
        {
            HealthSlider.value = currentHealth;
        }
        HealthText.text = string.Format(_textFormat, currentHealth, maxHealth);
    }

    private void Start()
    {
        PlayerEvents.OnPlayerSpawned += OnPlayerSpawned;
    }

    private void OnPlayerSpawned(Transform player)
    {
        if (_healthData != null)
        {
            _healthData.OnHealthChanged -= HealthChanged; 
            _healthData = null;
        }
        _healthData = player.GetComponent<IHealthData>();
        _healthData.OnHealthChanged += HealthChanged;
        HealthChanged(_healthData.CurrentHealth, _healthData.MaxHealth);
    }

    private void OnDestroy()
    {
        PlayerEvents.OnPlayerSpawned -= OnPlayerSpawned;
    }
}

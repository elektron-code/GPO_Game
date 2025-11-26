using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Функции для инициализации здоровья.
/// </summary>
public class HealthBar : MonoBehaviour
{
    [SerializeField] private Slider HealthSlider;
    [SerializeField] private TextMeshProUGUI HealthText;

    /// <summary>
    /// Фиксирование здоровья.
    /// </summary>
    /// <param name="health"></param>
    public void SetMaxHealth(int health)
    {
        HealthSlider.maxValue = health;
        HealthSlider.value = health;
        HealthText.text = HealthSlider.value.ToString("") + "|" + HealthSlider.maxValue.ToString();
    }

    /// <summary>
    /// Обновление здоровья.
    /// </summary>
    /// <param name="health"></param>
    public void UpdateHealth(int health)
    {
        HealthSlider.value = health;
        HealthText.text = HealthSlider.value.ToString("") + "|" + HealthSlider.maxValue.ToString();
    }
}

using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Функции для инициализации здоровья.
/// </summary>
public class HealthBar : MonoBehaviour
{
    public Slider HealthSlider;
    public Text HealthText;

    private void Update()
    {
        HealthText.text = "HP: " + HealthSlider.value.ToString("");
    }

    /// <summary>
    /// Фиксирование здоровья.
    /// </summary>
    /// <param name="health"></param>
    public void SetMaxHealth(int health)
    {
        HealthSlider.maxValue = health;
        HealthSlider.value = health;
    }

    /// <summary>
    /// Обновление здоровья.
    /// </summary>
    /// <param name="health"></param>
    public void UpdateHealth(int health)
    {
        HealthSlider.value = health;
    }
}

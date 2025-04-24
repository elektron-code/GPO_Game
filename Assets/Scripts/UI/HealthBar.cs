using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Функции для инициализации здоровья.
/// </summary>
public class HealthBar : MonoBehaviour
{
    public Slider HealthSlider;
    public Text HealthText;

    public void SetMaxHealth(int health)
    {
        HealthSlider.maxValue = health;
        HealthSlider.value = health;
    }

    public void UpdateHealth(int health)
    {
        HealthSlider.value = health;
    }
    void Update()
    {
        HealthText.text = "HP: " + HealthSlider.value.ToString("");
    }

}

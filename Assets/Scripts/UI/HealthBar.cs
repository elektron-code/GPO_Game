using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Функции для инициализации здоровья
/// </summary>
public class HealthBar : MonoBehaviour
{
    public Slider healthSlider;
    public Text healthText;

    public void SetMaxHealth(int health)
    {
        healthSlider.maxValue = health;
        healthSlider.value = health;
    }

    public void SetHealth(int health)
    {
        healthSlider.value = health;
    }
    void Update()
    {
        healthText.text = "HP: " + healthSlider.value.ToString("");
    }

}

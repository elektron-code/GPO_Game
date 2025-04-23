using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Функции для инициализации голода
/// </summary>
public class HungerBar : MonoBehaviour
{
    public Slider hungerSlider;
    public Text hungerText;

    public void SetMaxHunger(int hunger)
    {
        hungerSlider.maxValue = hunger;
        hungerSlider.value = hunger;
    }

    public void SetHunger(int hunger)
    {
        hungerSlider.value = hunger;
    }
    void Update()
    {
        hungerText.text = "Hunger: " + hungerSlider.value.ToString("");
    }

}

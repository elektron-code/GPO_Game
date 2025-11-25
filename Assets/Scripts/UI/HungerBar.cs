using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Функции для инициализации голода.
/// </summary>
public class HungerBar : MonoBehaviour
{
    public Slider HungerSlider;
    public Text HungerText;

    private void Update()
    {
        HungerText.text = "Hunger: " + HungerSlider.value.ToString("");
    }

    /// <summary>
    /// Фиксирование голода.
    /// </summary>
    /// <param name="hunger"></param>
    public void SetMaxHunger(int hunger)
    {
        HungerSlider.maxValue = hunger;
        HungerSlider.value = hunger;
    }

    /// <summary>
    /// Обновление голода.
    /// </summary>
    /// <param name="hunger"></param>
    public void UpdateHunger(int hunger)
    {
        HungerSlider.value = hunger;
    }
}

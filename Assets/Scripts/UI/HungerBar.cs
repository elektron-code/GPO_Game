using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Функции для инициализации голода.
/// </summary>
public class HungerBar : MonoBehaviour
{
    public Slider HungerSlider;
    public Text HungerText;

    public void SetMaxHunger(int hunger)
    {
        HungerSlider.maxValue = hunger;
        HungerSlider.value = hunger;
    }

    public void UpdateHunger(int hunger)
    {
        HungerSlider.value = hunger;
    }
    void Update()
    {
        HungerText.text = "Hunger: " + HungerSlider.value.ToString("");
    }

}

using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Функции для инициализации голода.
/// </summary>
public class HungerBar : MonoBehaviour
{
    [SerializeField] private Slider HungerSlider;
    [SerializeField] private TextMeshProUGUI HungerText;

    /// <summary>
    /// Фиксирование голода.
    /// </summary>
    /// <param name="hunger"></param>
    public void SetMaxHunger(int hunger)
    {
        HungerSlider.maxValue = hunger;
        HungerSlider.value = hunger;
        HungerText.text = HungerSlider.value.ToString("") + "|" + HungerSlider.maxValue.ToString("");
    }

    /// <summary>
    /// Обновление голода.
    /// </summary>
    /// <param name="hunger"></param>
    public void UpdateHunger(int hunger)
    {
        HungerSlider.value = hunger;
        HungerText.text = HungerSlider.value.ToString("") + "|" + HungerSlider.maxValue.ToString("");
    }
}

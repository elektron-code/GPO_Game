using UnityEngine;
using UnityEngine.UI;

public class HealthPointsRaw : MonoBehaviour
{
    public Text hp_text;
    public Slider hp_slider;

    void Update()
    {
        hp_text.text = "HP: " + hp_slider.value.ToString("");
    }
}

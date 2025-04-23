using UnityEngine;
using UnityEngine.UI;

public class DebugInfoText : MonoBehaviour
{
    public PlayerHealthSystem healthSystem;
    public Text debugText;

    void Update()
    {
        debugText.text = "Invisibility: " + healthSystem.isInvincible.ToString() +
            "\nInvisibilityCooldown: " + healthSystem.invincibleTimer.ToString("0.00") +
            "\nHungerCountdown: " + healthSystem.hungerTimer.ToString("0.00");
    }
}

using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Панель отладки значений для голода и здоровья.
/// </summary>
public class DebugInfoText : MonoBehaviour
{
    public PlayerHealthSystem HealthSystem;
    public PlayerHungerSystem HungerSystem;
    public Text debugText;

    private void Update()
    {
        debugText.text = "Invisibility: " + HealthSystem.IsInvincible.ToString() +
            "\nInvisibilityCooldown: " + HealthSystem.InvincibleTimer.ToString("0.00") +
            "\nHungerCountdown: " + HungerSystem.HungerTimer.ToString("0.00");
    }
}

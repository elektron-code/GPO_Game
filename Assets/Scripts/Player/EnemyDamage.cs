using UnityEngine;

/// <summary>
/// Тестовая система врага.
/// </summary>
public class EnemyDamage : MonoBehaviour
{
    public int DamageAmount = 10;

    public PlayerHealthSystem PlayerHealth;

    /// <summary>
    /// Отнятие здоровья, при вхождении в хитбокс противника.
    /// </summary>
    /// <param name="collision"></param>
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !PlayerHealth.IsInvincible)
        {
            PlayerHealth.TakeDamage(DamageAmount);
            Debug.Log("Player stays in Enemy");
        }
    }

}

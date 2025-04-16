using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    public int damageAmount = 10;

    public PlayerHealthSystem playerHealth;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player") && !playerHealth.isInvincible)
        {
            playerHealth.TakeDamage(30);
        }
    }

}

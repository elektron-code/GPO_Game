using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    public int damageAmount = 10;

    public PlayerHealthSystem playerHealth;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !playerHealth.isInvincible)
        {
            playerHealth.TakeDamage(30);
            Debug.Log("Player stays in Enemy");
        }
    }

}

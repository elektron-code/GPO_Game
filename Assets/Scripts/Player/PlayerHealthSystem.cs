using UnityEngine;

public class PlayerHealthSystem : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int currentHealth;

    private const float invincibleCooldown = 1f;
    public float invincibleTimer = 0f;
    public bool isInvincible = false;

    public HealthBar healthBar;

    public void Start()
    {
        currentHealth = maxHealth;
        healthBar.SetMaxHealth(maxHealth);
    }
    public void Update()
    {
        CooldownDamage();
        
        // Временная функция для отладки урона
        if (Input.GetKeyDown(KeyCode.Space) && !isInvincible)
        {
            TakeDamage(20);
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        healthBar.SetHealth(currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }

        isInvincible = true;
        invincibleTimer = invincibleCooldown;
    }

    private void CooldownDamage()
    {
        if (isInvincible)
        {
            invincibleTimer -= Time.deltaTime;

            if (invincibleTimer <= 0)
            {
                isInvincible = false;
            }
        }
    }

    public void Die()
    {
        Debug.Log("Player died!");
    }
}

using System.Xml.Serialization;
using UnityEngine;

public class PlayerHealthSystem : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int maxHunger = 100;
    [SerializeField] private int currentHealth;
    [SerializeField] private int currentHunger;

    private float invincibleCooldown = 1f;
    private float hungerCooldown = 3f;

    public float invincibleTimer = 0f;
    public float hungerTimer = 0f;
    public bool isInvincible = false;

    public HealthBar healthBar;
    public HungerBar hungerBar;

    public void Start()
    {
        currentHunger = maxHunger;
        currentHealth = maxHealth;
        healthBar.SetMaxHealth(maxHealth);
        hungerBar.SetMaxHunger(maxHunger);
        hungerTimer = hungerCooldown;
    }
    public void FixedUpdate()
    {
        CooldownDamage();  // Проверка кулдауна на неуязвимость + отсчитывающий таймер
        HungerCountdown(); // Отсчет таймера голода со временем
    }

    public void Update()
    {
        healthBar.SetHealth(currentHealth);
        hungerBar.SetHunger(currentHunger);
        // Временные функции для отладки урона
        if (Input.GetKeyDown(KeyCode.Space) && !isInvincible)
        {
            TakeDamage(20);
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            currentHealth = maxHealth;
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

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
    private void HungerCountdown()
    {
        hungerTimer -= Time.deltaTime;

        if (hungerTimer <= 0)
        {
            currentHunger -= 1;
            hungerTimer = hungerCooldown;
        }
    }

    public void Die()
    {
        Debug.Log("Player died!");
    }
}

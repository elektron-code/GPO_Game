using UnityEngine;

public class EnemyEntity : MonoBehaviour
{
    [SerializeField] public int _maxHealth;
    public int _currentHealth;

    private void Start()
    {
        _currentHealth = _maxHealth;
    }

    public void TakeDamage(int damage)
    {
        _currentHealth -= damage;
        DetectDeath();
    }

    public void DetectDeath()
    {
        if (_currentHealth <= 0)
        {
            _currentHealth = 0;
            Destroy(gameObject);
        }
    }
}

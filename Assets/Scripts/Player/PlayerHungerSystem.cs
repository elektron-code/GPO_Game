using System.Xml.Serialization;
using UnityEngine;

/// <summary>
/// Система голода игрока.
/// </summary>
public class PlayerHungerSystem : MonoBehaviour
{
    [SerializeField] private int _maxHunger = 100;
    [SerializeField] private int _currentHunger;

    [SerializeField] private float _hungerCooldown = 10f;
    public float HungerTimer = 0f;

    private const int _starvationDamage = 5;

    public HungerBar HungerBar;
    public PlayerHealthSystem PlayerHealthSystem;
    public int CurrentHunger
    {
        get
        {
            return _currentHunger;
        }
        private set
        {
            if (_currentHunger != value)
            {
                _currentHunger = value;
            }
        }
    }

    public void Start()
    {
        _currentHunger = _maxHunger;
        HungerBar.SetMaxHunger(_maxHunger);
        HungerTimer = _hungerCooldown;
    }

    public void FixedUpdate()
    {
        HungerCountdown();
    }

    public void Update()
    {
        // Отнятие 20 голода на T
        if (Input.GetKeyDown(KeyCode.T))
        {
            Debug.Log("Минус голод");
            CurrentHunger -= 20;
            HungerBar.UpdateHunger(CurrentHunger);
        }
    }

    /// <summary>
    /// Убывание шкалы голода со временем.
    /// </summary>
    private void HungerCountdown()
    {
        HungerTimer -= Time.deltaTime;

        if (HungerTimer <= 0)
        {
            if (CurrentHunger <= 0)
            {
                // Если персонаж голодает, то получает фиксированый урон каждое обновление таймера
                PlayerHealthSystem.TakeDamage(_starvationDamage);
                HungerTimer = _hungerCooldown;
            }
            else
            {
                _currentHunger -= 1;
                HungerBar.UpdateHunger(_currentHunger);
                HungerTimer = _hungerCooldown;
            }

        }
    }
}

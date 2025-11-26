using UnityEngine;

/// <summary>
/// Система голода игрока.
/// </summary>
public class PlayerHungerSystem : MonoBehaviour
{
    /// <summary>
    /// Максимальное значение сытости игрока.
    /// </summary>
    [SerializeField] private int _maxHunger = 100;
    
    /// <summary>
    /// Текущее значение сытости.
    /// </summary>
    [SerializeField] private int _currentHunger;

    /// <summary>
    /// Скорость снижения сытости (раз в n секунд).
    /// </summary>
    [SerializeField] private float _hungerCooldown = 10f;

    /// <summary>
    /// Урон от голодания.
    /// </summary>
    private const int _starvationDamage = 5;

    /// <summary>
    /// Таймер между моментами отнимания сытости.
    /// </summary>
    public float HungerTimer = 0f;

    /// <summary>
    /// Сссылка на скрипт для управления UI.
    /// </summary>
    public HungerBar HungerBar;

    /// <summary>
    /// Ссылка на систему здоровья игрока.
    /// </summary>
    public PlayerHealthSystem PlayerHealthSystem;

    private void Start()
    {
        _currentHunger = _maxHunger;
        HungerBar.SetMaxHunger(_maxHunger);
        HungerTimer = _hungerCooldown;
    }

    private void Update()
    {
        HungerCountdown();
    }

    /// <summary>
    /// Убывание шкалы голода со временем.
    /// </summary>
    private void HungerCountdown()
    {
        HungerTimer -= Time.deltaTime;

        if (HungerTimer <= 0)
        {
            if (_currentHunger <= 0)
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

    /// <summary>
    /// Восстанавлиет сытость игрока на value единиц.
    /// </summary>
    /// <param name="value"></param>
    public void Eat(int value)
    {
        _currentHunger += value;
    }
}

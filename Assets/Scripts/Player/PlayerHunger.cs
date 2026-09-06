using UnityEngine;
using VContainer;

/// <summary>
/// Система голода игрока.
/// </summary>
public class PlayerHunger : MonoBehaviour
{
    [Inject] private HungerBar _hungerBar;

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

    private bool _isStarve = false;

    /// <summary>
    /// Таймер между моментами отнимания сытости.
    /// </summary>
    public float HungerTimer = 0f;

    /// <summary>
    /// Ссылка на систему здоровья игрока.
    /// </summary>
    private Health _playerHealth;

    public int MaxHunger => _maxHunger;

    public int CurrentHunger => _currentHunger;

    private void Start()
    {
        _playerHealth = GetComponent<Health>();

        _currentHunger = _maxHunger;
        _hungerBar.SetMaxHunger(_maxHunger);
        HungerTimer = _hungerCooldown;
    }

    private void Update()
    {
        HungerCountdown();
    }

    /// <summary>
    /// Отнимает значение шкалы голода с течением времени.
    /// </summary>
    private void HungerCountdown()
    {
        HungerTimer -= Time.deltaTime;

        if (HungerTimer <= 0)
        {
            if (_currentHunger == 1)
            {
                Hungry();
                HungerDamage();
            }
            else if (_currentHunger <= 0)
            {
                HungerDamage();
            }
            else
            {
                Hungry();
            }

        }
    }

    private void HungerDamage()
    {
        // Если персонаж голодает, то получает фиксированый урон каждое обновление таймера
        _playerHealth.TakeDamage(_starvationDamage);
        HungerTimer = _hungerCooldown;

        if (!_isStarve)
        {
            _isStarve = true;
            //_playerHealth.IsStarve = true;
        }
    }

    private void Hungry()
    {
        if (_isStarve)
        {
            _isStarve = false;
            //_playerHealth.IsStarve = false;
        }
        _currentHunger -= 1;
        _hungerBar.UpdateHunger(_currentHunger);
        HungerTimer = _hungerCooldown;
    }

    /// <summary>
    /// Восстанавлиет сытость игрока на value единиц.
    /// </summary>
    /// <param name="value"></param>
    public void Eat(int value)
    {
        _currentHunger += value;
        if (_currentHunger > _maxHunger)
        {
            _currentHunger = _maxHunger;
        }
        _hungerBar.UpdateHunger(_currentHunger);
    }
}

using UnityEngine;

/// <summary>
/// Описывает шаг для многошагового квеста.
/// </summary>
public class AtomStep
{
    /// <summary>
    /// Атом.
    /// </summary>
    public RuleBasedAtom atom;

    /// <summary>
    /// Требуемое количестов предметов/убийств.
    /// </summary>
    public int requiredCount;

    /// <summary>
    /// Текущее количество предметов/убийств.
    /// </summary>
    public int currentCount;

    /// <summary>
    /// Описание шага.
    /// </summary>
    public string description;

    /// <summary>
    /// (Для KILL квеста) Цель в виде противника.
    /// </summary>
    public EnemySO enemyTarget;

    /// <summary>
    /// (Для COLLECT квеста) Цель в виде предмета.
    /// </summary>
    public Item targetItem;

    // Для REACH квеста
    /// <summary>
    /// Флаг, который определяет достигнута ли цель.
    /// </summary>
    private bool _isReached = false;

    /// <summary>
    /// Цель в виде точки назначения.
    /// </summary>
    public ReachPoint targetPosition;

    /// <summary>
    /// Задает и возвращает флаг для выполнения шага.
    /// </summary>
    public bool IsCompleted { get; set; } = false;

    /// <summary>
    /// Создает объект типа <see cref="AtomStep">.
    /// </summary>
    public AtomStep() { }

    /// <summary>
    /// Проверяет выполнение шага.
    /// </summary>
    /// <returns></returns>
    public bool CheckCompletion()
    {
        if (currentCount >= requiredCount)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    /// <summary>
    /// Присваивает флагу _isReached значение true.
    /// </summary>
    public void IsReachedTrue()
    {
        _isReached = true;
    }

    /// <summary>
    /// Проверяет, достиг ли игрок точки.
    /// </summary>
    /// <returns></returns>
    public bool CheckReached()
    {
        return _isReached;
    }

}

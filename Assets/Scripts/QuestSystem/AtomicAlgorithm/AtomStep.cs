using Newtonsoft.Json;
using UnityEngine;

/// <summary>
/// Описывает шаг для многошагового квеста.
/// </summary>
public class AtomStep
{
    /// <summary>
    /// Атом.
    /// </summary>
    public RuleBasedAtom Atom;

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

    /// <summary>
    /// (Для Reach квеста) Флаг, который определяет достигнута ли цель.
    /// </summary>
    public bool IsReached { get; set; } = false;
    
    [JsonIgnore]
    /// <summary>
    /// Цель в виде точки назначения.
    /// </summary>
    public ReachPoint target;

    /// <summary>
    /// Координаты точки назначения.
    /// </summary>
    public Vector2 targetPosition;

    /// <summary>
    /// Задает и возвращает флаг для выполнения шага.
    /// </summary>
    public bool IsCompleted { get; set; } = false;

    /// <summary>
    /// Создает объект типа <see cref="AtomStep">.
    /// </summary>
    public AtomStep()
    {
    }

    /// <summary>
    /// Проверяет выполнение шага.
    /// </summary>
    /// <returns></returns>
    public bool CheckCompletion()
    {
        switch (Atom.atomType)
        {
            case AtomType.COLLECT:
                if (currentCount >= requiredCount)
                {
                    return true;
                }
                break;
            case AtomType.ELIMINATE:
                if (currentCount >= requiredCount)
                {
                    return true;
                }
                break;
            case AtomType.REACH:
                if (IsReached)
                {
                    return true;
                }
                break;
        }

        return false;
    }

    /// <summary>
    /// Проверяет, достиг ли игрок точки.
    /// </summary>
    /// <returns></returns>
    public bool CheckReached()
    {
        return IsReached;
    }
}

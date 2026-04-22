/// <summary>
/// Хранит информацию об инструменте.
/// </summary>
public class Tool : Item
{
    /// <summary>
    /// Возвращает тип инструмента.
    /// </summary>
    public ToolType ToolType { get; }

    /// <summary>
    /// Возвращает мощность предмета.
    /// </summary>
    public float Power { get; }

    /// <summary>
    /// Дальность доычи ресурсов.
    /// </summary>
    public float AttackRange { get; }

    /// <summary>
    /// Скорость добычи ресурсов.
    /// </summary>
    public float AttackSpeed { get; }

    protected override void InitializeActions()
    {
        _primaryAction = new ToolAction(this);
    }

    /// <summary>
    /// Создаёт экземпляр класса <see cref="Tool"/>.
    /// </summary>
    /// <param name="id">Уникальный идентификационный номер предмета.</param>
    /// <param name="name">Название предмета.</param>
    /// <param name="description">Описание предмета.</param>
    /// <param name="pathToIcon">Путь к иконке предмета.</param>
    /// <param name="isStackable">Определяет возможность складывать предмет в стопки.</param>
    /// <param name="toolType">Тип инструмента.</param>
    /// <param name="power">Мощность инструмента.</param>
    public Tool(string id, string name, string description, string pathToIcon, 
            bool isStackable, ToolType toolType, float power, float attackRange, float attackSpeed)
        : base(id, name, description, pathToIcon, ItemType.Tool, isStackable)
    {
        ToolType = toolType;
        Power  = power;
        AttackRange = attackRange;
        AttackSpeed = attackSpeed;
        InitializeActions();
    }
}

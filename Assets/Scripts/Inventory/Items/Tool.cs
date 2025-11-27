/// <summary>
/// Хранит информацию об инструменте.
/// </summary>
public class Tool : Item
{
    private ToolType _toolType;
    private float _power;

    /// <summary>
    /// Возвращает тип инструмента.
    /// </summary>
    public ToolType ToolType { get { return _toolType; } }

    /// <summary>
    /// Возвращает мощность предмета.
    /// </summary>
    public float Power { get {  return _power; } }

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
            bool isStackable, ToolType toolType, float power)
        : base(id, name, description, pathToIcon, ItemType.Tool, isStackable)
    {
        this._toolType = toolType;
        _power = power;
    }
}

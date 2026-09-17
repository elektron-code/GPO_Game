/// <summary>
/// Хранит информацию о еде.
/// </summary>
public class Food : Item
{
    private int _hungerRestore;

    /// <summary>
    /// Возвращает количество восстанавливаемого голода.
    /// </summary>
    public int GetHungerRestore => _hungerRestore;

    protected override void InitializeActions()
    {
        _secondaryAction = new EatAction(this);

    }

    /// <summary>
    /// Создаёт экземпляр класса <see cref="Food"/>.
    /// </summary>
    /// <param name="id">Уникальный идентификационный номер предмета.</param>
    /// <param name="name">Название предмета.</param>
    /// <param name="description">Описание предмета.</param>
    /// <param name="pathToIcon">Путь к иконке предмета.</param>
    /// <param name="isStackable">Определяет возможность складывать предмет в стопки.</param>
    /// <param name="hungerRestore">Количество восстанавливаемой сытости.</param>
    public Food(string id, string name, string description, string pathToIcon, bool isStackable, int hungerRestore) 
        : base(id, name, description, pathToIcon, ItemType.Food, isStackable)
    {
        _hungerRestore = hungerRestore;
    }
}

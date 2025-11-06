/// <summary>
/// Хранит информацию о ресурсе.
/// </summary>
public class Resource : Item
{
    private ResourceType _resourceType;

    /// <summary>
    /// Возвращает тип ресурса.
    /// </summary>
    public ResourceType GetResourceType => _resourceType;

    /// <summary>
    /// Создаёт экземпляр класса <see cref="Resource"/>.
    /// </summary>
    /// <param name="id">Уникальный идентификационный номер предмета.</param>
    /// <param name="name">Название предмета.</param>
    /// <param name="description">Описание предмета.</param>
    /// <param name="pathToIcon">Путь к иконке предмета.</param>
    /// <param name="isStackable">Определяет возможность складывать предмет в стопки.</param>
    /// <param name="resourceType">Тип ресурса.</param>
    public Resource(string id, string name, string description, string pathToIcon, bool isStackable,
           ResourceType resourceType) : base(id, name, description, pathToIcon, 
           ItemType.Resource, isStackable)
    {
        this._resourceType = resourceType;
    }
}

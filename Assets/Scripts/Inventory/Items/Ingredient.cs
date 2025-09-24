/// <summary>
/// Хранит информацию об ингредиентах.
/// </summary>
public class Ingredient : Item
{
    private IngredientType _ingredientType;

    public IngredientType IngredientType { get { return _ingredientType; } }

    /// <summary>
    /// Создаёт экземпляр класса <see cref="Ingredient"/>.
    /// </summary>
    /// <param name="id">Уникальный идентификационный номер предмета.</param>
    /// <param name="name">Название предмета.</param>
    /// <param name="description">Описание предмета.</param>
    /// <param name="pathToIcon">Путь к иконке предмета.</param>
    /// <param name="isStackable">Определяет возможность складывать предмет в стопки.</param>
    /// <param name="ingredientType">Тип ингредиента.</param>
    public Ingredient(string id, string name, string description, string pathToIcon, bool isStackable,
           IngredientType ingredientType) : base(id, name, description, pathToIcon,
           ItemType.Ingredient, isStackable)
    {
        this._ingredientType = ingredientType;
    }
}

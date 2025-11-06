/// <summary>
/// Хранит информацию об ингредиентах.
/// </summary>
public class Ingredient : Item
{
    private IngredientType _ingredientType;
    private IngredientAttribute _attribute;
    private int _power;

    /// <summary>
    /// Возращает тип ингредиента.
    /// </summary>
    public IngredientType IngredientType { get { return _ingredientType; } }

    /// <summary>
    /// Возвращает атрибут ингредиента.
    /// </summary>
    public IngredientAttribute Attribute { get { return _attribute; } }

    /// <summary>
    /// Возвращает мощность ингредиента.
    /// </summary>
    public int Power { get { return _power; } }

    /// <summary>
    /// Создаёт экземпляр класса <see cref="Ingredient"/>.
    /// </summary>
    /// <param name="id">Уникальный идентификационный номер предмета.</param>
    /// <param name="name">Название предмета.</param>
    /// <param name="description">Описание предмета.</param>
    /// <param name="pathToIcon">Путь к иконке предмета.</param>
    /// <param name="isStackable">Определяет возможность складывать предмет в стопки.</param>
    /// <param name="ingredientType">Тип ингредиента.</param>
    /// <param name="attribute">Атрибут ингредиента.</param>
    /// <param name="power">Мощность инструмента.</param>
    public Ingredient(string id, string name, string description, string pathToIcon, bool isStackable,
           IngredientType ingredientType, IngredientAttribute attribute, int power) : base(id, name, description, pathToIcon,
           ItemType.Ingredient, isStackable)
    {
        this._ingredientType = ingredientType;
        this._attribute = attribute;
        _power = power;
    }
}

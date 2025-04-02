using UnityEngine;

/// <summary>
/// Описание для создаваемых предметов типа "Ингредиент"
/// </summary>
[CreateAssetMenu(menuName = "Scriptable object/ItemIngredient")]
public class ItemIngredient : ScriptableObject
{
    [Header("UI")]
    public Sprite image;
    public bool stackable = true;
    public string item_name = "Name";
    public string item_description = "Unidentified";

    [Header("Alchemy")]
    public const bool isIngredient = true;
    public IngredientType ingredientType;
    public EffectType effectType;
}

/// <summary>
/// Типы ингредиентов
/// </summary>
public enum IngredientType
{
    Grass,
    Moss,
    Slime,
    Other,
}
/// <summary>
/// Типы эффектов для применения 
/// </summary>
public enum EffectType
{
    Heal1,
    Heal2,
    Heal3,
    StaminaUp,
    StatusClear,
    Unidentified,
}
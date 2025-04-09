using UnityEngine;

/// <summary>
/// Описание характеристик предметов
/// </summary>
[CreateAssetMenu(menuName = "Scriptable object/Item")]
public class Item : ScriptableObject
{
    [Header("UI")]
    public string item_name = "Name";
    public string item_description = "Unidentified";
    public Sprite image;
    public bool stackable = true;
    
    [Header("Gameplay")]
    public ItemType type;
    public IngredientType ingredientType;
    public EffectType[] effectTypes;
}
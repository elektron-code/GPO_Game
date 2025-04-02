using UnityEngine;

/// <summary>
/// Описание характеристик предметов
/// </summary>
[CreateAssetMenu(menuName = "Scriptable object/Item")]
public class Item : ScriptableObject
{
    [Header("UI")]
    public Sprite image;
    public bool stackable = true;
    public string item_name = "Name";
    public string item_description = "Unidentified";

    [Header("Gameplay")]
    public const bool isIngredient = false;
    public ItemType type;
}

/// <summary>
/// Типы предметов
/// </summary>
public enum ItemType
{
    Tool,
    Other
}

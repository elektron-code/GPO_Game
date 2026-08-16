using UnityEngine;


/// <summary>
/// Хранит информацию о зельях.
/// </summary>
public class Potion  : Item
{
    private PotionEffect _potionEffect;

    private Color _potionColor;

    /// <summary>
    /// Возвращает эффект зелья.
    /// </summary>
    public PotionEffect  GetPotionEffect => _potionEffect;

    public Color GetPotionColor => _potionColor;

    protected override void InitializeActions()
    {
        _secondaryAction = new PotionAction(this);
    }

    /// <summary>
    /// Создаёт экземпляр класса <see cref="Potion"/>.
    /// </summary>
    /// <param name="id">Уникальный идентификационный номер предмета.</param>
    /// <param name="name">Название предмета.</param>
    /// <param name="description">Описание предмета.</param>
    /// <param name="pathToIcon">Путь к иконке предмета.</param>
    /// <param name="isStackable">Определяет возможность складывать предмет в стопки.</param>
    public Potion(string id, string name, string description, string pathToIcon, 
            bool isStackable, PotionEffect potionEffect, Color color)
        : base(id, name, description, pathToIcon, ItemType.Potion, isStackable)
    {
        _potionEffect = potionEffect;
        _potionColor = color;
    }
}


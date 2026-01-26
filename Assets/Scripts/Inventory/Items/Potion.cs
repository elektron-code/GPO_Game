using System.Collections.Generic;

/// <summary>
/// Хранит информацию о зельях.
/// </summary>
public class Potion  : Item
{
    private List<PotionEffect> _potionEffects = new List<PotionEffect>();

    private float _duration;

    /// <summary>
    /// Возвращает эффект зелья.
    /// </summary>
    public List<PotionEffect>  GetPotionEffects => _potionEffects;

    /// <summary>
    /// Создаёт экземпляр класса <see cref="Potion"/>.
    /// </summary>
    /// <param name="id">Уникальный идентификационный номер предмета.</param>
    /// <param name="name">Название предмета.</param>
    /// <param name="description">Описание предмета.</param>
    /// <param name="pathToIcon">Путь к иконке предмета.</param>
    /// <param name="isStackable">Определяет возможность складывать предмет в стопки.</param>
    public Potion(string id, string name, string description, string pathToIcon, 
            bool isStackable, List<PotionEffect> potionEffects)
        : base(id, name, description, pathToIcon, ItemType.Potion, isStackable)
    {
        _potionEffects = potionEffects;
    }
}


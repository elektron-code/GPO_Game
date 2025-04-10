/// <summary>
/// Хранит информацию об оружии.
/// </summary>
public class Weapon : Item
{
    private WeaponType _weaponType;
    private int _damage;

    /// <summary>
    /// Возвращает тип оружия.
    /// </summary>
    public WeaponType WeaponType { get { return _weaponType; } }

    /// <summary>
    /// Возвращает урон оружия.
    /// </summary>
    public int Damage { get { return _damage; } }

    /// <summary>
    /// Создаёт экземпляр класса <see cref="Weapon"/>.
    /// </summary>
    /// <param name="id">Уникальный идентификационный номер предмета.</param>
    /// <param name="name">Название предмета.</param>
    /// <param name="description">Описание предмета.</param>
    /// <param name="pathToIcon">Путь к иконке предмета.</param>
    /// <param name="isStackable">Определяет возможность складывать предмет в стопки.</param>
    /// <param name="weaponType">Тип оружия.</param>
    /// <param name="damage">Урон оружия.</param>
    public Weapon(string id, string name, string description, string pathToIcon, bool isStackable,
           WeaponType weaponType, int damage) : base(id, name, description, pathToIcon,
           ItemType.Weapon, isStackable)
    {
        this._weaponType = weaponType;
        _damage = damage;
    }
}

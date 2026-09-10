/// <summary>
/// Хранит информацию об оружии.
/// </summary>
public class Weapon : Item
{
    private WeaponType _weaponType;
    private int _damage;
    private float _attackSpeed;
    private float _attackRange;
    private float _attackWidth;

    /// <summary>
    /// Возвращает тип оружия.
    /// </summary>
    public WeaponType WeaponType => _weaponType;

    /// <summary>
    /// Возвращает урон оружия.
    /// </summary>
    public int Damage => _damage;

    /// <summary>
    /// Скорость атаки.
    /// </summary>
    public float AttackSpeed => _attackSpeed;

    /// <summary>
    /// Дальность атаки.
    /// </summary>
    public float AttackRange => _attackRange;

    /// <summary>
    /// Ширина конуса атаки.
    /// </summary>
    public float AttackWidth => _attackWidth;

    protected override void InitializeActions()
    {
        //В зависимости от типа оружия присваиваем ему действие
        //primaryAction - ЛКМ, secondaryAction - пкм
        switch (_weaponType)
        {
            case WeaponType.Sword:
                _primaryAction = new SwordAttackAction(this);
                break;
        }
        
        //_secondaryAction = new BlockAction(this);

    }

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
    public Weapon(string id, string name, string description, string pathToIcon,
        bool isStackable, WeaponType weaponType, int damage, float attackSpeed, float attackRange) 
        : base(id, name, description, pathToIcon, ItemType.Weapon, isStackable)
    {
        _weaponType = weaponType;
        _damage = damage;
        _attackSpeed = attackSpeed;
        _attackRange = attackRange;
        _attackWidth = 1.6f;
    }
}

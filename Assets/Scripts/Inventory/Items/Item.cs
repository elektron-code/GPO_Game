using System.Collections.Generic;

public abstract class Item
{
    private protected readonly string _id;
    private protected string _name;
    private protected string _description;
    private protected string _pathToIcon;
    private protected ItemType _type;
    private protected bool _isStackable;

    protected IItemAction _primaryAction;

    protected IItemAction _secondaryAction;

    public string ID => _id;
    public string Name => _name;
    public string Description => _description;
    public string IconPath => _pathToIcon;
    public ItemType Type => _type;
    public bool IsStackable => _isStackable;

    public IItemAction PrimaryAction => _primaryAction;

    public IItemAction SecondaryAction => _secondaryAction;


    protected virtual void InitializeActions()
    {
        // Наследники переопределяют чтобы добавить свои действия
    }

    public Item(string id, string name, string description, string pathToIcon, 
                ItemType type, bool isStackable)
    {
        this._id = id;
        this._name = name;
        this._description = description;
        this._pathToIcon = pathToIcon;
        this._type = type;
        this._isStackable = isStackable;
        InitializeActions();
    }
}

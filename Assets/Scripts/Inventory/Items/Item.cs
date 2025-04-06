public abstract class Item
{
    private protected readonly string _id;
    private protected string _name;
    private protected string _description;
    private protected string _pathToIcon;
    private protected ItemType _type;
    private protected bool _isStackable;

    public string ID { get {return _id; } }
    public string Name { get { return _name; } }
    public string Description { get { return _description; } }
    public string IconPath { get { return _pathToIcon; } }
    public ItemType Type { get { return _type; } }
    public bool IsStackable { get { return _isStackable; } }

    public Item(string id, string name, string description, string pathToIcon, ItemType type, bool isStackable) 
    { 
        this._id = id;
        this._name = name;
        this._description = description;
        this._pathToIcon = pathToIcon;
        this._type = type;
        this._isStackable = isStackable;
    }
}

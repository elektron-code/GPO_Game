public abstract class Item
{
    private protected string _id;
    private protected string _name;
    private protected string _description;
    private protected string _pathToIcon;
    private protected ItemType _type;
    private protected bool _isStackable;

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

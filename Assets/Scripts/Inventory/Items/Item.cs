using System;
using UnityEngine;

public abstract class Item
{
    private protected string _id;
    private protected string _name;
    private protected string _description;
    private protected string _pathToIcon;
    private protected ItemType _type;

    public Item(string id, string name, string description, string pathToIcon, ItemType type) 
    { 
        this._id = id;
        this._name = name;
        this._description = description;
        this._pathToIcon = pathToIcon;
        this._type = type;
    }
}

using UnityEngine;

public enum ItemType { Default, Food, Potion, Plant}

public class ItemScriiptableObject : ScriptableObject
{
    public ItemType ItemType;

    public string ItemName;

    public int MaxAmount;

    public string ItemDescription;
}

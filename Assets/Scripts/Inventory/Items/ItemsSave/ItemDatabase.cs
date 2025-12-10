using UnityEngine;
using System.Collections.Generic;
using System;
using Newtonsoft.Json;

[CreateAssetMenu(fileName = "ItemDatabase", menuName = "Game Data/Item Database", order = 1)]
public class ItemDatabase : ScriptableObject
{
    public List<ItemData> items = new List<ItemData>();
}

[System.Serializable]
public class ItemData
{
    [JsonProperty("id")]
    public string id;

    [JsonProperty("name")]
    public string name;

    [JsonProperty("description", NullValueHandling = NullValueHandling.Ignore)]
    public string description;

    [JsonProperty("pathToIcon", NullValueHandling = NullValueHandling.Ignore)]
    public string pathToIcon;

    [JsonProperty("type")]
    public ItemType type;

    [JsonProperty("isStackable")]
    public bool isStackable;

    [JsonProperty("weaponType")]
    public WeaponType weaponType;
    public bool ShouldSerializeweaponType() { return type == ItemType.Weapon; }

    [JsonProperty("damage")]
    public int damage;
    public bool ShouldSerializedamage() { return type == ItemType.Weapon; }

    [JsonProperty("toolType")]
    public ToolType toolType;
    public bool ShouldSerializetoolType() { return type == ItemType.Tool; }

    [JsonProperty("power")]
    public int power;
    public bool ShouldSerializepower() { return type == ItemType.Tool || type == ItemType.Ingredient; }

    [JsonProperty("resourceType")]
    public ResourceType resourceType;
    public bool ShouldSerializeresourceType() { return type == ItemType.Resource; }

    [JsonProperty("ingredientType")]
    public IngredientType ingredientType;
    public bool ShouldSerializeingredientType() { return type == ItemType.Ingredient; }

    [JsonProperty("ingredientAttribute")]
    public IngredientAttribute ingredientAttribute;
    public bool ShouldSerializeingredientAttribute() { return type == ItemType.Ingredient; }
}
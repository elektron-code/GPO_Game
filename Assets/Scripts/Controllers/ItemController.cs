using UnityEngine;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq; // Для более гибкой работы с JSON

public class ItemController : MonoBehaviour
{
    private static ItemController _instance;
    public static ItemController Instance { get { return _instance; } }

    private Dictionary<string, JObject> _itemData = new Dictionary<string, JObject>();

    private Dictionary<string, Item> _itemCache = new Dictionary<string, Item>();

    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            _instance = this;
            DontDestroyOnLoad(this.gameObject); // Сохраняем между сценами
        }

        LoadItemsFromJson();
    }

    private void LoadItemsFromJson()
    {
        TextAsset[] itemFiles = Resources.LoadAll<TextAsset>("Data/Items"); // Папка Resources/Data/Items
        foreach (TextAsset file in itemFiles)
        {
            JArray items = JsonConvert.DeserializeObject<JArray>(file.text);
            foreach (JObject item in items)
            {
                string id = item["id"].ToString();
                if (_itemData.ContainsKey(id))
                {
                    Debug.LogError($"Duplicate item ID found: {id} in file: {file.name}");
                }
                else
                {
                    _itemData.Add(id, item);
                }
            }
        }
    }

    // Метод для получения данных предмета 
    public Item GetItem(string id)
    {
        if (_itemCache.ContainsKey(id))
        {
            return _itemCache[id];
        }
        if (_itemData.ContainsKey(id))
        {
            JObject itemData = _itemData[id];
            ItemType type = (ItemType)itemData["type"].ToObject<int>();

            switch (type)
            {
                case ItemType.Resource:
                    return CreateResourceItem(itemData);
                case ItemType.Weapon:
                    return CreateWeaponItem(itemData);
                case ItemType.Tool:
                    return CreateToolItem(itemData);
                case ItemType.Ingredient:
                    return CreateIngredientItem(itemData);
                default:
                    Debug.LogError($"Unknown item type: {type} for item ID: {id}");
                    return null;
            }
        }
        else
        {
            Debug.LogError($"Item with ID {id} not found!");
            return null;
        }
    }

    // Метод для создания экземпляра Resource
    private Resource CreateResourceItem(JObject itemData)
    {
        return new Resource(
            itemData["id"].ToString(),
            itemData["name"].ToString(),
            itemData["description"].ToString(),
            itemData["pathToIcon"].ToString(),
            (bool)itemData["isStackable"],
            (ResourceType)itemData["resourceType"].ToObject<int>()
        );
    }

    private Weapon CreateWeaponItem(JObject itemData)
    {
        return new Weapon(
            itemData["id"].ToString(),
            itemData["name"].ToString(),
            itemData["description"].ToString(),
            itemData["pathToIcon"].ToString(),
            (bool)itemData["isStackable"],
            (WeaponType)itemData["weaponType"].ToObject<int>(),
            itemData["damage"].ToObject<int>()
        );
    }

    private Tool CreateToolItem(JObject itemData)
    {
        return new Tool(
            itemData["id"].ToString(),
            itemData["name"].ToString(),
            itemData["description"].ToString(),
            itemData["pathToIcon"].ToString(),
            (bool)itemData["isStackable"],
            (ToolType)itemData["toolType"].ToObject<int>(),
            itemData["power"].ToObject<int>()
        );
    }

    private Ingredient CreateIngredientItem(JObject itemData)
    {
        return new Ingredient(
            itemData["id"].ToString(),
            itemData["name"].ToString(),
            itemData["description"].ToString(),
            itemData["pathToIcon"].ToString(),
            (bool)itemData["isStackable"],
            (IngredientType)itemData["ingredientType"].ToObject<int>(),
            (IngredientAttribute)itemData["ingredientAttribute"].ToObject<int>(),
            itemData["power"].ToObject<int>()
        );
    }

    // Придобавлении нового типа предмета нужно:
    // Добавить новый метод Create<ТипПредмета>Item
    // Добавить новый case в switch в GetItem()

    // Готово!
}


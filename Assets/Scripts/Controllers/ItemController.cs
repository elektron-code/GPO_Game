using UnityEngine;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq; // Для более гибкой работы с JSON

using System;

/// <summary>
///  Управляет предметами в игре (десереализация, хранение, предоставление)
/// </summary>
public class ItemController : MonoBehaviour
{
    /// <summary>
    /// Хранит в себе список предметов в формате "id, JObject".
    /// </summary>
    private Dictionary<string, JObject> _itemData = new Dictionary<string, JObject>();

    /// <summary>
    /// Хранит в себе список предметов в формате "id, Item".
    /// </summary>
    private Dictionary<string, Item> _itemCache = new Dictionary<string, Item>();

    /// <summary>
    /// Хранит в себе список зелий в формате "id, Potion".
    /// </summary>
    private Dictionary<string, Potion> _potionDictionary = new Dictionary<string, Potion>();

    /// <summary>
    /// Глобальная точка доступа к <see cref="ItemController"/>.
    /// </summary>
    public static ItemController Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject); // Сохраняем между сценами
        }

        LoadItemsFromJson();
    
    }

    /// <summary>
    /// Выполняет десереализацию объектов <see cref="Item"/> из JSON файлов.
    /// </summary>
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

    public int GetLastPotionId()
    {
        string filePath = "Data/Items";
        string json = File.ReadAllText(filePath);
        JArray jsonArray = JArray.Parse(json);
        
        if (jsonArray.Count == 0)
            return 0;
            
        return (int)jsonArray.Last["id"];
    }
    
    public void SavePotionToJson(Potion potion)
    {
        string filePath = "Data/Items";
        
        try
        {
            string jsonOutput = JsonConvert.SerializeObject(potion);
            
            File.WriteAllText(filePath + "potion.json", jsonOutput);
            Debug.Log("Item database saved to JSON: " + filePath);
        }
        catch (Exception e)
        {
            Debug.LogError($"Error saving JSON: {e.Message}");
        }
    }

    /// <summary>
    /// Возвращает готовый объект клааса <see cref="Item"/> по Id.
    /// </summary>
    /// <param name="id"></param>
    /// <returns>Объект <see cref="Item"/>.</returns>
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

    /// <summary>
    /// Создаёт объект класса <see cref="Resource"/>.
    /// </summary>
    /// <param name="itemData"></param>
    /// <returns></returns>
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

    /// <summary>
    /// Создаёт объект класса <see cref="Weapon"/>.
    /// </summary>
    /// <param name="itemData"></param>
    /// <returns></returns>
    private Weapon CreateWeaponItem(JObject itemData)
    {
        return new Weapon(
            itemData["id"].ToString(),
            itemData["name"].ToString(),
            itemData["description"].ToString(),
            itemData["pathToIcon"].ToString(),
            (bool)itemData["isStackable"],
            (WeaponType)itemData["weaponType"].ToObject<int>(),
            itemData["damage"].ToObject<int>(),
            itemData["attackSpeed"].ToObject<float>(),
            itemData["attackRange"].ToObject<float>()
        );
    }

    /// <summary>
    /// Создаёт объект класса <see cref="Tool"/>.
    /// </summary>
    /// <param name="itemData"></param>
    /// <returns></returns>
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
            (IngredientAttribute)itemData["ingredientAttribute"].ToObject<int>(),
            itemData["power"].ToObject<int>()
        );
    }

    // Придобавлении нового типа предмета нужно:
    // Добавить новый метод Create<ТипПредмета>Item
    // Добавить новый case в switch в GetItem()

    // Готово!
}


using UnityEngine;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq; 

/// <summary>
///  Управляет предметами в игре (десереализация, хранение, предоставление)
/// </summary>
public class ItemController : MonoBehaviour
{
    /// <summary>
    /// Хранит в себе список предметов в формате "id, Item".
    /// </summary>
    private Dictionary<string, Item> _itemData = new Dictionary<string, Item>();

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
                Item resultItem = CreateItemFromJObject(item);
                if (_itemData.ContainsKey(resultItem.ID))
                {
                    Debug.LogError($"Duplicate item ID found: {resultItem.ID} in file: {file.name}");
                }
                else
                {
                    _itemData.Add(resultItem.ID, resultItem);
                }
            }
        }
    }

    /// <summary>
    /// Создаёт объект типа <see cref="Item"/> во время десериализации.
    /// </summary>
    /// <param name="item"></param>
    /// <returns>Объект <see cref="Item"/>.</returns>
    private Item CreateItemFromJObject(JObject item)
    {
        string id = item["id"].ToString();
        ItemType type = (ItemType)item["type"].ToObject<int>();
        return type switch
        {
            ItemType.Resource => CreateResourceItem(item),
            ItemType.Weapon => CreateWeaponItem(item),
            ItemType.Tool => CreateToolItem(item),
            ItemType.Ingredient => CreateIngredientItem(item),
            _ => null
        };
    }

    /// <summary>
    /// Возвращает готовый объект клааса <see cref="Item"/> по Id.
    /// </summary>
    /// <param name="id"></param>
    /// <returns>Объект <see cref="Item"/>.</returns>
    public Item GetItem(string id)
    {
        if (_itemData.ContainsKey(id))
        {
            return _itemData[id];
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
    // Добавить новый case в switch в LoadItemsFromJson()

    // Готово!
}


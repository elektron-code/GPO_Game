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
    /// Путь до папки с файлами, где хранятся данны о предметах.
    /// </summary>
    private const string _pathToJsonFiles = "Data/Items";

    /// <summary>
    /// Хранит в себе список предметов в формате "id, Item".
    /// </summary>
    private Dictionary<string, Item> _itemData = new Dictionary<string, Item>();

    /// <summary>
    /// Список впервые созданных зелий для их последующего сохранения в JSON файл.
    /// </summary>
    private List<Potion> _newPotions = new List<Potion>();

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

    private void OnDisable()
    {
        PotionSerializer.AppendPotionsList(_newPotions);
        Destroy(this.gameObject);
    }

    /// <summary>
    /// Выполняет десереализацию объектов <see cref="Item"/> из JSON файлов.
    /// </summary>
    private void LoadItemsFromJson()
    {
        TextAsset[] itemFiles = Resources.LoadAll<TextAsset>(_pathToJsonFiles); // Папка Resources/Data/Items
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
            ItemType.Potion => CreatePotion(item),
            ItemType.Food => CreateFoodItem(item),
            _ => null
        };
    }

    /// <summary>
    /// Добаляет впервые созданное зелье в общую базу предметов.
    /// </summary>
    /// <param name="potion"></param>
    public void AddNewPotion(Potion potion)
    {
        if (GetItem(potion.ID) != null)
        {
            Debug.Log($"Попытка добавить существующее зелье: {potion.ID} - {potion.Name}");
            return;
        }
        else
        {
            Debug.Log($"Добавляю новое зелье: {potion.ID} - {potion.Name}");
            _itemData.Add(potion.ID, potion);

            _newPotions.Add(potion);
        }
    }

    /// <summary>
    /// Возвращает готовый объект клааса <see cref="Item"/> по Id.
    /// null если объекта с таким id нету.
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
            Debug.Log($"Item with ID {id} not found!");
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
            itemData["power"].ToObject<float>(),
            itemData["attackRange"].ToObject<float>(),
            itemData["attackSpeed"].ToObject<float>()
        );
    }
    
    /// <summary>
    /// Создаёт объект класса <see cref="Food"/>.
    /// </summary>
    /// <param name="itemData"></param>
    /// <returns></returns>
    private Food CreateFoodItem(JObject itemData)
    {
        return new Food(
            itemData["id"].ToString(),
            itemData["name"].ToString(),
            itemData["description"].ToString(),
            itemData["pathToIcon"].ToString(),
            (bool)itemData["isStackable"],
            itemData["hungerRestore"].ToObject<int>()
        );
    }

    /// <summary>
    /// Создаёт объект класса <see cref="Ingredient"/>.
    /// </summary>
    /// <param name="itemData"></param>
    /// <returns></returns>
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

    /// <summary>
    /// Создаёт объект класса <see cref="Potion"/>.
    /// </summary>
    /// <param name="itemData"></param>
    /// <returns></returns>
    private Potion CreatePotion(JObject item)
    {
        string id = item["id"].ToString();
        string name = item["name"].ToString();
        string description = item["description"].ToString();
        string pathToIcon = item["pathToIcon"].ToString();
        bool isStackable = (bool)item["isStackable"];
        string colorHex = item["potionColor"].ToString();
        ColorUtility.TryParseHtmlString("#" + colorHex, out Color color);

        JObject effectData = item["potionEffect"] as JObject;

        PotionEffect effect = CreatePotionEffectFromJObject(effectData);

        if (effect == null)
        {
            Debug.LogError($"Failed to create PotionEffect for item ID: {id}. Item creation aborted.");
            return null;
        }

        return new Potion(id, name, description, pathToIcon, isStackable, effect, color);
    }


    private PotionEffect CreatePotionEffectFromJObject(JObject effectJObject)
    {
        if (effectJObject == null) return null;

        string effectTypeName = effectJObject["effectType"]?.ToString();
        float duration = (float)effectJObject["duration"];
        float power = (float)effectJObject["power"];

        // Создаем эффект через фабрику
        PotionEffect baseEffect = PotionEffectFactory.CreateEffect(effectTypeName, duration, power);

        if (baseEffect == null)
        {
            Debug.LogError($"Failed to create effect instance for type: {effectTypeName}");
            return null;
        }

        // Если это композит, заполняем его вложенными эффектами
        if (baseEffect is CompositeEffect compositeEffect)
        {
            JArray nestedArray = effectJObject["subEffects"] as JArray;
            if (nestedArray != null)
            {
                List<PotionEffect> loadedEffects = new List<PotionEffect>();

                foreach (JToken nestedToken in nestedArray)
                {
                    // Рекурсивный вызов для восстановления вложенного эффекта
                    JObject nestedJObject = nestedToken.ToObject<JObject>();
                    PotionEffect nestedEffect = CreatePotionEffectFromJObject(nestedJObject);

                    if (nestedEffect != null)
                    {
                        loadedEffects.Add(nestedEffect);
                    }
                }
                return PotionEffectFactory.CreateCompositeEffect(duration, power, loadedEffects);
            }
        }

        return baseEffect;
    }

    // Придобавлении нового типа предмета нужно:
    // Добавить новый метод Create<ТипПредмета>Item
    // Добавить новый case в switch в CreateItemFromJObject()

    // Готово!
}


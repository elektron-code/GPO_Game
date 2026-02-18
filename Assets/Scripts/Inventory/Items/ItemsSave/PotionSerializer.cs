using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using UnityEngine;


/// <summary>
/// Выполняет сериализацию объектов класса Potion.
/// </summary>
public static class PotionSerializer
{
    private const string _filePath = "Data/Items/Potions.json";

    /// <summary>
    /// Добавляет список зелий в существующий JSON файл. 
    /// Если файл не существует, он будет создан.
    /// </summary>
    /// <param name="potionsToAppend">Список зелий для добавления.</param>
    public static void AppendPotionsList(List<Potion> potionsToAppend)
    {
        if (potionsToAppend == null || potionsToAppend.Count == 0)
        {
            Debug.LogWarning("List of potions to append is empty. Nothing saved.");
            return;
        }

        JArray existingArray = new JArray();

        // Считываем существующий файл, если он есть
        if (File.Exists(_filePath))
        {
            try
            {
                string existingJson = File.ReadAllText(_filePath);

                // Пытаемся десериализовать содержимое как JArray
                JToken token = JToken.Parse(existingJson);

                if (token is JArray array)
                {
                    existingArray = array;
                }
                else if (token is JObject)
                {
                    // Если файл содержит только один объект (не массив), обрабатываем это как ошибку или оборачиваем
                    Debug.LogError($"Existing file at {_filePath} contains a single JObject, not a JArray. Skipping append.");
                    return;
                }
            }
            catch (JsonReaderException)
            {
                Debug.LogError($"Could not parse existing JSON file at {_filePath}. File will be overwritten with new data.");
                // Если файл поврежден, existingArray останется пустым, и мы просто перезапишем его.
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"Error reading existing file {_filePath}: {ex.Message}. File will be overwritten.");
            }
        }

        // Преобразуем новые зелья в JObject
        foreach (Potion potion in potionsToAppend)
        {
            existingArray.Add(PotionToJObject(potion));
        }

        // Записываем объединенный массив обратно
        var settings = new JsonSerializerSettings
        {
            Formatting = Formatting.Indented
        };

        string finalJsonContent = JsonConvert.SerializeObject(existingArray, settings);

        try
        {
            File.WriteAllText(_filePath, finalJsonContent);
            Debug.Log($"Successfully appended {potionsToAppend.Count} potions. Total items in file: {existingArray.Count}");
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"Error writing updated potion save file {_filePath}: {ex.Message}");
        }
    }

    /// <summary>
    /// Сохраняет список зелий в JSON файл. Перезаписывает файл целиком.
    /// Не используется.
    /// </summary>
    /// <param name="potionsToSave">Список зелий для сохранения.</param>
    public static void SavePotionsList(List<Potion> potionsToSave)
    {
        List<JObject> potionDataList = new List<JObject>();

        foreach (Potion potion in potionsToSave)
        {
            potionDataList.Add(PotionToJObject(potion));
        }

        JArray finalArray = new JArray(potionDataList);

        var settings = new JsonSerializerSettings
        {
            Formatting = Formatting.Indented
        };

        string jsonContent = JsonConvert.SerializeObject(finalArray, settings);

        try
        {
            File.WriteAllText(_filePath, jsonContent);
            Debug.Log($"Successfully saved {potionsToSave.Count} potions to: {_filePath}");
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"Error writing potion save file {_filePath}: {ex.Message}");
        }
    }

    /// <summary>
    /// Создает JObject, готовый к сохранению в формате, который читает ItemController.
    /// </summary>
    public static JObject PotionToJObject(Potion potion)
    {
        JObject potionJObject = new JObject
        {
            {"id", potion.ID},
            {"name", potion.Name},
            {"description", potion.Description},
            {"pathToIcon", potion.IconPath},
            {"isStackable", potion.IsStackable},
            // Важно: Преобразуем ItemType в int
            {"type", (int)ItemType.Potion},
            {"potionColor", ColorUtility.ToHtmlStringRGB(potion.GetPotionColor) }
        };

        // Сериализация эффекта 
        if (potion.GetPotionEffect != null)
        {
            potionJObject.Add("potionEffect", SerializeEffect(potion.GetPotionEffect));
        }
        else
        {
            potionJObject.Add("potionEffect", JValue.CreateNull());
        }

        return potionJObject;
    }

    /// <summary>
    /// Рекурсивная сериализация любого PotionEffect.
    /// </summary>
    private static JObject SerializeEffect(PotionEffect effect)
    {
        if (effect == null) return null;

        JObject effectJObject = new JObject
        {
            {"effectType", effect.GetType().Name},
            {"duration", effect.GetDuration},
            {"power", effect.GetPower}
        };

        // Если это композитный эффект - добавляем вложенные эффекты
        if (effect is CompositeEffect composite)
        {
            JArray subEffectsArray = new JArray();
            foreach (var subEffect in composite.GetEffects()) 
            {
                subEffectsArray.Add(SerializeEffect(subEffect));
            }
            effectJObject.Add("subEffects", subEffectsArray);
        }

        return effectJObject;
    }
}

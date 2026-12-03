using Newtonsoft.Json;
using UnityEngine;

/// <summary>
/// Конфигурация для системы сохранения/загрузки.
/// </summary>
public class SaveLoadConfig : MonoBehaviour
{
    /// <summary>
    /// Настройки сериализатора Newtonsoft.Json.
    /// </summary>
    public JsonSerializerSettings SerializerSettings { get; }

    public SaveLoadConfig()
    {
        // Инициализируем настройки
        SerializerSettings = new JsonSerializerSettings
        {
            // Auto позволяет сохранять классы-наследники
            TypeNameHandling = TypeNameHandling.Auto,

            // Сохраняет квест один раз
            PreserveReferencesHandling = PreserveReferencesHandling.Objects,
            Formatting = Formatting.Indented,
            ReferenceLoopHandling = ReferenceLoopHandling.Ignore
        };
    }
}

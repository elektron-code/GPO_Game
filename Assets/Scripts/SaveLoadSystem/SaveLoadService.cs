using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Newtonsoft.Json;
using VContainer;

/// <summary>
/// Обеспечивает сохранение/загрузку игровых данных.
/// </summary>
public class SaveLoadService : ISaveLoadService
{
    /// <summary>
    /// Путь сохранения сейва.
    /// </summary>
    private readonly string _saveFilePath;

    /// <summary>
    /// Коллекция ссылок на скрипты с сохраняемыми данными.
    /// </summary>
    private readonly HashSet<ISaveable> _saveables = new HashSet<ISaveable>();

    /// <summary>
    /// Объект игровых данных.
    /// </summary>
    private GameData _currentGameData = new GameData();

    /// <summary>
    /// Конфигурация сервиса сохранений/загрузки.
    /// </summary>
    [Inject] private SaveLoadConfig _config;

    /// <summary>
    /// Создает экземпляр класса <see cref="SaveLoadService"></see>
    /// </summary>
    public SaveLoadService()
    {
        string projectRoot = Directory.GetParent(Application.dataPath).FullName;
        string savesFolder = Path.Combine(projectRoot, "Saves");

        _saveFilePath = Path.Combine(savesFolder, "savegame.json");
    }

    /// <summary>
    /// Добавляет ссылку на скрипт с сохраняемыми данными.
    /// </summary>
    /// <param name="saveable"></param>
    public void Register(ISaveable saveable) => _saveables.Add(saveable);

    /// <summary>
    /// Удаляет ссылку на скрипт с сохраняемыми данными.
    /// </summary>
    /// <param name="saveable"></param>
    public void Unregister(ISaveable saveable) => _saveables.Remove(saveable);

    /// <summary>
    /// Сохраняет игру.
    /// </summary>
    public void SaveGame()
    {
        // Собираем данные со всех зарегистрированных систем
        foreach (var saveable in _saveables)
        {
            saveable.SaveData(_currentGameData);
        }

        // Сериализуем и записываем в файл
        string json = JsonConvert.SerializeObject(_currentGameData, _config.SerializerSettings);
        File.WriteAllText(_saveFilePath, json);

        Debug.Log($"[SaveLoadService] Игра сохранена! Путь: {_saveFilePath}");
    }

    /// <summary>
    /// Загружает игру.
    /// </summary>
    public void LoadGame()
    {
        if (!File.Exists(_saveFilePath))
        {
            Debug.LogWarning("[SaveLoadService] Файл сохранения не найден!");
            return;
        }

        // Читаем и десериализуем JSON
        string json = File.ReadAllText(_saveFilePath);
        _currentGameData = JsonConvert.DeserializeObject<GameData>(json, _config.SerializerSettings) 
            ?? new GameData();

        // Рассылаем загруженные данные всем системам
        foreach (var saveable in _saveables)
        {
            saveable.LoadData(_currentGameData);
        }

        Debug.Log("[SaveLoadService] Игра загружена!");
    }
}

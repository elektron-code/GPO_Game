using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Newtonsoft.Json;

public class SaveLoadService : ISaveLoadService
{
    private readonly string _saveFilePath;
    private readonly HashSet<ISaveable> _saveables = new HashSet<ISaveable>();
    private GameData _currentGameData = new GameData();

    public SaveLoadService()
    {
        string projectRoot = Directory.GetParent(Application.dataPath).FullName;
        string savesFolder = Path.Combine(projectRoot, "Saves");

        _saveFilePath = Path.Combine(savesFolder, "savegame.json");
    }

    public void Register(ISaveable saveable) => _saveables.Add(saveable);
    public void Unregister(ISaveable saveable) => _saveables.Remove(saveable);

    public void SaveGame()
    {
        // 1. Собираем данные со всех зарегистрированных систем
        foreach (var saveable in _saveables)
        {
            saveable.SaveData(_currentGameData);
        }

        // 2. Сериализуем и записываем в файл (с отступами для читаемости)
        string json = JsonConvert.SerializeObject(_currentGameData, Formatting.Indented);
        File.WriteAllText(_saveFilePath, json);

        Debug.Log($"[SaveLoadService] Игра сохранена! Путь: {_saveFilePath}");
    }

    public void LoadGame()
    {
        if (!File.Exists(_saveFilePath))
        {
            Debug.LogWarning("[SaveLoadService] Файл сохранения не найден!");
            return;
        }

        // 1. Читаем и десериализуем JSON
        string json = File.ReadAllText(_saveFilePath);
        _currentGameData = JsonConvert.DeserializeObject<GameData>(json) ?? new GameData();

        // 2. Рассылаем загруженные данные всем системам
        foreach (var saveable in _saveables)
        {
            saveable.LoadData(_currentGameData);
        }

        Debug.Log("[SaveLoadService] Игра загружена!");
    }
}

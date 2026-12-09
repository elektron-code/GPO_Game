using UnityEngine;
using System;
using VContainer;
using Unity.VisualScripting;

/// <summary>
/// Содержит методы для управления экономикой игры.
/// </summary>
public class EconomyManager : MonoBehaviour, ISaveable
{
    /// <summary>
    /// Ссылка на сервис сохранения/загрузки.
    /// </summary>
    [Inject] private ISaveLoadService _saveLoadService;

    /// <summary>
    /// Текущее количестов монет у игрока.
    /// </summary>
    public int CurrentCoins { get; private set; }

    /// <summary>
    /// Событие оповещения изменения количества монет.
    /// </summary>
    public System.Action<int> OnCoinsChanged;

    private void Start()
    {
        if(_saveLoadService != null)
        {
            _saveLoadService.Register(this);
        }
        //Debug.Log("economy manager created");
    }

    private void OnDestroy()
    {
        if (_saveLoadService != null)
        {
            _saveLoadService.Unregister(this);
        }
    }

    /// <summary>
    /// Добавляет монеты игроку.
    /// </summary>
    /// <param name="amount">Количество монет, которое нужно добавить.</param>
    public void AddCoins(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        CurrentCoins += amount;
        OnCoinsChanged?.Invoke(CurrentCoins);
        Debug.Log($"Добавлено {amount} монет");
    }

    /// <summary>
    /// Реализует метод сохранения интерфейса ISaveable.
    /// </summary>
    /// <param name="data"></param>
    public void SaveData(GameData data)
    {
        if (data != null)
        {
            data.EconomySaveData.CoinsAmmout = CurrentCoins;
        }    
    }

    /// <summary>
    /// Реализует метод загрузки интерфейса ISaveable.
    /// </summary>
    /// <param name="data"></param>
    public void LoadData(GameData data)
    {
        if (data != null)
        {
            CurrentCoins = data.EconomySaveData.CoinsAmmout;
            OnCoinsChanged?.Invoke(CurrentCoins);
        }
    }
}

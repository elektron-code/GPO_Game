using UnityEngine;
using System;
using System.Xml.Serialization;
using Unity.VisualScripting;

/// <summary>
/// Содержит методы для управления экономикой игры.
/// </summary>
public class EconomyManager : MonoBehaviour
{
    public static EconomyManager Instance;

    /// <summary>
    /// Текущее количестов монет у игрока.
    /// </summary>
    public int CurrentCoins { get; private set; }

    /// <summary>
    /// Событие оповещения изменения количества монет.
    /// </summary>
    public System.Action<int> OnCoinsChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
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
}

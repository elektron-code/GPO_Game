using UnityEngine;
using VContainer;

/// <summary>
/// Хранит механики игрока.
/// </summary>
public class Player : MonoBehaviour
{
    /// <summary>
    /// Компонент для передвижения персонажа.
    /// </summary>
    private PlayerMovement _playerMovement;

    private Health _health;

    /// <summary>
    /// Ссылка на экземпляр <see cref="Player"/>.
    /// </summary>
    public static Player Instance { get; private set; }

    private void Awake()
    {
        Instance = this;

        _playerMovement = GetComponent<PlayerMovement>();
        _health = GetComponent<Health>();
    }

    private void Start()
    {
    }
}
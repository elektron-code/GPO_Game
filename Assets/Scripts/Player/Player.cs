using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Хранит механики игрока.
/// </summary>
public class Player : MonoBehaviour
{
    /// <summary>
    /// Звук шагов.
    /// </summary>
    [SerializeField] private AudioSource _stepsSound;

    /// <summary>
    /// Звук взмаха меча.
    /// </summary>
    [SerializeField] private AudioSource _swingSwordSound;

    /// <summary>
    /// Компонент для передвижения персонажа.
    /// </summary>
    private PlayerMovement _playerMovement;

    /// <summary>
    /// Ссылка на экземпляр <see cref="Player"/>.
    /// </summary>
    public static Player Instance { get; private set; }

    private void Awake()
    {
        Instance = this;

        _playerMovement = GetComponent<PlayerMovement>();
    }

    private void Start()
    {
        // Подписываемся на события движения
        if (_playerMovement != null)
        {
            _playerMovement.OnWalkingStateChanged += HandleFootsteps;
        }
    }

    private void FixedUpdate()
    {
        if (Time.timeScale == 0) return;

    }

    private void Update()
    {
        // Управление состоянием игрового ввода
        if (Time.timeScale == 0)
        {
            // Останавливаем звук шагов при паузе
            if (_stepsSound.isPlaying)
            {
                _stepsSound.Stop();
            }
        }
    }

    /// <summary>
    /// Воспроизводит звук шагов.
    /// </summary>
    private void HandleFootsteps(bool isWalking)
    {
        if (isWalking)
        {
            if (!_stepsSound.isPlaying)
            {
                _stepsSound.Play();
            }
        }
        else
        {
            if (_stepsSound.isPlaying)
            {
                _stepsSound.Stop();
            }
        }
    }
}
using UnityEngine;
using VContainer;

/// <summary>
/// Хранит механики игрока.
/// </summary>
public class Player : MonoBehaviour, ISaveable
{
    /// <summary>
    /// Компонент для передвижения персонажа.
    /// </summary>
    private PlayerMovement _playerMovement;

    /// <summary>
    /// Компонент для здоровья персонажа.
    /// </summary>
    private Health _health;

    /// <summary>
    /// Ссылка на сервис с методами сохранения и загрузки данных.
    /// </summary>
    [Inject] private ISaveLoadService _saveLoadService;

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
        _saveLoadService?.Register(this);
    }

    // ВРЕМЕННЫЙ МЕТОД ДЛЯ ТКСТИРОВАНИЯ СОХРАНЕНИЯ И ЗАГРУЗКИ ДАННЫХ
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            _saveLoadService.SaveGame();
        }
        if (Input.GetKeyDown(KeyCode.L))
        {
            _saveLoadService.LoadGame();
        }
    }

    private void OnDestroy()
    {
        _saveLoadService?.Unregister(this);
    }

    /// <summary>
    /// Реализует метод сохранения интерфейса ISaveable.
    /// </summary>
    /// <param name="data"></param>
    public void SaveData(GameData data)
    {
        // Сохраняем позицию
        data.PlayerSaveData.Position[0] = transform.position.x;
        data.PlayerSaveData.Position[1] = transform.position.y;
        data.PlayerSaveData.Position[2] = transform.position.z;


        // Сохраняем здоровье
        if (_health != null)
        {
            data.PlayerSaveData.CurrentHealth = _health.CurrentHealth;
            data.PlayerSaveData.MaxHealth = _health.MaxHealth;
        }
    }

    /// <summary>
    /// Реализует метод загрузки интерфейса ISaveable.
    /// </summary>
    /// <param name="data"></param>
    public void LoadData(GameData data)
    {
        transform.position = new Vector3(
            data.PlayerSaveData.Position[0],
            data.PlayerSaveData.Position[1],
            data.PlayerSaveData.Position[2]);
        
        // Загружаем здоровье
        if (_health != null)
        {
            _health.SetHealth(data.PlayerSaveData.CurrentHealth, data.PlayerSaveData.MaxHealth);
        }
    }
}
using UnityEngine;
using VContainer;
using VContainer.Unity;

/// <summary>
/// Обеспечивает появление игрока на сцене.
/// </summary>
public class PlayerSpawner : MonoBehaviour
{
    [Inject] private IObjectResolver _container;

    [Header("Player")]
    [SerializeField] private GameObject _playerPrefab;
    [SerializeField] private Transform _spawnPoint;

    void Start()
    {
        GameObject playerGO = _container.Instantiate(_playerPrefab, _spawnPoint);

        PlayerEvents.OnPlayerSpawned?.Invoke(playerGO.transform);
    }
}

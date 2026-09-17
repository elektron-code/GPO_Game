using System.Collections.Generic;
using UnityEngine;

public class PlayerEffectsUIManager : MonoBehaviour
{
    [SerializeField] private GameObject _statusEffectUIPrefab;
    [SerializeField] private Transform _statusEffectPanel;
    [SerializeField] private int _initialPoolSize = 6;
    [SerializeField] private float _updateInterval = 1f; // обновление таймеров

    private EffectContainer _playerEffectContainer;
    private List<StatusEffectUI> _effects = new List<StatusEffectUI>();

    private void Awake()
    {
        PlayerEvents.OnPlayerSpawned += OnPlayerSpawned;
        InitializeUI(_initialPoolSize);
    }

    private void InitializeUI(int count)
    {
        for (int i = 0; i < count; i++)
        {
            GameObject go = Instantiate(_statusEffectUIPrefab, _statusEffectPanel);
            var icon = go.GetComponent<StatusEffectUI>();
            icon.SetEffect(null);
            _effects.Add(icon);
        }
    }

    private void OnEffectAdded(ActiveEffect effect)
    {
        // Находим свободную иконку
        StatusEffectUI icon = GetFreeIcon();
        if (icon == null)
        {
            // Если нет свободной — создаём новую
            icon = CreateIcon();
        }

        icon.SetEffect(effect);
    }

    private void OnEffectRemoved(ActiveEffect effect)
    {
        // Находим иконку с этим эффектом и деактивируем
        foreach (var icon in _effects)
        {
            if (icon.IsActive && icon.GetActiveEffect == effect)
            {
                icon.SetEffect(null); // деактивирует иконку
                break;
            }
        }
    }

    private StatusEffectUI CreateIcon()
    {
        GameObject go = Instantiate(_statusEffectUIPrefab, _statusEffectPanel);
        var icon = go.GetComponent<StatusEffectUI>();
        icon.SetEffect(null); // сразу скрываем
        _effects.Add(icon);
        return icon;
    }

    private StatusEffectUI GetFreeIcon()
    {
        foreach (var icon in _effects)
        {
            if (!icon.IsActive)
                return icon;
        }
        return null;
    }

    private void OnPlayerSpawned(Transform player)
    {
        // Если старый контейнер был — отписываемся
        if (_playerEffectContainer != null)
        {
            _playerEffectContainer.OnEffectAdded -= OnEffectAdded;
            _playerEffectContainer.OnEffectRemoved -= OnEffectRemoved;
        }

        _playerEffectContainer = player.GetComponent<EffectContainer>();

        if (_playerEffectContainer != null)
        {
            _playerEffectContainer.OnEffectAdded += OnEffectAdded;
            _playerEffectContainer.OnEffectRemoved += OnEffectRemoved;

            // Инициализируем уже активные эффекты (если есть)
            foreach (var active in _playerEffectContainer.GetActiveEffects())
            {
                OnEffectAdded(active);
            }
        }
    }

    private void OnDestroy()
    {
        if (_playerEffectContainer != null)
        {
            _playerEffectContainer.OnEffectAdded -= OnEffectAdded;
            _playerEffectContainer.OnEffectRemoved -= OnEffectRemoved;
        }
        PlayerEvents.OnPlayerSpawned -= OnPlayerSpawned;
    }
}

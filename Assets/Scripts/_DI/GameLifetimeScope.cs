using UnityEngine;
using VContainer;
using VContainer.Unity;

public class GameLifetimeScope : LifetimeScope
{
    // SO для алхимии
    [Header("AlchemyConfigs")]
    [SerializeField] private AlchemyRules _alchemyRules;
    [SerializeField] private StatusEffectLevelConfig _statusEffectLevelConfig;
    [SerializeField] private EffectParams _statusEffectParams;


    [Header("LootSystem")]
    [SerializeField] private GameObject _worldItemPrefab;

    [Header("Погода и время суток (необязательно)")]
    [SerializeField] private DayNightCycle _dayNightCycle;
    [SerializeField] private WeatherSystem _weatherSystem;

    private void EnsureWeatherAndTime()
    {
        if (_dayNightCycle == null) _dayNightCycle = FindFirstObjectByType<DayNightCycle>(FindObjectsInactive.Include);
        if (_weatherSystem == null) _weatherSystem = FindFirstObjectByType<WeatherSystem>(FindObjectsInactive.Include);

        if (_dayNightCycle != null && _weatherSystem != null) return;

        var go = new GameObject("WeatherAndTime");
        if (_dayNightCycle == null) _dayNightCycle = go.AddComponent<DayNightCycle>();
        if (_weatherSystem == null)
        {
            _weatherSystem = go.AddComponent<WeatherSystem>();
            if (FindFirstObjectByType<WeatherRenderer>(FindObjectsInactive.Include) == null)
                go.AddComponent<WeatherRenderer>();
        }
    }

    protected override void Configure(IContainerBuilder builder)
    {
        // === Меню паузы ===
        builder.RegisterComponentInHierarchy<PauseMenuEvents>();

        // === БД с предметами ===
        builder.Register<ItemCatalog>(Lifetime.Singleton).As<IItemCatalog>();

        // === Инвентарь ===
        // Логика инвентаря
        builder.Register<Inventory>(Lifetime.Singleton).As<IInventory>();

        // Перетаскиваемый предмет
        builder.RegisterComponentInHierarchy<InventoryCursor>().As<IInventoryCursor>();

        // Подсказка при наведении на предмет в инвентаре
        builder.RegisterComponentInHierarchy<TooltipController>().As<ITooltipService>();

        // UI инвентаря 
        builder.RegisterComponentInHierarchy<InventoryUIManager>();

        // Ловит клики вне инвентаря для выбрасывания предметов
        builder.RegisterComponentInHierarchy<DropZone>();

        // Обрабатывает выбрасывание предметов
        builder.RegisterComponentInHierarchy<ItemDropHandler>();

        // Обрабатывает нажатия по слотам инвентаря
        builder.Register<InventoryDragDropHandler>(Lifetime.Singleton);

        // Управляет активным слотом хотбара
        builder.RegisterComponentInHierarchy<HotbarSelectionManager>();

        // Контроллер (как фасад над инвентарём) для обратной совместимости.
        builder.RegisterComponentInHierarchy<InventoryController>();

        // === Логика вкладок (Инвентарь, карта, внутриигровое меню) ===
        builder.RegisterComponentInHierarchy<MenuController>();

        // Переключает вкладки
        builder.RegisterComponentInHierarchy<TabsController>();

        // === Карта мира (данные заполняет WorldGenerator) ===
        builder.Register<WorldContext>(Lifetime.Singleton);
        builder.RegisterBuildCallback(WorldMapView.InjectAll);

        // === Погода и смена дня/ночи ===
        EnsureWeatherAndTime();
        builder.RegisterComponent(_dayNightCycle);
        builder.RegisterComponent(_weatherSystem);

        // Переключает подвкладки инвентаря
        builder.RegisterComponentInHierarchy<InventoryPagesController>();

        // === Инициализирует сцену (генерация мира и пр.) ===
        builder.RegisterComponentInHierarchy<HubInitializer>();

        // Хп бар для передачи в Health игрока
        builder.RegisterComponentInHierarchy<HealthBar>();
        builder.RegisterComponentInHierarchy<HungerBar>();

        // === Уведомления о поднятии предмета ===
        builder.RegisterComponentInHierarchy<PickupPopupHandler>().As<IPickupPopupService>();

        // === Управление логикой сундуков (зависимости не внедряются если заранее разместить на сцене несколько сундуков) === 
        //                                 (работает нормально если создавать сундуки через Instantiate)
        builder.RegisterComponentInHierarchy<StorageInputHandler>();
        builder.RegisterComponentInHierarchy<StorageUIManager>();
        builder.RegisterComponentInHierarchy<Storage>();

        // === Конфиги (SO) для алхимии ===
        builder.RegisterInstance(_alchemyRules);

        // === Система алхимии ===
        builder.Register<AlchemySystem>(Lifetime.Singleton);
        builder.RegisterComponentInHierarchy<AlchemyController>();
        builder.Register<PotionDataGenerator>(Lifetime.Singleton).As<IPotionDataGenerator>();

        // === Конфиги (SO) для эффектов === 
        builder.RegisterInstance(_statusEffectLevelConfig);
        builder.RegisterInstance(_statusEffectParams);

        // === Фабрика эффектов ===
        builder.Register<StatusEffectFactory>(Lifetime.Singleton).As<IStatusEffectFactory>();

        // === Префаб предмета в мире ===
        builder.RegisterInstance(_worldItemPrefab);
        // Для теста системы лута. (После тестов эти объекты поулчают зависимости через _container.Instantiate)
        builder.RegisterComponentInHierarchy<LootComponent>();
    }
}

using UnityEngine;
using VContainer;
using VContainer.Unity;

public class Kirills_SceneLifetimeScope : LifetimeScope
{
    // SO для алхимии
    [Header("AlchemyConfigs")]
    [SerializeField] private AlchemyRules _alchemyRules;
    [SerializeField] private StatusEffectLevelConfig _statusEffectLevelConfig;
    [SerializeField] private EffectParams _statusEffectParams;


    [Header("LootSystem")]
    [SerializeField] private GameObject _worldItemPrefab;

    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterComponentInHierarchy<PlayerSpawner>();
        // === Система ввода ===
        builder.Register<GameInput>(Lifetime.Singleton).As<IGameInput>();

        // === Новая система загрузки сцен ===
        builder.Register<SceneLoader>(Lifetime.Singleton).As<ISceneLoader>();

        // === Загрузочный экран между сценами ===
        builder.Register<LoadingScreen>(Lifetime.Singleton).As<ILoadingScreen>();

        // === Система управления состоянием игры ===
        builder.Register<GameStateController>(Lifetime.Singleton).As<IGameStateController>();

        // === AudioManager ===
        builder.RegisterComponentInHierarchy<AudioManager>()
               .As<IMusicPlayer>()
               .As<ISFXPlayer>()
               .As<IAmbientPlayer>()
               .As<IAudioSettings>()
               .As<IDialoguePlayer>();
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

        // === Менеджер экономики ===
        builder.RegisterComponentInHierarchy<EconomyManager>();
        
        // === UI монет ===
        builder.RegisterComponentInHierarchy<CoinsUI>();

        // === Префаб предмета в мире ===
        builder.RegisterInstance(_worldItemPrefab);

        // === Обработчик сохранения/загрузки предметов в мире ===
        builder.RegisterComponentInHierarchy<WorldItemsSaveLoadHandler>();

        // === Конфигурация обработчика сохранений/загрузки ===
        builder.Register<SaveLoadConfig>(Lifetime.Singleton);

        // Для теста системы лута. (После тестов эти объекты поулчают зависимости через _container.Instantiate)
        builder.RegisterComponentInHierarchy<LootComponent>();

        // === Логика жизненного цикла игрока ===
        builder.RegisterComponentInHierarchy<RespawnService>().As<IRespawnService>();
        builder.RegisterComponentInHierarchy<PlayerDeathHandler>();

        // === Логика экрана смерти ===
        builder.RegisterComponentInHierarchy<DeathScreenView>();

        // === Система сохранений ===
        builder.Register<SaveLoadService>(Lifetime.Singleton).As<ISaveLoadService>();

        // === Система квестов ===
        builder.RegisterComponentInHierarchy<QuestsBoardInteraction>();
        builder.RegisterComponentInHierarchy<QuestManager>();
        builder.RegisterComponentInHierarchy<QuestGenerator>();
    }
}

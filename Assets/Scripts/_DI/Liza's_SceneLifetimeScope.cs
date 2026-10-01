using UnityEngine;
using VContainer;
using VContainer.Unity;

public class Kirills_SceneLifetimeScope : LifetimeScope
{
    // SO ��� �������
    [Header("AlchemyConfigs")]
    [SerializeField] private AlchemyRules _alchemyRules;
    [SerializeField] private StatusEffectLevelConfig _statusEffectLevelConfig;
    [SerializeField] private EffectParams _statusEffectParams;


    [Header("LootSystem")]
    [SerializeField] private GameObject _worldItemPrefab;

    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterComponentInHierarchy<PlayerSpawner>();
        // === ������� ����� ===
        builder.Register<GameInput>(Lifetime.Singleton).As<IGameInput>();

        // === ����� ������� �������� ���� ===
        builder.Register<SceneLoader>(Lifetime.Singleton).As<ISceneLoader>();

        // === ����������� ����� ����� ������� ===
        builder.Register<LoadingScreen>(Lifetime.Singleton).As<ILoadingScreen>();

        // === ������� ���������� ���������� ���� ===
        builder.Register<GameStateController>(Lifetime.Singleton).As<IGameStateController>();

        // === AudioManager ===
        builder.RegisterComponentInHierarchy<AudioManager>()
               .As<IMusicPlayer>()
               .As<ISFXPlayer>()
               .As<IAmbientPlayer>()
               .As<IAudioSettings>()
               .As<IDialoguePlayer>();
        // === ���� ����� ===
        builder.RegisterComponentInHierarchy<PauseMenuEvents>();

        // === �� � ���������� ===
        builder.Register<ItemCatalog>(Lifetime.Singleton).As<IItemCatalog>();

        // === ��������� ===
        // ������ ���������
        builder.Register<Inventory>(Lifetime.Singleton).As<IInventory>();

        // ��������������� �������
        builder.RegisterComponentInHierarchy<InventoryCursor>().As<IInventoryCursor>();

        // ��������� ��� ��������� �� ������� � ���������
        builder.RegisterComponentInHierarchy<TooltipController>().As<ITooltipService>();

        // UI ��������� 
        builder.RegisterComponentInHierarchy<InventoryUIManager>();

        // ����� ����� ��� ��������� ��� ������������ ���������
        builder.RegisterComponentInHierarchy<DropZone>();

        // ������������ ������������ ���������
        builder.RegisterComponentInHierarchy<ItemDropHandler>();

        // ������������ ������� �� ������ ���������
        builder.Register<InventoryDragDropHandler>(Lifetime.Singleton);

        // ��������� �������� ������ �������
        builder.RegisterComponentInHierarchy<HotbarSelectionManager>();

        // ���������� (��� ����� ��� ���������) ��� �������� �������������.
        builder.RegisterComponentInHierarchy<InventoryController>();

        // === ������ ������� (���������, �����, ������������� ����) ===
        builder.RegisterComponentInHierarchy<MenuController>();

        // ����������� �������
        builder.RegisterComponentInHierarchy<TabsController>();

        // ����������� ���������� ���������
        builder.RegisterComponentInHierarchy<InventoryPagesController>();

        // === �������������� ����� (��������� ���� � ��.) ===
        builder.RegisterComponentInHierarchy<HubInitializer>();

        // �� ��� ��� �������� � Health ������
        builder.RegisterComponentInHierarchy<HealthBar>();
        builder.RegisterComponentInHierarchy<HungerBar>();

        // === ����������� � �������� �������� ===
        builder.RegisterComponentInHierarchy<PickupPopupHandler>().As<IPickupPopupService>();

        // === ���������� ������� �������� (����������� �� ���������� ���� ������� ���������� �� ����� ��������� ��������) === 
        //                                 (�������� ��������� ���� ��������� ������� ����� Instantiate)
        builder.RegisterComponentInHierarchy<StorageInputHandler>();
        builder.RegisterComponentInHierarchy<StorageUIManager>();
        builder.RegisterComponentInHierarchy<Storage>();

        // === ������� (SO) ��� ������� ===
        builder.RegisterInstance(_alchemyRules);

        // === ������� ������� ===
        builder.Register<AlchemySystem>(Lifetime.Singleton);
        builder.RegisterComponentInHierarchy<AlchemyController>();
        builder.Register<PotionDataGenerator>(Lifetime.Singleton).As<IPotionDataGenerator>();

        // === ������� (SO) ��� �������� === 
        builder.RegisterInstance(_statusEffectLevelConfig);
        builder.RegisterInstance(_statusEffectParams);

        // === ������� �������� ===
        builder.Register<StatusEffectFactory>(Lifetime.Singleton).As<IStatusEffectFactory>();

        // === ������ �������� � ���� ===
        builder.RegisterInstance(_worldItemPrefab);
        // ��� ����� ������� ����. (����� ������ ��� ������� �������� ����������� ����� _container.Instantiate)
        builder.RegisterComponentInHierarchy<LootComponent>();
    }
}
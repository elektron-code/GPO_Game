using VContainer;
using VContainer.Unity;

public class GameLifetimeScope : LifetimeScope
{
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

        // Переключает подвкладки инвентаря
        builder.RegisterComponentInHierarchy<InventoryPagesController>();

        // === Инициализирует сцену (генерация мира и пр.) ===
        builder.RegisterComponentInHierarchy<HubInitializer>();

        // Хп бар для передачи в Health игрока
        builder.RegisterComponentInHierarchy<HealthBar>();
        builder.RegisterComponentInHierarchy<HungerBar>();

        // === Уведомления о поднятии предмета ===
        builder.RegisterComponentInHierarchy<PickupPopupHandler>().As<IPickupPopupService>();

        builder.RegisterComponentInHierarchy<StorageInputHandler>();
        builder.RegisterComponentInHierarchy<StorageUIManager>();
        builder.RegisterComponentInHierarchy<Storage>();

    }
}

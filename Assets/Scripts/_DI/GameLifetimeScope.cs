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

        // Контроллер (как фасад над инвентарём) для обратной совместимости.
        builder.RegisterComponentInHierarchy<InventoryController>();

        builder.RegisterComponentInHierarchy<MenuController>();

        builder.RegisterComponentInHierarchy<InventoryPagesController>();
        builder.RegisterComponentInHierarchy<TabsController>();
        builder.RegisterComponentInHierarchy<HotbarSelectionManager>();
    }
}

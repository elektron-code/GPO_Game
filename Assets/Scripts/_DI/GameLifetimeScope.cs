using VContainer;
using VContainer.Unity;

public class GameLifetimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterComponentInHierarchy<PauseMenu>();
        builder.RegisterComponentInHierarchy<InventoryController>();

        builder.Register<ItemCatalog>(Lifetime.Singleton).As<IItemCatalog>();
    }
}

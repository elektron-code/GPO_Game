using VContainer;
using VContainer.Unity;

public class TestLifetimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        builder.Register<IslandMaskHelper>(Lifetime.Singleton).As<IIslandMaskProvider>();
        builder.Register<PerlinNoiseGenerator>(Lifetime.Singleton).As<INoiseGenerator>();
        builder.Register<TimeBasedSeedProvider>(Lifetime.Singleton).As<ISeedProvider>();
        builder.Register<WorldContext>(Lifetime.Singleton);

        builder.RegisterComponentInHierarchy<WorldGenerator>();
        builder.RegisterComponentInHierarchy<ObjectPlacer>();

        // Карта мира (может отсутствовать на сцене)
        builder.RegisterBuildCallback(WorldMapView.InjectAll);
    }
}

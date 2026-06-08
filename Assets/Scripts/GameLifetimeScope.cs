using VContainer;
using VContainer.Unity;

public class GameLifetimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        // === Система ввода ===
        builder.Register<GameInput>(Lifetime.Singleton).As<IGameInput>();

        // === Система управления состоянием игры ===
        builder.Register<GameStateController>(Lifetime.Singleton).As<IGameStateController>();

        // Временно сами создаём объекты. Потом удалить
        builder.RegisterComponentInHierarchy<GameInitializer>();
    }
}

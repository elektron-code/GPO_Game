using VContainer;
using VContainer.Unity;

public class GlobalLifetimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        // === Система ввода ===
        builder.Register<GameInput>(Lifetime.Singleton).As<IGameInput>();

        // === Новая система загрузки сцен ===
        builder.Register<SceneLoader>(Lifetime.Singleton).As<ISceneLoader>();

        // === Загрузочный экран между сценами ===
        builder.Register<LoadingScreen>(Lifetime.Singleton).As<ILoadingScreen>();

        // === Система управления состоянием игры ===
        builder.Register<GameStateController>(Lifetime.Singleton).As<IGameStateController>();

        builder.RegisterComponentInHierarchy<Bootstrapper>();

        // Временно сами создаём объекты. Потом удалить
        builder.RegisterComponentInHierarchy<GameInitializer>();

        // === AudioManager ===
        builder.RegisterComponentInHierarchy<AudioManager>()
               .As<IMusicPlayer>()
               .As<ISFXPlayer>()
               .As<IAmbientPlayer>()
               .As<IAudioSettings>()
               .As<IDialoguePlayer>();

    }
}

public interface ISceneLoader
{
    void LoadScene(string sceneName, bool showLoadingScreen = true);
    void LoadScene(int sceneIndex, bool showLoadingScreen = true);
    void ReloadCurrentScene();
}
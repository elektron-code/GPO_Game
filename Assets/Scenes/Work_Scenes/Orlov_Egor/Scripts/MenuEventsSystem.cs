using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuEventsSystem : MonoBehaviour
{

    public void StartGame(int gameSceneIndex)
    {
        if (gameSceneIndex < SceneManager.sceneCountInBuildSettings && gameSceneIndex >= 0)
        {
            SceneManager.LoadScene(gameSceneIndex);
        }
        else
        {
            Debug.LogError("Индекс сцены " + gameSceneIndex + " не найден в Build Settings!");
        }
    }
}

using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PlayGame(bool isNewGame)
    {
        // Сохраняем выбор в статическую переменную или PlayerPrefs
        PlayerPrefs.SetInt("IsNewGame", isNewGame ? 1 : 0);
        PlayerPrefs.Save();

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void ExitGame()
    {
        Debug.Log("Игра закрылась");
        Application.Quit();
    }
}

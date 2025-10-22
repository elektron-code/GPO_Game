using UnityEngine;
using UnityEngine.SceneManagement;

public class goToNewLevel : MonoBehaviour
{ 

    public void goPlayGame(int typeGame)
    {
        // —охран€ем выбор в статическую переменную или PlayerPrefs
        PlayerPrefs.SetInt("typeGame", typeGame);
        PlayerPrefs.Save();

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
    }
}

using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoaderManager : MonoBehaviour
{
    public void LoadScene(string sceneName)
    {
        Debug.Log($"SceneLoader: Загружается сцена '{sceneName}'.");
        SceneManager.LoadScene(sceneName);
    }

    public void LoadTrainingLevel1()
    {
        Debug.Log("SceneLoader: Загружается TrainingLevel1.");
        SceneManager.LoadScene("TrainingLevel1");
    }

    public void QuitGame()
    {
        Debug.Log("SceneLoader: Выход из игры.");
        Application.Quit();
    }
}

using UnityEngine.SceneManagement;
using UnityEngine;

public class SceneLoaderManager : MonoBehaviour
{   
    /* Hitbox:
    Менеджер загрузки сцен отвечает за перезагрузку и загрузку сцен.
    */


    public void LoadScene(string loadScene)
    {   
        Debug.Log($"SceneLoaderManager: Загрузка сцены {loadScene}.");
        SceneManager.LoadScene(loadScene);
    }

    public void RestartCurrentScene()
    {   
        Scene currentScene = SceneManager.GetActiveScene();
        Debug.Log($"SceneLoaderManager: Перезапуск сцены {currentScene.name}.");
        SceneManager.LoadScene(currentScene.buildIndex);
    }    

    public void QuitGame()
    {   
        Scene currentScene = SceneManager.GetActiveScene();
        Debug.Log($"SceneLoaderManager: Выход из игры. Текущая сцена {currentScene}.");
        Application.Quit();
    }
}

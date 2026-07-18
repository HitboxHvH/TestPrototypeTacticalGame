using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{   
    //Test Script

    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void LoadTrainingLevel1()
    {
        SceneManager.LoadScene("TrainingLevel1");
    }
}
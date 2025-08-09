using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TittleScreenController : MonoBehaviour
{
    public string MainSceneName;
    public void playGame()
    {
        SceneManager.LoadScene(MainSceneName);
    }

    public void quitGame()
    {
        Application.Quit();
    }
}

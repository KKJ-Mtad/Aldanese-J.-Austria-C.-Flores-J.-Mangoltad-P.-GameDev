using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelMenu : MonoBehaviour
{
    public void Back()
    {
        SceneManager.LoadSceneAsync("MainMenu");
    }
    public void PlayGame1()
    {
        SceneManager.LoadSceneAsync("Level1");
    }
    public void PlayGame2()
    {
        SceneManager.LoadSceneAsync("Level2");
    }
    public void PlayGame3()
    {
        SceneManager.LoadSceneAsync("Level3");
    }
}

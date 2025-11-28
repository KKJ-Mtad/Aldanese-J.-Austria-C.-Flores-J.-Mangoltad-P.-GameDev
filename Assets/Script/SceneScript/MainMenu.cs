using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadSceneAsync("LevelMenu");
    }

    public void GameSet()
    {
        SceneManager.LoadSceneAsync("SetScene");
    }
    public void ExitGame()
    {
        // This will quit the application
        Application.Quit();

        // This line is optional and only for testing in the Unity Editor
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
  
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuScript : MonoBehaviour
{

    // Load a scene by name
    public void Back()
    {
        Time.timeScale = 1f;   // In case the game was paused

        // Destroy everything except the UI event system
        foreach (var obj in FindObjectsOfType<GameObject>())
        {
            if (obj.name != "EventSystem")
                Destroy(obj);
        }

        SceneManager.LoadScene("MainMenu");
    }
}


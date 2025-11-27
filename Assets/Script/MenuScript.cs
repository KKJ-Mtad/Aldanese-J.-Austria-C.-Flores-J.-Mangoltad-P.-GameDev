using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuScript : MonoBehaviour
{

    // Load a scene by name
    public void Back()
    {
        SceneManager.LoadSceneAsync("MainMenu");
    }
}


using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishScriptCpu : MonoBehaviour
{
    public string finishSceneName = "FinishCpu";

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("CPU"))
        {
            SceneManager.LoadSceneAsync(finishSceneName);
        }
    }

    public void Back()
    {
        SceneManager.LoadSceneAsync("MainMenu");
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishScriptPlayer : MonoBehaviour
{
    public string finishSceneName = "FinishPlayer";

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SceneManager.LoadSceneAsync(finishSceneName);
        }
    }

    public void Back()
    {
        SceneManager.LoadSceneAsync("MainMenu");
    }
}

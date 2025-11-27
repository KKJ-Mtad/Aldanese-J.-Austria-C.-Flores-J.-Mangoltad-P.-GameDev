using UnityEngine;

public class PauseScript : MonoBehaviour
{
    // Assign your canvas in the Inspector
    public GameObject pauseCanvas;

    // Track if the game is paused
    private bool isPaused = false;

    void Start()
    {
        // Make sure the pause menu is hidden at start
        if (pauseCanvas != null)
            pauseCanvas.SetActive(false);
    }

    void Update()
    {
        // Check if ESC key is pressed
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    // Public method to toggle pause (can be called by UI button)
    public void TogglePause()
    {
        if (isPaused)
            ResumeGame();
        else
            PauseGame();
    }

    private void PauseGame()
    {
        Time.timeScale = 0f; // Pause the game
        if (pauseCanvas != null)
            pauseCanvas.SetActive(true); // Show the pause menu
        isPaused = true;
    }

    private void ResumeGame()
    {
        Time.timeScale = 1f; // Resume the game
        if (pauseCanvas != null)
            pauseCanvas.SetActive(false); // Hide the pause menu
        isPaused = false;
    }
}

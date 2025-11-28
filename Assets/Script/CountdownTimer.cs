using UnityEngine;
using TMPro;
using System.Collections;

public class CountdownTimer : MonoBehaviour
{
    // UI TextMeshProUGUI component to show countdown
    public TextMeshProUGUI countdownText;

    // Time between each countdown display
    public float countdownDuration = 1f;

    // Static flag to check countdown state from other scripts
    public static bool isCountdownActive = true;

    // Color settings for each countdown phase
    public Color readyColor = Color.green;
    public Color setColor = Color.yellow;
    public Color goColor = Color.red;

    // Start is called before the first frame update
    void Start()
    {
        // Ensure countdown state is reset when starting the countdown
        isCountdownActive = true;

        // Start the countdown coroutine
        StartCoroutine(StartCountdown());
    }

    // Coroutine for countdown logic
    private IEnumerator StartCountdown()
    {
        // Sequence of messages for countdown
        string[] countdownMessages = { "Ready", "Set", "Go!" };
        Color[] countdownColors = { readyColor, setColor, goColor };

        // Loop through each message
        for (int i = 0; i < countdownMessages.Length; i++)
        {
            // Set the text and the color for each countdown phase
            countdownText.text = countdownMessages[i];
            countdownText.color = countdownColors[i];

            // Wait for the countdown duration
            yield return new WaitForSeconds(countdownDuration);
        }

        // Optionally, you can hide the countdown text after it finishes
        countdownText.gameObject.SetActive(false);

        // Countdown finished
        isCountdownActive = false;

        // Start the game (you can trigger your game logic here)
        StartGame();

        // Destroy the countdown object after the "Go!" phase
        Destroy(gameObject);
    }

    // Your method to start the game logic
    private void StartGame()
    {
        Debug.Log("Game Started!");
        // Add your game start logic here (e.g., enable player control, spawn objects, etc.)

        // Reset player movement state and enable controls if necessary
        // Example: PlayerController.EnableMovement(); (You would need to implement this based on your project)
    }
}

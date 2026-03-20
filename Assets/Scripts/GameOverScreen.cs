using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverScreen : MonoBehaviour
{
    public GameObject gameOverPanel; // the UI panel to show/hide

    // Call this from PlayerController.Die()
    public void ShowGameOver()
    {
        gameOverPanel.SetActive(true);
        // Pause time so the level stops simulating behind the overlay
        Time.timeScale = 0f;
    }

    // Called by the Restart button
    public void Restart()
    {
        Time.timeScale = 1f; // IMPORTANT — always reset time scale before loading
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Called by the Quit button
    public void QuitToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
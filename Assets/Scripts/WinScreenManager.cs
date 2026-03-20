using UnityEngine;
using UnityEngine.SceneManagement;

public class WinScreenManager : MonoBehaviour
{
    // Called by Play Again button
    public void PlayAgain()
    {
        SceneManager.LoadScene("Level1");
    }

    // Called by Main Menu button
    public void GoToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    // Called by Quit button
    public void QuitGame()
    {
        Application.Quit();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}
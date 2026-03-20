using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    // Called by the Start button
    public void StartGame()
    {
        SceneManager.LoadScene("Level1");
    }

    // Called by the Quit button
    public void QuitGame()
    {
        Application.Quit();
        // This line only runs in the Editor since builds close the app above
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    // Called by the How To Play button — shows/hides the how to play panel
    public void ToggleHowToPlay(GameObject howToPlayPanel)
    {
        howToPlayPanel.SetActive(!howToPlayPanel.activeSelf);
    }
}
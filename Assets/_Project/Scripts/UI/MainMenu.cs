using UnityEngine;
using UnityEngine.SceneManagement;

// Buttons of the main menu
public class MainMenu : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "Game";

    public void PlayGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void QuitGame()
    {
        Debug.Log("Quit");
        Application.Quit();
    }
}
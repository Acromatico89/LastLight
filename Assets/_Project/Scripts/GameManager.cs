using System;
using UnityEngine;
using UnityEngine.SceneManagement;
// Manages the state of the game
public class GameManager : MonoBehaviour
{
    [SerializeField] private PlayerLight playerLight;
    [SerializeField] private int crystalsNeeded = 5;
    private int crystalsCollected = 0;
    private bool isGameOver = false;
    public event Action<int, int> CrystalsChanged;
    public event Action<bool> GameEnded;
    public bool IsGameOver => isGameOver;

    void OnEnable()
    {
        playerLight.LightEnded += LoseGame;
        Crystal.Collected += AddCrystal;
    }

    void OnDisable()
    {
        playerLight.LightEnded -= LoseGame;
        Crystal.Collected -= AddCrystal;
    }

    void LoseGame()
    {
        if (isGameOver) return;
        EndGame(false);
    }

// Called by the gate when the player reaches it
    public void TryWin()
    {
        if (isGameOver) return;

        if (crystalsCollected < crystalsNeeded)
        {
            Debug.Log("The gate is locked");
            return;
        }

        SaveBestScore();
        EndGame(true);
    }
    // Saves the score if it is a new record
    void SaveBestScore()
    {
        int score = Mathf.RoundToInt(playerLight.CurrentLight);
        int bestScore = PlayerPrefs.GetInt("BestScore", 0);

        if (score > bestScore)
        {
            PlayerPrefs.SetInt("BestScore", score);
            PlayerPrefs.Save();
        }

        Debug.Log("Score: " + score + ", old best: " + bestScore);
    }
    void AddCrystal()
    {
        crystalsCollected += 1;

        CrystalsChanged?.Invoke(crystalsCollected, crystalsNeeded);
    }
    // Stops the game and announces the result
    void EndGame(bool hasWon)
    {
        isGameOver = true;
        Time.timeScale = 0f;
        GameEnded?.Invoke(hasWon);
    }

// Called by the play again button
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
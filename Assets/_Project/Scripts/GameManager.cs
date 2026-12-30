using System;
using UnityEngine;
using UnityEngine.SceneManagement;
// Manages the state of the game
public class GameManager : MonoBehaviour
{
    [SerializeField] private PlayerLight playerLight;
    [SerializeField] private int crystalsNeeded = 5;
    private int crystalsCollected = 0;
    [SerializeField] private int maxDeadSheep = 3;
    [SerializeField] private int sheepNeeded = 3;
    private int sheepAlive = 0;
    private int sheepDead = 0;
    public event Action<int> SheepChanged;
    private bool isGameOver = false;
    public event Action<int, int> CrystalsChanged;
    public event Action<bool> GameEnded;
    public event Action<string> GateLocked;
    public bool IsGameOver => isGameOver;

    void OnEnable()
    {
        playerLight.LightEnded += LoseGame;
        Crystal.Collected += AddCrystal;
        Sheep.Joined += AddSheep;
        Sheep.Died += LoseSheep;
    }

    void OnDisable()
    {
        playerLight.LightEnded -= LoseGame;
        Crystal.Collected -= AddCrystal;
        Sheep.Joined -= AddSheep;
        Sheep.Died -= LoseSheep;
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
            GateLocked?.Invoke("Collect " + crystalsNeeded + " crystals first");
            return;
        }

        if (CountSheepInLight() < sheepNeeded)
        {
            GateLocked?.Invoke("Bring " + sheepNeeded + " sheep into the light");
            return;
        }

        SaveBestScore();
        EndGame(true);
    }
    // Counts the sheep that are with the player
    int CountSheepInLight()
    {
        int count = 0;
    
        foreach (Sheep sheep in FindObjectsByType<Sheep>(FindObjectsSortMode.None))
        {
            if (sheep.IsInLight)
            {
                count += 1;
            }
        }
    
        return count;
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
    // Called when a new sheep joins the flock
    void AddSheep()
    {
        sheepAlive += 1;
        SheepChanged?.Invoke(sheepAlive);
    }

// Called when a sheep dies
    void LoseSheep()
    {
        sheepAlive -= 1;
        sheepDead += 1;
        SheepChanged?.Invoke(sheepAlive);
        if (sheepDead >= maxDeadSheep)
        {
            LoseGame();
        }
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
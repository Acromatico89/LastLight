using UnityEngine;

// Manages the state of the game
public class GameManager : MonoBehaviour
{
    [SerializeField] private PlayerLight playerLight;
    [SerializeField] private int crystalsNeeded = 5;
    private int crystalsCollected = 0;
    private bool isGameOver = false;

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
        isGameOver = true;
        Debug.Log("You lost");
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

        isGameOver = true;
        Debug.Log("You won");
    }
    void AddCrystal()
    {
        crystalsCollected += 1;

        Debug.Log("Crystals: " + crystalsCollected + "/" + crystalsNeeded);
    }
}
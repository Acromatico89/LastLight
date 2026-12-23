using UnityEngine;

// Manages the state of the game
public class GameManager : MonoBehaviour
{
    [SerializeField] private PlayerLight playerLight;

    void OnEnable()
    {
        playerLight.LightEnded += LoseGame;
    }

    void OnDisable()
    {
        playerLight.LightEnded -= LoseGame;
    }

    void LoseGame()
    {
        Debug.Log("You lost");
    }
}
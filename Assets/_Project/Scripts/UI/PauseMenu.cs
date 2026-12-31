using UnityEngine;
using UnityEngine.InputSystem;

// Pauses and resumes the game with Esc
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject panel;

    private bool isPaused = false;

    void Awake()
    {
        panel.SetActive(false);
    }

    void Update()
    {
        if (gameManager.IsGameOver) return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused) Resume();
            else Pause();
        }
    }

    void Pause()
    {
        isPaused = true;
        Time.timeScale = 0f;
        panel.SetActive(true);
    }

    public void Resume()
    {
        isPaused = false;
        Time.timeScale = 1f;
        panel.SetActive(false);
    }
}
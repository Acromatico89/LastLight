using TMPro;
using UnityEngine;

// Shows the result when the game ends
public class EndScreen : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject panel;
    [SerializeField] private TextMeshProUGUI resultText;

    void Awake()
    {
        panel.SetActive(false);
    }

    void OnEnable()
    {
        gameManager.GameEnded += ShowResult;
    }

    void OnDisable()
    {
        gameManager.GameEnded -= ShowResult;
    }

    void ShowResult(bool hasWon)
    {
        panel.SetActive(true);

        if (hasWon)
            resultText.text = "You won!";
        else
            resultText.text = "The light is gone...";
    }
}
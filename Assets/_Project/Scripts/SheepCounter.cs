using TMPro;
using UnityEngine;

// Shows how many sheep are alive
public class SheepCounter : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;

    private TextMeshProUGUI counterText;

    void Awake()
    {
        counterText = GetComponent<TextMeshProUGUI>();
    }

    void OnEnable()
    {
        gameManager.SheepChanged += UpdateCounter;
    }

    void OnDisable()
    {
        gameManager.SheepChanged -= UpdateCounter;
    }

    void UpdateCounter(int alive)
    {
        counterText.text  = ("Sheep: " + alive);
    }
}
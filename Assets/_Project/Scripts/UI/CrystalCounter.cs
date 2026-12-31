using TMPro;
using UnityEngine;

// Shows how many crystals were collected
public class CrystalCounter : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;

    private TextMeshProUGUI counterText;

    void Awake()
    {
        counterText = GetComponent<TextMeshProUGUI>();
    }

    void OnEnable()
    {
        gameManager.CrystalsChanged += UpdateCounter;
    }

    void OnDisable()
    {
        gameManager.CrystalsChanged -= UpdateCounter;
    }

    void UpdateCounter(int collected, int needed)
    {
       counterText.text  = ("Crystals: " + collected + "/" + needed);
    }
}
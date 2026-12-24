using TMPro;
using UnityEngine;

// Shows the best score in the main menu
public class BestScoreText : MonoBehaviour
{
    void Start()
    {
        int bestScore = PlayerPrefs.GetInt("BestScore", 0);

        TextMeshProUGUI text = GetComponent<TextMeshProUGUI>();
        text.text = "Best score: " + bestScore;
    }
}
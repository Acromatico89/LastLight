using UnityEngine;

// The exit of the level
public class Gate : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        gameManager.TryWin();
    }
}
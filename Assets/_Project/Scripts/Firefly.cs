using UnityEngine;

// Gives light to the player when collected
public class Firefly : MonoBehaviour
{
    [SerializeField] private float lightAmount = 5f;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerLight playerLight = other.GetComponentInChildren<PlayerLight>();

        playerLight.AddLight(lightAmount);

        Destroy(gameObject);
    }
}
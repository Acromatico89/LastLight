using UnityEngine;

// Shared behaviour of all enemies: hitting the player
public class Enemy : MonoBehaviour
{
    [SerializeField] protected float speed = 2f;
    [SerializeField] private float lightDamage = 8f;
    [SerializeField] private float hitCooldown = 1f;

    protected Rigidbody2D rb;
    private float nextHitTime = 0f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (Time.time < nextHitTime) return;
        nextHitTime = Time.time + hitCooldown;

        PlayerLight playerLight = other.GetComponentInChildren<PlayerLight>();
        playerLight.RemoveLight(lightDamage);
    }
}
using UnityEngine;

// An enemy that chases the player when he is close
public class Chaser : Enemy
{
    [SerializeField] private float chaseDistance = 5f;

    private Transform player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void FixedUpdate()
    {
        rb.linearVelocity = Vector2.zero;

        float distance = Vector2.Distance(rb.position, player.position);
        if (distance > chaseDistance) return;

        Vector2 newPosition = Vector2.MoveTowards(rb.position, player.position, speed * Time.fixedDeltaTime);
        rb.MovePosition(newPosition);
    }
}
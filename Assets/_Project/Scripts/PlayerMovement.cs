using UnityEngine;
using UnityEngine.InputSystem;

// Moves the player with WASD
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;

    private Rigidbody2D rb;
    private Vector2 movement;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        movement = Vector2.zero;
        if (Keyboard.current == null) return;

        movement += Keyboard.current.dKey.value * Vector2.right;
        movement += Keyboard.current.aKey.value * Vector2.left;
        movement += Keyboard.current.wKey.value * Vector2.up;
        movement += Keyboard.current.sKey.value * Vector2.down;
        movement = movement.normalized;
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position +  movement * speed * Time.fixedDeltaTime);
    }
}
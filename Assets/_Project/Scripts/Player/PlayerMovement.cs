using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
// Moves the player with WASD
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float dashSpeed = 15f;
    [SerializeField] private float dashDuration = 0.15f;
    [SerializeField] private float dashCooldown = 0.7f;
    [SerializeField] private float dashCost = 2f;

    private PlayerLight playerLight;
    private float nextDashTime = 0f;

    private Rigidbody2D rb;
    private Animator animator;
    private Vector2 movement;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = gameObject.GetComponent<Animator>();
        playerLight = GetComponentInChildren<PlayerLight>();
    }

    void Update()
    {
        movement = Vector2.zero;
        if (Keyboard.current == null) return;
        if (Time.timeScale == 0f) return;

        movement += Keyboard.current.dKey.value * Vector2.right;
        movement += Keyboard.current.aKey.value * Vector2.left;
        movement += Keyboard.current.wKey.value * Vector2.up;
        movement += Keyboard.current.sKey.value * Vector2.down;
        movement = movement.normalized;
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
            TryDash();
        UpdateAnimation();
    }
    // Faces the walking direction and stops when standing
    void UpdateAnimation()
    {
        if (movement == Vector2.zero)
        {
            animator.speed = 0f;
            return;
        }

        animator.speed = 1f;
        animator.SetFloat("MoveX", movement.x);
        animator.SetFloat("MoveY", movement.y);
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position +  movement * speed * Time.fixedDeltaTime);
    }
    void TryDash()
    {
        if (movement == Vector2.zero) return;
        if (Time.time < nextDashTime) return;
        nextDashTime = Time.time + dashCooldown;
    
        playerLight.RemoveLight(dashCost);
        StartCoroutine(Dash());
    }
    
    IEnumerator Dash()
    {
        float normalSpeed = speed;
        speed = dashSpeed;
        yield return new WaitForSeconds(dashDuration);
        speed = normalSpeed;
    }
}
using UnityEngine;

// A sheep that follows the player in the light and wanders in the dark
public class Sheep : MonoBehaviour
{
    private const string PlayerTag = "Player";

    [SerializeField] private float speed = 4.5f;
    [SerializeField] private float minDistance = 1f;
    [SerializeField] private float maxDistance = 1.6f;
    [SerializeField] private float distanceSpread = 0.4f;
    [SerializeField] private float backAwaySpeed = 2f;
    [SerializeField] private float wanderSpeed = 1f;
    [SerializeField] private float wanderTime = 2f;
    [SerializeField] private float maxHealth = 6f;

    public static event System.Action Died;
    public static event System.Action Joined;
    public event System.Action<float> HealthChanged;
    public bool IsInLight => Vector2.Distance(rb.position, player.position) <= playerLight.CurrentRadius;

    private float currentHealth;
    private bool isDead = false;

    private float myMinDistance;
    private float myMaxDistance;

    private Vector2 wanderDirection;
    private float nextWanderTime = 0f;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Transform player;
    private PlayerLight playerLight;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (rb == null) Debug.LogError(gameObject.name + ": no Rigidbody2D");
        if (animator == null) Debug.LogError(gameObject.name + ": no Animator");
        if (spriteRenderer == null) Debug.LogError(gameObject.name + ": no SpriteRenderer");

        if (maxDistance <= minDistance)
        {
            Debug.LogWarning(gameObject.name + ": maxDistance must be bigger than minDistance");
            maxDistance = minDistance + 0.5f;
        }

        // Each sheep keeps a slightly different distance, so they spread out
        float extra = Random.Range(0f, distanceSpread);
        myMinDistance = minDistance + extra;
        myMaxDistance = maxDistance + extra;

        currentHealth = maxHealth;
    }

    void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag(PlayerTag);
        if (playerObject == null)
        {
            Debug.LogError(gameObject.name + ": no object tagged " + PlayerTag);
            enabled = false;
            return;
        }

        player = playerObject.transform;
        playerLight = player.GetComponentInChildren<PlayerLight>();
        if (playerLight == null)
        {
            Debug.LogError(gameObject.name + ": the player has no PlayerLight");
            enabled = false;
            return;
        }

        Joined?.Invoke();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = Vector2.zero;
        animator.speed = 1f;

        float distance = Vector2.Distance(rb.position, player.position);
        if (distance > playerLight.CurrentRadius)
        {
            Wander();
            return;
        }

        Vector2 toPlayer = ((Vector2)player.position - rb.position).normalized;

        if (distance < myMinDistance)
        {
            MoveInDirection(-toPlayer, backAwaySpeed);
        }
        else if (distance > myMaxDistance)
        {
            MoveInDirection(toPlayer, speed);
        }
        else
        {
            animator.speed = 0f;
        }
    }

    // Moves the sheep one physics step in the given direction
    void MoveInDirection(Vector2 direction, float moveSpeed)
    {
        Face(direction.x);
        rb.MovePosition(rb.position + moveSpeed * Time.fixedDeltaTime * direction);
    }

    // Walks slowly away from the player in the dark
    void Wander()
    {
        if (Time.time >= nextWanderTime)
        {
            nextWanderTime = Time.time + wanderTime;
            Vector2 away = (rb.position - (Vector2)player.position).normalized;
            wanderDirection = (away + Random.insideUnitCircle).normalized;
        }

        MoveInDirection(wanderDirection, wanderSpeed);
    }

    // Turns the sheep to its walking direction
    void Face(float directionX)
    {
        spriteRenderer.flipX = directionX < 0;
    }

    // Called by an enemy that hits the sheep
    public void TakeDamage(float amount)
    {
        if (isDead) return;

        currentHealth -= amount;
        HealthChanged?.Invoke(currentHealth / maxHealth);
        if (currentHealth > 0) return;

        isDead = true;
        Died?.Invoke();
        Destroy(gameObject);
    }

    // Only for testing
    [ContextMenu("Test Hit")]
    void TestHit()
    {
        TakeDamage(3f);
    }
}
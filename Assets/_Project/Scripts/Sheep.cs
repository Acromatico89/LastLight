using UnityEngine;

// A sheep that follows the player in the light and wanders in the dark
public class Sheep : MonoBehaviour
{
    [SerializeField] private float speed = 4.5f;
    [SerializeField] private float stopDistance = 1.2f;
    [SerializeField] private float wanderSpeed = 1f;
    [SerializeField] private float wanderTime = 2f;
    [SerializeField] private float maxHealth = 10f;

    public static event System.Action Died;
    public static event System.Action Joined;
    public event System.Action<float> HealthChanged;
    public bool IsInLight => Vector2.Distance(rb.position, player.position) <= playerLight.CurrentRadius;

    private float currentHealth;
    private bool isDead = false;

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
        currentHealth = maxHealth;
    }

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        playerLight = player.GetComponentInChildren<PlayerLight>();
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
        if (distance <= stopDistance)
        {
            animator.speed = 0f;
            return;
        }

        Face(player.position.x - rb.position.x);
        Vector2 newPosition = Vector2.MoveTowards(rb.position, player.position, speed * Time.fixedDeltaTime);
        rb.MovePosition(newPosition);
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

        Face(wanderDirection.x);
        rb.MovePosition(rb.position + wanderDirection * wanderSpeed * Time.fixedDeltaTime);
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

    // Only for testing, until there is a wolf
    [ContextMenu("Test Hit")]
    void TestHit()
    {
        TakeDamage(3f);
    }
}
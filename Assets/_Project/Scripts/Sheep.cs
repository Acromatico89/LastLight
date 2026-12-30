using UnityEngine;

// A sheep that follows the player while it is inside the light
public class Sheep : MonoBehaviour
{
    [SerializeField] private float speed = 4.5f;
    [SerializeField] private float stopDistance = 1.2f;
    [SerializeField] private float wanderSpeed = 1f;
    [SerializeField] private float wanderTime = 2f;
    [SerializeField] private float maxHealth = 10f;

    private float currentHealth;
    private bool isDead = false;

    public static event System.Action Died;
    public event System.Action<float> HealthChanged;

    private Vector2 wanderDirection;
    private float nextWanderTime = 0f;

    private Rigidbody2D rb;
    private Transform player;
    private PlayerLight playerLight;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;
    }

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        playerLight = player.GetComponentInChildren<PlayerLight>();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = Vector2.zero;

        float distance = Vector2.Distance(rb.position, player.position);
        if (distance > playerLight.CurrentRadius)
        {
            Wander();
            return;
        }
        if (distance <= stopDistance) return;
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

        rb.MovePosition(rb.position +  wanderDirection * wanderSpeed * Time.fixedDeltaTime);
    }
    // Called by an enemy that hits the sheep
    public void TakeDamage(float amount)
    {
        if (isDead) return;

        currentHealth -= amount;
        HealthChanged?.Invoke(currentHealth / maxHealth);
        if(currentHealth > 0) return;

        isDead = true;
        Died?.Invoke();
        Destroy(gameObject);
    }

// Only for testing, until there is a hyena
    [ContextMenu("Test Hit")]
    void TestHit()
    {
        TakeDamage(3f);
    }
}
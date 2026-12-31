using UnityEngine;

// A wolf that chases the nearest sheep and bites it
public class Wolf : MonoBehaviour
{
    private const string SheepTag = "sheep";
    private const string IsAttacking = "IsAttacking";

    [SerializeField] private float speed = 2.5f;
    [SerializeField] private float biteDamage = 1f;
    [SerializeField] private float biteCooldown = 1f;
    [SerializeField] private float searchInterval = 0.5f;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Sheep target;
    private Sheep sheepInRange;
    private Vector2 movement = Vector2.zero;
    private float nextSearchTime = 0f;
    private float nextBiteTime = 0f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            Debug.LogError(gameObject.name + ": missing Rigidbody2D");
        }
        animator = GetComponent<Animator>();
        if (animator == null)
        {
            Debug.LogError(gameObject.name + ": missing Animator");
        }
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            Debug.LogError(gameObject.name + ": missing SpriteRenderer");
        }
        if (speed <= 0 || biteDamage <= 0 || biteCooldown <= 0 || searchInterval <= 0)
        {
            Debug.LogWarning(gameObject.name + ": Wolf values must be positive");
        }
    }

    void Update()
    {
        // Looks for the nearest sheep only a few times a second
        if (Time.time >= nextSearchTime)
        {
            nextSearchTime = Time.time + searchInterval;
            FindNearestSheep();
        }

        movement = Vector2.zero;

        if (sheepInRange != null)
        {
            // Stands still and bites
            Face(sheepInRange.transform.position.x);
            if (Time.time >= nextBiteTime)
            {
                Bite();
            }
        }
        else if (target != null)
        {
            // Chases the sheep
            Vector2 toSheep = (Vector2)target.transform.position - rb.position;
            movement = toSheep.normalized;
            Face(target.transform.position.x);
        }

        animator.SetBool(IsAttacking, sheepInRange != null);
    }

    void FixedUpdate()
    {
        // Stops being pushed around by other bodies
        rb.linearVelocity = Vector2.zero;
        rb.MovePosition(rb.position + Time.fixedDeltaTime * speed * movement);
    }

    // Chooses the closest sheep as the target
    void FindNearestSheep()
    {
        GameObject[] allSheep = GameObject.FindGameObjectsWithTag(SheepTag);
        target = null;
        float closestDistance = Mathf.Infinity;

        foreach (GameObject sheepObject in allSheep)
        {
            float distance = ((Vector2)sheepObject.transform.position - rb.position).sqrMagnitude;
            if (distance < closestDistance)
            {
                Sheep sheep = sheepObject.GetComponent<Sheep>();
                if (sheep != null)
                {
                    closestDistance = distance;
                    target = sheep;
                }
            }
        }
    }

    void Bite()
    {
        nextBiteTime = Time.time + biteCooldown;
        sheepInRange.TakeDamage(biteDamage);
    }

    // Turns the wolf to the left or right side of a position
    void Face(float positionX)
    {
        spriteRenderer.flipX = positionX < rb.position.x;
    }

    // A sheep entered the bite range
    void OnTriggerEnter2D(Collider2D other)
    {
        if (sheepInRange != null)
        {
            return;
        }
        Sheep sheep = other.GetComponent<Sheep>();
        if (sheep != null)
        {
            sheepInRange = sheep;
        }
    }

    // The sheep left the bite range
    void OnTriggerExit2D(Collider2D other)
    {
        Sheep sheep = other.GetComponent<Sheep>();
        if (sheep != null && sheep == sheepInRange)
        {
            sheepInRange = null;
        }
    }
}
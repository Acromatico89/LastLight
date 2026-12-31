using UnityEngine;

// An enemy that walks back and forth between two points
public class Patroller : Enemy
{
    [SerializeField] private Vector2 moveOffset = new Vector2(6f, 0f);

    private Vector2 startPoint;
    private Vector2 endPoint;
    private Vector2 targetPoint;

    void Start()
    {
        startPoint = rb.position;
        endPoint = startPoint + moveOffset;
        targetPoint = endPoint;
    }

    void FixedUpdate()
    {
        Vector2 newPosition = Vector2.MoveTowards(rb.position, targetPoint, speed * Time.fixedDeltaTime);
        rb.MovePosition(newPosition);

        if (Vector2.Distance(rb.position, targetPoint) < 0.1f)
            SwitchTarget();
    }

    void SwitchTarget()
    {
        if (targetPoint == endPoint)
            targetPoint = startPoint;
        else
        {
            targetPoint = endPoint;
        }
            
    }
}
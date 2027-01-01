using UnityEngine;

// Shows a magic circle and music notes that fade away when a sheep arrives
public class SummonEffect : MonoBehaviour
{
    [SerializeField] private SpriteRenderer circle;
    [SerializeField] private SpriteRenderer notes;
    [SerializeField] private float duration = 1.2f;
    [SerializeField] private float riseSpeed = 1f;

    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;

        // Moves the notes up
        notes.transform.position += Vector3.up * riseSpeed * Time.deltaTime;

        // Fades both pictures, from 1 (visible) to 0 (hidden)
        float alpha = 1f - timer / duration;
        Color fade = new Color(1f, 1f, 1f, alpha);
        circle.color = fade;
        notes.color = fade;

        if (timer >= duration)
        {
            Destroy(gameObject);
        }
    }
}
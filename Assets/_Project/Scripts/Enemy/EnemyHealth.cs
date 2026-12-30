using System.Collections;
using UnityEngine;

// Health for any enemy the player can shoot
public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private float maxHealth = 3f;
    [SerializeField] private float flashTime = 0.1f;
    [SerializeField] private Color flashColor = Color.red;

    private float currentHealth;
    private SpriteRenderer spriteRenderer;
    private Color normalColor;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            Debug.LogError(gameObject.name + ": no SpriteRenderer");
        }
        else
        {
            normalColor = spriteRenderer.color;
        }

        if (maxHealth <= 0f)
        {
            Debug.LogWarning(gameObject.name + ": maxHealth must be above 0");
            maxHealth = 1f;
        }
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0f)
        {
            Destroy(gameObject);
            return;
        }
        StopAllCoroutines();
        StartCoroutine(Flash());
    }

    // Turns the enemy red for a moment so the player sees the hit
    IEnumerator Flash()
    {
        spriteRenderer.color = flashColor;
        yield return new WaitForSeconds(flashTime);
        spriteRenderer.color = normalColor;
    }
}
using System;
using UnityEngine;

// Shows the health of a sheep, only after it was hit
public class HealthBar : MonoBehaviour
{
    [SerializeField] private Sheep sheep;

    private SpriteRenderer spriteRenderer;
    private Vector3 fullScale;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.enabled = false;
        fullScale = transform.localScale;
    }

    void OnEnable()
    {
        sheep.HealthChanged += UpdateBar;
    }

    void OnDisable()
    {
        sheep.HealthChanged -= UpdateBar;
    }
    
    void UpdateBar(float percent)
    {
        spriteRenderer.enabled = true;
        transform.localScale = new Vector3(fullScale.x * percent, fullScale.y, 1f);
    }
}
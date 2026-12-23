using System;
using UnityEngine;

// Announces when the player collects a crystal
public class Crystal : MonoBehaviour
{
    public static event Action Collected;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        Collected?.Invoke();

        Destroy(gameObject);
    }
}
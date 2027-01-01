using System;
using UnityEngine;

// Announces when the player finds a flute
public class Flute : MonoBehaviour
{
    public static event Action Collected;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        Collected?.Invoke();

        Destroy(gameObject);
    }
}
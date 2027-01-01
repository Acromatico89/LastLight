using UnityEngine;

// Adds a new sheep every time a flute is collected
public class Flock : MonoBehaviour
{
    [SerializeField] private GameObject sheepPrefab;
    [SerializeField] private GameObject summonEffect;
    [SerializeField] private Transform player;

    public static event System.Action SheepAdded;

    void OnEnable()
    {
        Flute.Collected += AddSheep;
    }

    void OnDisable()
    {
        Flute.Collected -= AddSheep;
    }

    void AddSheep()
    {
        Instantiate(summonEffect, player.position, Quaternion.identity);
        Instantiate(sheepPrefab, player.position, Quaternion.identity);
        SheepAdded?.Invoke();
    }
}
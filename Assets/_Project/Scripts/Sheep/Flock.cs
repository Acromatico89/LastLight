using UnityEngine;

// Adds a new sheep every time a crystal is collected
public class Flock : MonoBehaviour
{
    [SerializeField] private GameObject sheepPrefab;
    [SerializeField] private Transform player;

    public static event System.Action SheepAdded;   // ← زيد

    void OnEnable()
    {
        Crystal.Collected += AddSheep;
    }

    void OnDisable()
    {
        Crystal.Collected -= AddSheep;
    }

    void AddSheep()
    {
        Instantiate(sheepPrefab, player.position, Quaternion.identity);
        SheepAdded?.Invoke();                        // ← زيد
    }
}
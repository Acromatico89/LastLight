using UnityEngine;

// Adds a new sheep every time a crystal is collected
public class Flock : MonoBehaviour
{
    [SerializeField] private GameObject sheepPrefab;
    [SerializeField] private Transform player;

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
    }
}
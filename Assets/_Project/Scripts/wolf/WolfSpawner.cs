using UnityEngine;

// Brings a new wolf into the game every time a new sheep joins the flock
public class WolfSpawner : MonoBehaviour
{
    [SerializeField] private GameObject wolfPrefab;
    [SerializeField] private Transform[] spawnPoints;

    void Awake()
    {
        if (wolfPrefab == null)
        {
            Debug.LogError(gameObject.name + ": no wolf prefab");
        }
        if (spawnPoints.Length == 0)
        {
            Debug.LogError(gameObject.name + ": no spawn points");
        }
    }

    void OnEnable()
    {
        Flock.SheepAdded += SpawnWolf;
    }

    void OnDisable()
    {
        Flock.SheepAdded -= SpawnWolf;
    }

    // Spawns a wolf at one of the spawn points, chosen at random
    void SpawnWolf()
    {
        if (wolfPrefab == null || spawnPoints.Length == 0)
        {
            return;
        }
        Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];
        Instantiate(wolfPrefab, point.position, Quaternion.identity);
    }
}
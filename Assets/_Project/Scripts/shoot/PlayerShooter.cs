using UnityEngine;
using UnityEngine.InputSystem;

// Shoots a ball of light toward the mouse. Every shot costs light
public class PlayerShooter : MonoBehaviour
{
    [SerializeField] private LightBolt boltPrefab;
    [SerializeField] private float cooldown = 0.4f;
    [SerializeField] private float lightCost = 1.5f;
    [SerializeField] private float spawnDistance = 0.6f;

    private PlayerLight playerLight;
    private Camera mainCamera;
    private float nextShotTime = 0f;

    void Awake()
    {
        playerLight = GetComponentInChildren<PlayerLight>();
        mainCamera = Camera.main;

        if (boltPrefab == null) Debug.LogError(gameObject.name + ": no bolt prefab");
        if (playerLight == null) Debug.LogError(gameObject.name + ": no PlayerLight in children");
        if (mainCamera == null) Debug.LogError(gameObject.name + ": no camera tagged MainCamera");
    }

    void Update()
    {
        if (Mouse.current == null) return;
        if (Time.timeScale == 0f) return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            TryShoot();
        }
    }

    void TryShoot()
    {
        if (Time.time < nextShotTime) return;
        if (playerLight.CurrentLight <= lightCost) return;
        nextShotTime = Time.time + cooldown;

        Vector2 mouseScreen = Mouse.current.position.ReadValue();
        Vector2 mouseWorld = mainCamera.ScreenToWorldPoint(mouseScreen);
        Vector2 direction = (mouseWorld - (Vector2)transform.position).normalized;

        Vector2 spawnPosition = (Vector2)transform.position + direction * spawnDistance;
        LightBolt bolt = Instantiate(boltPrefab, spawnPosition, Quaternion.identity);
        bolt.Launch(direction);

        playerLight.RemoveLight(lightCost);
    }
}
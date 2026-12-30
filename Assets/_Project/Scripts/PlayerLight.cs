using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;
// The light is the timer and the life of the player
public class PlayerLight : MonoBehaviour
{
    [SerializeField] private float maxLight = 40f;
    [SerializeField] private float currentLight;
    [SerializeField] private float minRadius = 1.5f;
    [SerializeField] private float maxRadius = 5f;

    private Light2D light2D;
    public event Action LightEnded;
    public event Action<float> LightChanged;
    private bool hasEnded = false;
    public float CurrentLight => currentLight;
    public float CurrentRadius => light2D.pointLightOuterRadius;

    void Awake()
    {
        light2D = GetComponent<Light2D>();
        currentLight = maxLight;
    }

    void Update()
    {
        if (hasEnded) return;
        currentLight -= Time.deltaTime;

        if (currentLight < 0)
        {
            currentLight = 0;
        }
        UpdateRadius();
        if (currentLight == 0)
        {
            hasEnded = true;
            LightEnded?.Invoke();
        }
    }
        
    // Shrinks the light circle as the light runs out
    void UpdateRadius()
    {
        float percent = currentLight / maxLight;
        light2D.pointLightOuterRadius = Mathf.Lerp(minRadius, maxRadius, percent);
        LightChanged?.Invoke(percent);
    }
    // Adds light, but never more than the maximum
    public void AddLight(float amount)
    {
        if (hasEnded) return;
        currentLight += amount;
        if (currentLight > maxLight)
        {
            currentLight = maxLight;
        }
    }
    // Removes light when an enemy hits the player
    public void RemoveLight(float amount)
    {
        if (hasEnded) return;

        currentLight -= amount;
    }

}
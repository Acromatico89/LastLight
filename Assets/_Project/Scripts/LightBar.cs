using UnityEngine;
using UnityEngine.UI;

// Shows the remaining light on the screen
public class LightBar : MonoBehaviour
{
    [SerializeField] private PlayerLight playerLight;

    private Slider slider;

    void Awake()
    {
        slider = GetComponent<Slider>();
    }

    void OnEnable()
    {
        playerLight.LightChanged += UpdateBar;
    }

    void OnDisable()
    {
        playerLight.LightChanged -= UpdateBar;
    }

    void UpdateBar(float percent)
    {
        slider.value = percent;
    }
}
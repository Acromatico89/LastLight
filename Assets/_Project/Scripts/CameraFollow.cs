using UnityEngine;

// Keeps the camera on the target
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 newPosition = target.position;
        newPosition.z = transform.position.z;
        transform.position = newPosition;
    }
}
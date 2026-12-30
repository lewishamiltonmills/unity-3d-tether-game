using UnityEngine;

public class OrbitObstacle : MonoBehaviour
{
    [Header("Orbit Settings")]
    public Transform centerPoint;
    public float rotationSpeed = 50f;
    public float orbitRadius = 5f;

    private Vector3 initialOffset;

    void Start()
    {
        if (centerPoint != null)
        {
            initialOffset = (transform.position - centerPoint.position).normalized * orbitRadius;
            transform.position = centerPoint.position + initialOffset;
        }
    }

    void Update()
    {
        if (centerPoint == null) return;

        if (!OrbitalSlinger.hasLaunched || PauseManager.isPaused) return;

        transform.RotateAround(centerPoint.position, Vector3.forward, rotationSpeed * Time.deltaTime);
    }
}
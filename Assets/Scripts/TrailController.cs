using UnityEngine;

public class TrailController : MonoBehaviour
{
    private TrailRenderer trail;
    private Rigidbody rb;

    [Header("Trail Settings")]
    public float minWidth = 0.1f;
    public float maxWidth = 0.6f;
    public float minTime = 0.2f;
    public float maxTime = 0.8f;

    [Header("Speed Thresholds")]
    public float minSpeed = 5f;
    public float maxSpeed = 25f;

    void Start()
    {
        trail = GetComponent<TrailRenderer>();
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        float currentSpeed = rb.linearVelocity.magnitude;

        float speedFactor = Mathf.InverseLerp(minSpeed, maxSpeed, currentSpeed);

        trail.startWidth = Mathf.Lerp(minWidth, maxWidth, speedFactor);
        trail.time = Mathf.Lerp(minTime, maxTime, speedFactor);

        trail.emitting = currentSpeed > 0.5f;
    }
}

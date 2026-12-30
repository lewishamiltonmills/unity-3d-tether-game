using UnityEngine;

public class PatrolObstacle : MonoBehaviour
{
    [Header("Movement Settings")]
    public Vector3 moveDirection = Vector3.right;
    public float distance = 5f;
    public float speed = 2f;

    private Vector3 startPosition;
    private float localTimer;

    void Start()
    {
        startPosition = transform.position;
        localTimer = 0f;
    }

    void Update()
    {
        if (!OrbitalSlinger.hasLaunched || PauseManager.isPaused) return;

        localTimer += Time.deltaTime;

        float moveProgress = Mathf.PingPong(localTimer * speed, distance);
        transform.position = startPosition + (moveDirection.normalized * moveProgress);
    }
}
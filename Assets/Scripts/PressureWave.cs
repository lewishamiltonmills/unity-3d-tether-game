using UnityEngine.SceneManagement;
using UnityEngine;
using System.Collections;

public class PressureWave : MonoBehaviour
{
    [Header("Movement Settings")]
    public float waveSpeed = 2f;
    public float startDelay = 1.0f; // 1 second delay by default

    private bool shouldMove = false;

    void Update()
    {
        if (shouldMove)
        {
            transform.Translate(Vector3.up * waveSpeed * Time.deltaTime);
        }
    }

    // This is called by your OrbitalSlinger Master Launch
    public void StartWave()
    {
        StartCoroutine(DelayMovement());
    }

    IEnumerator DelayMovement()
    {
        Debug.Log($"Black hole waiting for {startDelay} seconds...");
        yield return new WaitForSeconds(startDelay);

        shouldMove = true;
        Debug.Log("Black hole is now moving!");
    }
}
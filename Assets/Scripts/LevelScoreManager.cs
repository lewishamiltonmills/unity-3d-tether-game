using UnityEngine;

public class LevelScoreManager : MonoBehaviour
{
    [Header("Time Thresholds (Seconds)")]
    public float threeStarTime = 15f;
    public float twoStarTime = 30f;

    private float timer = 0f;
    private bool isTimerRunning = false;

    void Update()
    {
        if (isTimerRunning)
        {
            timer += Time.deltaTime;
        }
    }

    public void StartTimer()
    {
        timer = 0f;
        isTimerRunning = true;
        Debug.Log("Timer Started!");
    }

    public void StopTimer()
    {
        isTimerRunning = false;
        Debug.Log("Timer Stopped! Final Time: " + timer);
    }

    public int GetStarRating()
    {
        if (timer <= 0.001f) Debug.LogWarning("Timer was 0 when calculating stars!");

        if (timer <= threeStarTime) return 3;
        if (timer <= twoStarTime) return 2;
        return 1;
    }

    public float GetCurrentTime()
    {
        return timer;
    }
}
using UnityEngine;
using UnityEngine.UI;

public class TimerBarUI : MonoBehaviour
{
    [Header("References")]
    public RectTransform timerBarFill;

    [Header("Colors")]
    public Color threeStarColor = Color.green;
    public Color twoStarColor = Color.yellow;
    public Color oneStarColor = Color.red;

    [Header("Bar Settings")]
    public float minimumBarWidth = 50f;

    private LevelScoreManager scoreManager;
    private float threeStarTime;
    private float twoStarTime;
    private float maxTime;
    private Image barImage;
    private float maxWidth;

    private void Start()
    {
        scoreManager = FindFirstObjectByType<LevelScoreManager>();

        if (scoreManager != null)
        {
            threeStarTime = scoreManager.threeStarTime;
            twoStarTime = scoreManager.twoStarTime;
        }
        else
        {
            Debug.LogError("TimerBarUI: LevelScoreManager not found!");
            return;
        }

        maxTime = twoStarTime;

        if (timerBarFill == null)
        {
            Debug.LogError("TimerBarUI: timerBarFill RectTransform not assigned!");
        }

        if (timerBarFill != null)
        {
            barImage = timerBarFill.GetComponent<Image>();
            maxWidth = timerBarFill.rect.width;

            timerBarFill.anchorMin = new Vector2(0, timerBarFill.anchorMin.y);
            timerBarFill.anchorMax = new Vector2(0, timerBarFill.anchorMax.y);
            timerBarFill.pivot = new Vector2(0, timerBarFill.pivot.y);
        }
    }

    private void Update()
    {
        if (scoreManager == null || !OrbitalSlinger.hasLaunched)
        {
            return;
        }

        UpdateTimerBar();
    }

    private void UpdateTimerBar()
    {
        float currentTime = scoreManager.GetCurrentTime();

        float fillAmount;
        if (currentTime < threeStarTime)
        {
            fillAmount = 1f - ((currentTime / threeStarTime) * (1f / 3f));
        }
        else if (currentTime < twoStarTime)
        {
            fillAmount = (2f / 3f) - (((currentTime - threeStarTime) / (twoStarTime - threeStarTime)) * (1f / 3f));
        }
        else
        {
            fillAmount = (1f / 3f) - (((currentTime - twoStarTime) / (twoStarTime * 0.5f)) * (1f / 3f));
        }

        fillAmount = Mathf.Clamp01(fillAmount);

        if (timerBarFill != null)
        {
            Vector2 sizeDelta = timerBarFill.sizeDelta;
            float barWidth = Mathf.Lerp(minimumBarWidth, maxWidth, fillAmount);
            sizeDelta.x = barWidth;
            timerBarFill.sizeDelta = sizeDelta;
        }

        UpdateBarColor(currentTime);
    }

    private void UpdateBarColor(float currentTime)
    {
        if (barImage == null) return;

        if (currentTime < threeStarTime)
        {
            barImage.color = threeStarColor;
        }
        else if (currentTime < twoStarTime)
        {
            barImage.color = twoStarColor;
        }
        else
        {
            barImage.color = oneStarColor;
        }
    }
}

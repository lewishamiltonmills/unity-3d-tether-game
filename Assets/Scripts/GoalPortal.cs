using UnityEngine;
using UnityEngine.SceneManagement;

public class GoalPortal : MonoBehaviour
{
    [Header("UI Reference")]
    public GameObject levelCompletePanel;
    public GameObject defaultPanel;
    public GameObject pauseButton;
    public GameObject[] starIcons;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip levelClearSound;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            CompleteLevel();
        }
    }

    void CompleteLevel()
    {
        LevelScoreManager scoreManager = FindFirstObjectByType<LevelScoreManager>();
        int stars = 0;

        if (scoreManager != null)
        {
            scoreManager.StopTimer();
            stars = scoreManager.GetStarRating();
            ShowStars(stars);

            int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
            string saveKey = "Level_" + currentSceneIndex + "_Stars";

            int previousBest = PlayerPrefs.GetInt(saveKey, 0);
            if (stars > previousBest)
            {
                PlayerPrefs.SetInt(saveKey, stars);
                PlayerPrefs.Save();
                Debug.Log($"New High Score Saved for Level {currentSceneIndex}: {stars} stars!");
            }
        }

        OrbitalSlinger orbitalSlinger = FindFirstObjectByType<OrbitalSlinger>();
        if (orbitalSlinger != null)
        {
            orbitalSlinger.StopLaunchLoopSound();
        }

        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.PlayOutro();
        }

        if (audioSource != null && levelClearSound != null)
        {
            audioSource.PlayOneShot(levelClearSound);
        }

        Time.timeScale = 0f;
        defaultPanel.SetActive(false);
        pauseButton.SetActive(false);


        if (levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(true);
        }
    }

    void ShowStars(int starCount)
    {
        foreach (GameObject star in starIcons) star.SetActive(false);

        for (int i = 0; i < starCount; i++)
        {
            if (i < starIcons.Length)
            {
                starIcons[i].SetActive(true);
            }
        }
    }

}
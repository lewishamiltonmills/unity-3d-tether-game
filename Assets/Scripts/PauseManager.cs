using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    public GameObject pauseMenuPanel;
    public GameObject defaultPanel;
    public GameObject gameOverPanel;

    public static bool isPaused = false;
    private bool hasStarted = false;

    private void Start()
    {
        isPaused = false;
        ResumeGame();
    }

    public void SetGameStarted()
    {
        hasStarted = true;
        if (defaultPanel != null) defaultPanel.SetActive(false);
    }

    public void TogglePause()
    {
        isPaused = !isPaused;

        if (isPaused)
        {
            Time.timeScale = 0f;
            if (MusicManager.Instance != null)
            {
                MusicManager.Instance.PauseMusic();
            }
            if (defaultPanel != null) defaultPanel.SetActive(false);
            if (pauseMenuPanel != null) pauseMenuPanel.SetActive(true);
        }
        else ResumeGame();
    }

    public void GameOver()
    {
        isPaused = true;
        Time.timeScale = 0f;

        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.PlayOutro();
        }

        if (defaultPanel != null) defaultPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.ResumeMusic();
        }
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);

        if (!hasStarted && defaultPanel != null)
            defaultPanel.SetActive(true);
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadNextLevel()
    {
        Time.timeScale = 1f;
        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextIndex < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(nextIndex);
        else
            SceneManager.LoadScene(0);
    }

    public void ExitToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
}
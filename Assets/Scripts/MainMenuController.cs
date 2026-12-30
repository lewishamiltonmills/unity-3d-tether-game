using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Menu Panels")]
    public GameObject mainMenuPanel;
    public GameObject levelSelectPanel;
    public GameObject howToPlayPanel1;
    public GameObject howToPlayPanel2;

    // --- Navigation ---

    void Awake()
    {
        Application.targetFrameRate = 60;
    }


    public void OpenLevelSelect()
    {
        mainMenuPanel.SetActive(false);
        levelSelectPanel.SetActive(true);
    }

    public void CloseLevelSelect()
    {
        mainMenuPanel.SetActive(true);
        levelSelectPanel.SetActive(false);
    }

    public void OpenHowToPlay1()
    {
        mainMenuPanel.SetActive(false);
        howToPlayPanel1.SetActive(true);
    }

    public void OpenHowToPlay2()
    {
        howToPlayPanel1.SetActive(false);
        howToPlayPanel2.SetActive(true);
    }

    public void CloseHowToPlay()
    {
        mainMenuPanel.SetActive(true);
        howToPlayPanel2.SetActive(false);
    }

    public void LoadLevel(int levelIndex)
    {
        SceneManager.LoadScene(levelIndex);
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game Pressed");
        Application.Quit();
    }
}

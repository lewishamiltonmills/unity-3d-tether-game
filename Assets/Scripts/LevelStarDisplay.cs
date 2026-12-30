using UnityEngine;

public class LevelStarDisplay : MonoBehaviour
{
    [Header("Settings")]
    public int levelIndex;
    public GameObject[] starIcons;
    public GameObject buttonVisuals;

    void Start()
    {
        UpdateStarDisplay();
    }

    public void UpdateStarDisplay()
    {
        if (levelIndex > 1)
        {
            string prevLevelKey = "Level_" + (levelIndex - 1) + "_Stars";
            int prevStars = PlayerPrefs.GetInt(prevLevelKey, 0);

            if (prevStars <= 0)
            {
                buttonVisuals.SetActive(false);
                return;
            }
        }

        buttonVisuals.SetActive(true);

        string saveKey = "Level_" + levelIndex + "_Stars";
        int starCount = PlayerPrefs.GetInt(saveKey, 0);

        foreach (GameObject star in starIcons) star.SetActive(false);

        for (int i = 0; i < starCount; i++)
        {
            if (i < starIcons.Length) starIcons[i].SetActive(true);
        }
    }
}
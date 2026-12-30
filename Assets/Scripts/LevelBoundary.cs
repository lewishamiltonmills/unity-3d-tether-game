using UnityEngine;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelBoundary : MonoBehaviour
{
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            AudioManager.Instance.PlayDeathSound();
            FindFirstObjectByType<PauseManager>().GameOver();
        }
    }
}
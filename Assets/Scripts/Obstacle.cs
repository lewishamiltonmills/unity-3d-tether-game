using UnityEngine;
using UnityEngine;

public class Obstacle : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            AudioManager.Instance.PlayDeathSound();

            PauseManager pm = FindFirstObjectByType<PauseManager>();
            if (pm != null)
            {
                pm.GameOver();
            }
        }
    }
}

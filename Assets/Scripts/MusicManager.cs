using UnityEngine;
using System.Collections;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }

    [Header("Audio Source")]
    public AudioSource musicSource;

    [Header("Music Clips")]
    public AudioClip introClip;
    public AudioClip loopClip;
    public AudioClip outroClip;

    private bool isPlayingOutro = false;
    private Coroutine transitionCoroutine;
    private bool isPaused = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        if (musicSource == null)
        {
            musicSource = GetComponent<AudioSource>();
        }

        if (musicSource == null)
        {
            Debug.LogError("MusicManager: No AudioSource found!");
        }
    }

    public void StartLevelMusic()
    {
        if (musicSource == null || introClip == null)
        {
            Debug.LogWarning("MusicManager: Missing AudioSource or intro clip!");
            return;
        }

        if (transitionCoroutine != null)
        {
            StopCoroutine(transitionCoroutine);
        }

        isPlayingOutro = false;
        musicSource.clip = introClip;
        musicSource.loop = false;
        musicSource.Play();

        transitionCoroutine = StartCoroutine(WaitForIntroToFinish());
    }

    private IEnumerator WaitForIntroToFinish()
    {
        yield return new WaitForSeconds(introClip.length);
        PlayLoop();
    }

    private void PlayLoop()
    {
        if (musicSource == null || loopClip == null || isPlayingOutro)
        {
            return;
        }

        musicSource.clip = loopClip;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void PlayOutro()
    {
        if (musicSource == null || outroClip == null)
        {
            Debug.LogWarning("MusicManager: Missing AudioSource or outro clip!");
            return;
        }

        if (transitionCoroutine != null)
        {
            StopCoroutine(transitionCoroutine);
        }

        isPlayingOutro = true;
        musicSource.Stop();
        musicSource.clip = outroClip;
        musicSource.loop = false;
        musicSource.Play();
    }

    public void StopMusic()
    {
        if (musicSource != null)
        {
            musicSource.Stop();
            isPlayingOutro = false;
            isPaused = false;

            if (transitionCoroutine != null)
            {
                StopCoroutine(transitionCoroutine);
            }
        }
    }

    public void PauseMusic()
    {
        if (musicSource != null && musicSource.isPlaying)
        {
            musicSource.Pause();
            isPaused = true;
        }
    }

    public void ResumeMusic()
    {
        if (musicSource != null && isPaused)
        {
            musicSource.UnPause();
            isPaused = false;

            if (transitionCoroutine == null && !isPlayingOutro && musicSource.clip == introClip)
            {
                transitionCoroutine = StartCoroutine(WaitForIntroToFinish());
            }
        }
    }
}


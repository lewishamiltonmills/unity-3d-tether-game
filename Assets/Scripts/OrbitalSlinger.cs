using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class OrbitalSlinger : MonoBehaviour
{
    private Rigidbody rb;
    private LineRenderer lr;
    private Transform currentAnchor;

    [Header("Visuals")]
    public TrailRenderer thrusterTrail;
    public Material defaultMaterial;
    public Material focusedMaterial;
    public Material tetheredMaterial;

    [Header("UI References")]
    public GameObject launchButton;

    [Header("Speed Settings")]
    public float baseSpeed = 15f;
    public float maxSpeed = 35f;
    public float acceleration = 10f;
    public float deceleration = 5f;

    [Header("Orbit Physics")]
    public float anchorSearchRadius = 25f;
    public float rotationSmoothing = 15f;
    public float orbitCorrectionStrength = 5f;

    private float currentSpeed;
    private bool isTethered = false;
    private float orbitRadius;
    private bool clockwiseOrbit;
    private MeshRenderer currentFocusedRenderer;

    public static bool hasLaunched = false;

    [Header("Dependencies")]
    public PressureWave pressureWaveScript;
    public LevelScoreManager scoreManagerScript;
    public PauseManager pauseManagerScript;

    [Header("Audio")]
    public AudioSource tetherAudioSource;
    public AudioClip tetherStartSound;
    public AudioClip tetherStopSound;
    public AudioSource loopAudioSource;
    public AudioClip launchLoopSound;

    [Header("Audio Loop Settings")]
    public float minVolume = 0.05f;
    public float maxVolume = 0.5f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        lr = GetComponent<LineRenderer>();

        if (tetherAudioSource == null) tetherAudioSource = GetComponent<AudioSource>();

        rb.useGravity = false;
        rb.linearDamping = 0;
        rb.angularDamping = 0.5f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        lr.positionCount = 0;

        currentSpeed = 0;
        hasLaunched = false;
        rb.linearVelocity = Vector3.zero;

        if (launchButton != null) launchButton.SetActive(true);
    }

    public void LaunchGame()
    {
        if (hasLaunched) return;

        hasLaunched = true;
        currentSpeed = baseSpeed;

        if (loopAudioSource != null && launchLoopSound != null)
        {
            loopAudioSource.clip = launchLoopSound;
            loopAudioSource.loop = true;
            loopAudioSource.volume = minVolume;
            loopAudioSource.Play();
        }

        if (MusicManager.Instance != null)
        {
            MusicManager.Instance.StartLevelMusic();
        }

        if (pauseManagerScript != null) pauseManagerScript.SetGameStarted();
        if (launchButton != null) launchButton.SetActive(false);
        if (pressureWaveScript != null) pressureWaveScript.StartWave();
        if (scoreManagerScript != null) scoreManagerScript.StartTimer();

        Debug.Log("Master Launch Triggered.");
    }

    void Update()
    {
        if (!hasLaunched)
        {
            CheckForInitialLaunch();
            return;
        }

        if (PauseManager.isPaused)
        {
            if (loopAudioSource != null && loopAudioSource.isPlaying)
            {
                loopAudioSource.Pause();
            }
        }
        else
        {
            if (loopAudioSource != null && !loopAudioSource.isPlaying && hasLaunched)
            {
                loopAudioSource.UnPause();
            }

            float speedFactor = Mathf.Clamp01((currentSpeed - baseSpeed) / (maxSpeed - baseSpeed));
            if (loopAudioSource != null)
            {
                loopAudioSource.volume = Mathf.Lerp(minVolume, maxVolume, speedFactor);
            }
        }

        if (!isTethered) HighlightClosestAnchor();

        HandleInput();
        DrawTether();
    }

    private void CheckForInitialLaunch()
    {
        if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame)
        {
            if (IsPointerOverUI()) return;
            LaunchGame();
        }
    }

    void HighlightClosestAnchor()
    {
        Transform bestTarget = FindClosestAnchor();

        if (bestTarget != null)
        {
            MeshRenderer newRenderer = bestTarget.GetComponentInChildren<MeshRenderer>();

            if (currentFocusedRenderer != newRenderer)
            {
                if (currentFocusedRenderer != null) currentFocusedRenderer.material = defaultMaterial;
                currentFocusedRenderer = newRenderer;
                if (currentFocusedRenderer != null) currentFocusedRenderer.material = focusedMaterial;
            }
        }
        else if (currentFocusedRenderer != null)
        {
            currentFocusedRenderer.material = defaultMaterial;
            currentFocusedRenderer = null;
        }
    }

    Transform FindClosestAnchor()
    {
        Collider[] anchors = Physics.OverlapSphere(transform.position, anchorSearchRadius);
        float closestDist = Mathf.Infinity;
        Transform bestTarget = null;

        foreach (var hit in anchors)
        {
            if (hit.CompareTag("Anchor"))
            {
                float dist = Vector3.Distance(transform.position, hit.transform.position);
                if (dist < closestDist)
                {
                    closestDist = dist;
                    bestTarget = hit.transform;
                }
            }
        }
        return bestTarget;
    }

    void HandleInput()
    {
        if (Pointer.current == null) return;

        bool wasPressed = Pointer.current.press.wasPressedThisFrame;
        bool wasReleased = Pointer.current.press.wasReleasedThisFrame;

        if (wasPressed && !IsPointerOverUI()) TryTether();
        else if (wasReleased) Release();
    }

    void TryTether()
    {
        Transform bestTarget = FindClosestAnchor();

        if (bestTarget != null)
        {
            currentAnchor = bestTarget;
            isTethered = true;
            orbitRadius = Vector3.Distance(transform.position, currentAnchor.position);

            if (tetherAudioSource != null && tetherStartSound != null)
            {
                tetherAudioSource.PlayOneShot(tetherStartSound);
            }

            if (currentFocusedRenderer != null)
                currentFocusedRenderer.material = tetheredMaterial;

            Vector3 dirToAnchor = (currentAnchor.position - transform.position).normalized;
            float side = Vector3.SignedAngle(rb.linearVelocity, dirToAnchor, Vector3.forward);
            clockwiseOrbit = side > 0;
        }
    }

    void Release()
    {
        if (isTethered && tetherAudioSource != null && tetherStopSound != null)
        {
            tetherAudioSource.PlayOneShot(tetherStopSound);
        }

        if (currentFocusedRenderer != null)
        {
            currentFocusedRenderer.material = defaultMaterial;
            currentFocusedRenderer = null;
        }

        isTethered = false;
        currentAnchor = null;
        lr.positionCount = 0;
    }

    private bool IsPointerOverUI()
    {
        if (EventSystem.current.IsPointerOverGameObject()) return true;
        for (int i = 0; i < Input.touchCount; i++)
        {
            if (EventSystem.current.IsPointerOverGameObject(Input.GetTouch(i).fingerId)) return true;
        }
        return false;
    }

    public void StopLaunchLoopSound()
    {
        if (loopAudioSource != null && loopAudioSource.isPlaying)
        {
            loopAudioSource.Stop();
        }
    }

    void FixedUpdate()
    {
        if (!hasLaunched) return;

        if (isTethered && currentAnchor != null) HandleTetheredMovement();
        else HandleFreeFlight();

        RotateTowardsVelocity();
    }

    void HandleTetheredMovement()
    {
        currentSpeed = Mathf.MoveTowards(currentSpeed, maxSpeed, acceleration * Time.fixedDeltaTime);
        Vector3 dirToAnchor = (currentAnchor.position - transform.position).normalized;
        float currentDist = Vector3.Distance(transform.position, currentAnchor.position);

        Vector3 tangent = clockwiseOrbit ? Vector3.Cross(dirToAnchor, Vector3.forward) : Vector3.Cross(Vector3.forward, dirToAnchor);
        Vector3 orbitVelocity = tangent * currentSpeed;

        float error = currentDist - orbitRadius;
        Vector3 correctionVelocity = dirToAnchor * (error * orbitCorrectionStrength);

        rb.linearVelocity = orbitVelocity + correctionVelocity;
    }

    void HandleFreeFlight()
    {
        currentSpeed = Mathf.MoveTowards(currentSpeed, baseSpeed, deceleration * Time.fixedDeltaTime);
        rb.linearVelocity = transform.up * currentSpeed;
    }

    void RotateTowardsVelocity()
    {
        if (rb.linearVelocity.sqrMagnitude > 0.1f)
        {
            Quaternion targetRot = Quaternion.LookRotation(Vector3.forward, rb.linearVelocity.normalized);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSmoothing * Time.deltaTime);
        }
    }

    void DrawTether()
    {
        if (isTethered && currentAnchor != null)
        {
            lr.positionCount = 2;
            lr.SetPosition(0, transform.position);
            lr.SetPosition(1, currentAnchor.position);
        }
        else lr.positionCount = 0;
    }
}
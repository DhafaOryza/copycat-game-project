using System.Collections;
using _02_Script.CoreGame.Entity.Player;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Camera))]
public class MainCameraFollow : MonoBehaviour
{
    public static MainCameraFollow Instance { get; private set; }

    [Header("Follow Player Settings")]
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 followOffset = new Vector3(0f, 1.2f, -10f);
    [SerializeField] private float smoothTime = 0.12f;
    [SerializeField] private bool followX = true;
    [SerializeField] private bool followY = true;

    [Header("1. Camera Focus to Enemy")]
    [Tooltip("Waktu yang dibutuhkan kamera untuk bergerak dari posisinya ke arah Enemy.")]
    [SerializeField] private float focusDuration = 0.07f;
    [SerializeField] private AnimationCurve focusCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [Header("2. Hit Freeze (Hit Stop)")]
    [Tooltip("Durasi jeda frame saat kamera sudah berada di posisi Enemy.")]
    [SerializeField] private float hitFreezeDuration = 0.06f;

    [Header("3. Screen Shake (Post-Freeze)")]
    [Tooltip("Durasi getaran kamera yang dimulai setelah gameplay resume.")]
    [SerializeField] private float shakeDuration = 0.12f;
    [SerializeField] private float shakeIntensity = 0.25f;
    [SerializeField] private float shakeFrequency = 50f;

    [Header("4. Camera Return")]
    [Tooltip("Waktu yang dibutuhkan kamera untuk kembali mengikuti Player secara mulus.")]
    [SerializeField] private float returnDuration = 0.15f;
    [SerializeField] private AnimationCurve returnCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    private Camera cam;
    private Vector3 currentVelocity;
    private Coroutine activeSequenceRoutine;
    private bool isExecutingSequence = false;
    private Vector3 sequenceCameraPosition;
    private float previousTimeScale = 1f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        cam = GetComponent<Camera>();
        AutoFindTargetIfNeeded();
    }

    private void LateUpdate()
    {
        AutoFindTargetIfNeeded();

        // Jika sedang menjalankan sequence khusus (Focus/Freeze/Shake), biarkan coroutine yang mengendalikan posisi
        if (isExecutingSequence)
        {
            transform.position = sequenceCameraPosition;
            return;
        }

        // Mode Follow Player Normal
        if (target != null)
        {
            Vector3 desired = target.position + followOffset;
            if (!followX) desired.x = transform.position.x;
            if (!followY) desired.y = transform.position.y;
            desired.z = followOffset.z;

            transform.position = Vector3.SmoothDamp(transform.position, desired, ref currentVelocity, Mathf.Max(0.01f, smoothTime));
        }
        else
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, followOffset.z);
        }
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    /// <summary>
    /// Memulai rangkaian Juicy Combat Feedback: Focus ke Enemy -> Tiba -> Hit Freeze -> Resume -> Shake -> Return.
    /// </summary>
    public void PlayHitSequence(Vector3 enemyWorldPosition)
    {
        if (activeSequenceRoutine != null)
        {
            StopCoroutine(activeSequenceRoutine);
            // Kembalikan timeScale jika sequence sebelumnya terpotong di tengah freeze
            if (Time.timeScale == 0f)
            {
                Time.timeScale = previousTimeScale > 0f ? previousTimeScale : 1f;
            }
        }

        activeSequenceRoutine = StartCoroutine(HitSequenceRoutine(enemyWorldPosition));
    }

    private IEnumerator HitSequenceRoutine(Vector3 enemyWorldPosition)
    {
        isExecutingSequence = true;

        // Tentukan titik kamera tepat di posisi Enemy (dengan z offset kamera)
        Vector3 focusTargetPos = new Vector3(enemyWorldPosition.x, enemyWorldPosition.y + (followOffset.y * 0.4f), followOffset.z);
        Vector3 startCamPos = transform.position;

        // ========================================================
        // LANGKAH 1: Kamera bergerak menuju posisi Enemy
        // ========================================================
        float elapsedFocus = 0f;
        float durFocus = Mathf.Max(0.01f, focusDuration);

        while (elapsedFocus < durFocus)
        {
            elapsedFocus += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsedFocus / durFocus);
            float curveT = focusCurve != null ? focusCurve.Evaluate(t) : t;

            sequenceCameraPosition = Vector3.Lerp(startCamPos, focusTargetPos, curveT);
            yield return null;
        }

        // ========================================================
        // LANGKAH 2: Kamera Tiba di Posisi Fokus -> Aktifkan Hit Freeze
        // ========================================================
        sequenceCameraPosition = focusTargetPos;

        previousTimeScale = Time.timeScale > 0f ? Time.timeScale : 1f;
        Time.timeScale = 0f; // Freeze gameplay

        yield return new WaitForSecondsRealtime(hitFreezeDuration);

        // ========================================================
        // LANGKAH 3: Pulihkan Gameplay (Resume)
        // ========================================================
        Time.timeScale = previousTimeScale;

        // ========================================================
        // LANGKAH 4: Screen Shake & Return secara Bersamaan
        // ========================================================
        float elapsedShakeReturn = 0f;
        float maxDuration = Mathf.Max(shakeDuration, returnDuration);

        Vector3 returnStartPos = focusTargetPos;

        while (elapsedShakeReturn < maxDuration)
        {
            elapsedShakeReturn += Time.deltaTime; // Mengikuti gameplay time

            // Hitung Shake Offset
            Vector3 shakeOffset = Vector3.zero;
            if (elapsedShakeReturn < shakeDuration)
            {
                float shakeProgress = elapsedShakeReturn / shakeDuration;
                float damper = 1f - shakeProgress;
                damper *= damper; // Falloff kuadratik yang tegas

                float angle = elapsedShakeReturn * shakeFrequency * Mathf.PI * 2f;
                float noiseX = (Mathf.PerlinNoise(angle, 0.123f) * 2f - 1f);
                float noiseY = (Mathf.PerlinNoise(0.456f, angle) * 2f - 1f);
                Vector2 randomCircle = Random.insideUnitCircle * 0.35f;

                shakeOffset = new Vector3(
                    (noiseX + randomCircle.x) * shakeIntensity * damper,
                    (noiseY + randomCircle.y) * shakeIntensity * damper,
                    0f
                );
            }

            // Hitung Return Base (bergerak dari posisi Enemy kembali ke posisi ideal Player)
            Vector3 desiredPlayerPos = target != null ? target.position + followOffset : returnStartPos;
            desiredPlayerPos.z = followOffset.z;

            float returnProgress = Mathf.Clamp01(elapsedShakeReturn / returnDuration);
            float returnCurveT = returnCurve != null ? returnCurve.Evaluate(returnProgress) : returnProgress;

            Vector3 baseReturnPos = Vector3.Lerp(returnStartPos, desiredPlayerPos, returnCurveT);

            sequenceCameraPosition = baseReturnPos + shakeOffset;
            yield return null;
        }

        // ========================================================
        // LANGKAH 5: Selesai, Kembalikan ke Normal Follow
        // ========================================================
        isExecutingSequence = false;
        activeSequenceRoutine = null;
    }

    private void AutoFindTargetIfNeeded()
    {
        if (target != null) return;

        // Cari PlayerMovement terlebih dahulu agar kamera menempel ke Rigidbody aktual
        var playerMovement = FindAnyObjectByType<PlayerMovement>();
        if (playerMovement != null && playerMovement.BodyRb != null)
        {
            target = playerMovement.BodyRb.transform;
            return;
        }

        var playerEntity = FindAnyObjectByType<PlayerEntity>();
        if (playerEntity != null)
        {
            target = playerEntity.transform;
        }
    }

    private void OnDisable()
    {
        if (activeSequenceRoutine != null)
        {
            StopCoroutine(activeSequenceRoutine);
            activeSequenceRoutine = null;
        }

        // Pengaman: Jangan biarkan timeScale macet di 0 jika game object dinonaktifkan
        if (Time.timeScale == 0f)
        {
            Time.timeScale = previousTimeScale > 0f ? previousTimeScale : 1f;
        }

        isExecutingSequence = false;
    }
}

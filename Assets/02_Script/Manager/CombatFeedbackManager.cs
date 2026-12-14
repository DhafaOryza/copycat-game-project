using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class CombatFeedbackManager : MonoBehaviour
{
    public static CombatFeedbackManager Instance { get; private set; }

    [Header("Hit Freeze (Hit Stop)")]
    [SerializeField] private float hitFreezeDuration = 0.065f;
    [Range(0f, 1f)]
    [SerializeField] private float hitFreezeTimeScale = 0f;

    [Header("Camera Focus")]
    [SerializeField] private Camera targetCamera;
    [SerializeField] private float focusDuration = 0.08f;
    [Range(0f, 0.5f)]
    [SerializeField] private float focusWeight = 0.12f;

    [Header("Screen Shake")]
    [SerializeField] private float shakeDuration = 0.14f;
    [SerializeField] private float shakeIntensity = 0.22f;
    [SerializeField] private float shakeFrequency = 45f;

    [Header("Zoom Punch (Orthographic)")]
    [SerializeField] private bool useZoomPunch = true;
    [SerializeField] private float zoomPunchAmount = 0.35f;
    [SerializeField] private float zoomPunchInDuration = 0.05f;
    [SerializeField] private float zoomPunchOutDuration = 0.12f;

    private Coroutine activeFeedbackRoutine;
    private Vector3 baseCamPos;
    private float baseOrthoSize;
    private bool hasCameraBase;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (targetCamera == null)
            targetCamera = Camera.main;

        CacheCameraBase();
    }

    private void CacheCameraBase()
    {
        if (targetCamera == null) return;
        baseCamPos = targetCamera.transform.position;
        baseOrthoSize = targetCamera.orthographicSize;
        hasCameraBase = true;
    }

    public void PlayHitFeedback(BaseEntity targetEntity)
    {
        if (targetEntity != null)
            PlayHitFeedback(targetEntity.BodyPosition);
    }

    public void PlayHitFeedback(Vector3 hitTargetPosition)
    {
        if (activeFeedbackRoutine != null)
        {
            StopCoroutine(activeFeedbackRoutine);
            RestoreCameraImmediate();
        }

        activeFeedbackRoutine = StartCoroutine(HitSequenceRoutine(hitTargetPosition));
    }

    private IEnumerator HitSequenceRoutine(Vector3 hitTargetPosition)
    {
        if (targetCamera == null)
            yield break;

        // Capture base from current camera (supports static camera; keeps it stable)
        if (!hasCameraBase) CacheCameraBase();
        Vector3 routineBasePos = baseCamPos;
        float routineBaseSize = baseOrthoSize;

        // 1) Hit Freeze (impact pause)
        float originalTimeScale = Time.timeScale;
        Time.timeScale = hitFreezeTimeScale;
        yield return new WaitForSecondsRealtime(hitFreezeDuration);
        Time.timeScale = originalTimeScale;

        if (targetCamera == null) yield break;

        // 2) Focus + zoom-in punch toward hit
        Vector3 focusTargetPos = Vector3.Lerp(routineBasePos, hitTargetPosition, focusWeight);
        focusTargetPos.z = routineBasePos.z;
        float zoomTargetSize = Mathf.Max(0.1f, routineBaseSize - zoomPunchAmount);

        float t = 0f;
        float focusInDuration = Mathf.Max(0.01f, focusDuration);
        while (t < focusInDuration)
        {
            t += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(t / focusInDuration);
            float eased = 1f - Mathf.Pow(1f - p, 3f); // ease out

            targetCamera.transform.position = Vector3.Lerp(routineBasePos, focusTargetPos, eased);
            if (useZoomPunch && targetCamera.orthographic)
                targetCamera.orthographicSize = Mathf.Lerp(routineBaseSize, zoomTargetSize, eased);

            yield return null;
        }

        // 3) Shake (decaying) around focus point
        float elapsedShake = 0f;
        float shakeDur = Mathf.Max(0.01f, shakeDuration);
        while (elapsedShake < shakeDur)
        {
            elapsedShake += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(elapsedShake / shakeDur);
            float damper = 1f - p; // linear decay
            damper *= damper;      // smoother falloff

            float angle = elapsedShake * shakeFrequency * Mathf.PI * 2f;
            // Perlin-ish directional shake + a bit of randomness for punch
            float x = (Mathf.PerlinNoise(angle, 0.123f) * 2f - 1f);
            float y = (Mathf.PerlinNoise(0.456f, angle) * 2f - 1f);
            Vector2 random = UnityEngine.Random.insideUnitCircle * 0.35f;
            Vector3 offset = new Vector3((x + random.x) * shakeIntensity * damper, (y + random.y) * shakeIntensity * damper, 0f);

            targetCamera.transform.position = focusTargetPos + offset;
            yield return null;
        }

        // 4) Return camera position + zoom back to base
        Vector3 returnFromPos = targetCamera.transform.position;
        float returnFromSize = targetCamera.orthographic ? targetCamera.orthographicSize : routineBaseSize;
        float returnDuration = Mathf.Max(0.01f, useZoomPunch ? zoomPunchOutDuration : 0.08f);
        float elapsedReturn = 0f;
        while (elapsedReturn < returnDuration)
        {
            elapsedReturn += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(elapsedReturn / returnDuration);
            float eased = 1f - Mathf.Pow(1f - p, 2f);

            targetCamera.transform.position = Vector3.Lerp(returnFromPos, routineBasePos, eased);
            if (useZoomPunch && targetCamera.orthographic)
                targetCamera.orthographicSize = Mathf.Lerp(returnFromSize, routineBaseSize, eased);

            yield return null;
        }

        RestoreCameraImmediate();
        activeFeedbackRoutine = null;
    }

    private void RestoreCameraImmediate()
    {
        if (targetCamera == null) return;
        if (!hasCameraBase) return;

        targetCamera.transform.position = baseCamPos;
        if (targetCamera.orthographic)
            targetCamera.orthographicSize = baseOrthoSize;
    }

    private void OnDisable()
    {
        if (activeFeedbackRoutine != null)
        {
            StopCoroutine(activeFeedbackRoutine);
            activeFeedbackRoutine = null;
        }
        Time.timeScale = 1f;
        RestoreCameraImmediate();
    }
}

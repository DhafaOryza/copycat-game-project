using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class CombatFeedbackManager : MonoBehaviour
{
    public static CombatFeedbackManager Instance { get; private set; }

    [Header("Hit Freeze (Hit Stop)")]
    [SerializeField] private float hitFreezeDuration = 0.06f;

    [Header("Camera Focus")]
    [SerializeField] private Camera targetCamera;
    [SerializeField] private float focusDuration = 0.15f;
    [Range(0f, 0.5f)]
    [SerializeField] private float focusWeight = 0.2f;

    [Header("Screen Shake")]
    [SerializeField] private float shakeDuration = 0.12f;
    [SerializeField] private float shakeIntensity = 0.25f;

    private Coroutine activeFeedbackRoutine;
    private Vector3 initialCamPos;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        if (targetCamera != null)
        {
            initialCamPos = targetCamera.transform.position;
        }
    }

    public void PlayHitFeedback(BaseEntity targetEntity)
    {
        if (targetEntity != null)
        {
            PlayHitFeedback(targetEntity.BodyPosition);
        }
    }

    public void PlayHitFeedback(Vector3 hitTargetPosition)
    {
        if (activeFeedbackRoutine != null)
        {
            StopCoroutine(activeFeedbackRoutine);
            if (targetCamera != null) targetCamera.transform.position = initialCamPos;
        }

        activeFeedbackRoutine = StartCoroutine(HitSequenceRoutine(hitTargetPosition));
    }

    private IEnumerator HitSequenceRoutine(Vector3 hitTargetPosition)
    {
        if (targetCamera != null)
        {
            initialCamPos = new Vector3(targetCamera.transform.position.x, targetCamera.transform.position.y, initialCamPos.z);
        }

        // Hit Freeze
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(hitFreezeDuration);
        Time.timeScale = 1f;

        if (targetCamera == null) yield break;

        // Camera Focus ke posisi fisik musuh
        Vector3 focusTargetPos = Vector3.Lerp(initialCamPos, hitTargetPosition, focusWeight);
        focusTargetPos.z = initialCamPos.z;

        float elapsedFocus = 0f;
        while (elapsedFocus < focusDuration)
        {
            elapsedFocus += Time.deltaTime;
            targetCamera.transform.position = Vector3.Lerp(initialCamPos, focusTargetPos, elapsedFocus / focusDuration);
            yield return null;
        }

        // Screen Shake
        float elapsedShake = 0f;
        while (elapsedShake < shakeDuration)
        {
            elapsedShake += Time.deltaTime;
            Vector2 randomOffset = UnityEngine.Random.insideUnitCircle * shakeIntensity;
            targetCamera.transform.position = focusTargetPos + new Vector3(randomOffset.x, randomOffset.y, 0f);
            yield return null;
        }

        // Smooth Return
        float elapsedReturn = 0f;
        float returnDuration = 0.1f;
        Vector3 currentCamPos = targetCamera.transform.position;

        while (elapsedReturn < returnDuration)
        {
            elapsedReturn += Time.deltaTime;
            targetCamera.transform.position = Vector3.Lerp(currentCamPos, initialCamPos, elapsedReturn / returnDuration);
            yield return null;
        }

        targetCamera.transform.position = initialCamPos;
        activeFeedbackRoutine = null;
    }
}
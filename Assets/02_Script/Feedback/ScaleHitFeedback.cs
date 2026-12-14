using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class ScaleHitFeedback : MonoBehaviour
{
    [Header("Scale Punch Settings")]
    [Tooltip("Target skala saat terkena hit (Squash/Stretch).")]
    [SerializeField] private Vector3 punchScale = new Vector3(1.3f, 0.75f, 1f);

    [Tooltip("Durasi transisi kembali ke ukuran semula.")]
    [SerializeField] private float recoveryDuration = 0.15f;

    [Tooltip("Kurva pergerakan pemulihan skala.")]
    [SerializeField] private AnimationCurve recoveryCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private Vector3 initialScale;
    private Coroutine scaleCoroutine;

    private void Awake()
    {
        initialScale = transform.localScale;
    }

    public void PlayScalePunch()
    {
        if (scaleCoroutine != null)
            StopCoroutine(scaleCoroutine);
        
        scaleCoroutine = StartCoroutine(ScalePunchRoutine());
    }

    private IEnumerator ScalePunchRoutine()
    {
        transform.localScale = punchScale;
        float elapsed = 0f;

        while (elapsed < recoveryDuration)
        {
            elapsed += Time.unscaledDeltaTime; // Tetap berjalan meski ada Hit Freeze
            float t = recoveryCurve.Evaluate(elapsed / recoveryDuration);
            transform.localScale = Vector3.Lerp(punchScale, initialScale, t);
            yield return null;
        }

        transform.localScale = initialScale;
        scaleCoroutine = null;
    }

    private void OnDisable()
    {
        if (scaleCoroutine != null)
        {
            StopCoroutine(scaleCoroutine);
            scaleCoroutine = null;
        }
        transform.localScale = initialScale;
    }
}
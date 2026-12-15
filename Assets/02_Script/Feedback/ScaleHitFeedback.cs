using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class ScaleHitFeedback : MonoBehaviour
{
    [Header("Scale Punch Settings")]
    [SerializeField] private Vector3 punchScale = new Vector3(1.28f, 0.75f, 1f);
    [SerializeField] private float recoveryDuration = 0.14f;
    [SerializeField] private AnimationCurve recoveryCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("Juice Overshoot")]
    [SerializeField] private bool useOvershoot = true;
    [Range(0f, 0.3f)]
    [SerializeField] private float overshootAmount = 0.06f;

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
        float dur = Mathf.Max(0.01f, recoveryDuration);

        // Menggunakan Time.deltaTime agar pose squash tertahan selama Hit Freeze
        while (elapsed < dur)
        {
            elapsed += Time.deltaTime;
            float p = Mathf.Clamp01(elapsed / dur);
            float t = recoveryCurve != null ? recoveryCurve.Evaluate(p) : p;

            Vector3 target = initialScale;
            if (useOvershoot)
            {
                float overshoot = Mathf.Sin(p * Mathf.PI) * overshootAmount;
                target = new Vector3(
                    initialScale.x * (1f - overshoot * 0.5f),
                    initialScale.y * (1f + overshoot),
                    initialScale.z
                );
            }

            transform.localScale = Vector3.LerpUnclamped(punchScale, target, t);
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
using System;
using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class KnockbackFeedback : MonoBehaviour
{
    [Header("Slam Impact Forces")]
    [SerializeField] private float horizontalForce = 10f;
    [SerializeField] private float verticalForce = 2.5f;

    [Header("Durations")]
    [Tooltip("Durasi hentakan awal.")]
    [SerializeField] private float knockbackDuration = 0.10f;

    [Tooltip("Durasi jeda sebelum kontrol normal pulih sepenuhnya.")]
    [SerializeField] private float recoveryDuration = 0.10f;

    [Header("Feel")]
    [Range(0f, 1f)]
    [SerializeField] private float horizontalDampenOnRecover = 0.15f;

    private Rigidbody2D rb;
    private Coroutine knockbackCoroutine;

    public bool IsInKnockback { get; private set; }

    private Vector2 Velocity
    {
#if UNITY_6000_0_OR_NEWER
        get => rb != null ? rb.linearVelocity : Vector2.zero;
        set { if (rb != null) rb.linearVelocity = value; }
#else
        get => rb != null ? rb.velocity : Vector2.zero;
        set { if (rb != null) rb.velocity = value; }
#endif
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
            rb = GetComponentInChildren<Rigidbody2D>();
    }

    public void ApplyKnockback(Vector2 damageSourcePosition, Action onStart = null, Action onEnd = null)
    {
        if (rb == null) return;

        if (knockbackCoroutine != null)
            StopCoroutine(knockbackCoroutine);

        knockbackCoroutine = StartCoroutine(KnockbackRoutine(damageSourcePosition, onStart, onEnd));
    }

    private IEnumerator KnockbackRoutine(Vector2 damageSourcePosition, Action onStart, Action onEnd)
    {
        IsInKnockback = true;
        onStart?.Invoke();

        // Tentukan arah menjauh secara horizontal
        Vector2 myPos = rb != null ? rb.position : (Vector2)transform.position;
        float dirX = Mathf.Sign(myPos.x - damageSourcePosition.x);
        if (Mathf.Abs(dirX) < 0.01f) dirX = 1f;

        // Slam Impact Velocity (snappy, mostly horizontal for 2D side-view feel)
        Velocity = new Vector2(dirX * horizontalForce, verticalForce);

        yield return new WaitForSeconds(knockbackDuration);

        // Perlambat horizontal velocity untuk transisi ke recovery (biar "stick" sebentar)
        Velocity = new Vector2(Velocity.x * horizontalDampenOnRecover, Velocity.y);

        yield return new WaitForSeconds(recoveryDuration);

        IsInKnockback = false;
        onEnd?.Invoke();
        knockbackCoroutine = null;
    }

    private void OnDisable()
    {
        if (knockbackCoroutine != null)
        {
            StopCoroutine(knockbackCoroutine);
            knockbackCoroutine = null;
        }
        IsInKnockback = false;
    }
}

using System;
using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class EnemySpawnArrival : MonoBehaviour
{
    [Header("Trajectory Settings")]
    [SerializeField] private float flightDuration = 0.65f;
    [SerializeField] private float arcHeight = 3.5f;

    [Header("Landing Impact & Slide")]
    [SerializeField] private Vector3 landingSquash = new Vector3(1.35f, 0.65f, 1f);
    [SerializeField] private float squashDuration = 0.12f;
    [SerializeField] private float slideDistance = 0.8f;
    [SerializeField] private float slideDuration = 0.15f;

    private EnemyMovement movement;
    private EnemyCombat combat;
    private EnemyEntity entity;
    private Rigidbody2D rb;
    private Collider2D[] colliders;
    private SpriteRenderer spriteRenderer;
    private Transform visualTransform;
    private Vector3 initialScale = Vector3.one;
    private Color originalColor = Color.white;
    private Coroutine arrivalCoroutine;

    private void Awake()
    {
        movement = GetComponent<EnemyMovement>();
        combat = GetComponent<EnemyCombat>();
        entity = GetComponent<EnemyEntity>();
        rb = GetComponentInChildren<Rigidbody2D>();
        colliders = GetComponentsInChildren<Collider2D>(true);
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (spriteRenderer != null)
        {
            visualTransform = spriteRenderer.transform;
            initialScale = visualTransform.localScale;
            originalColor = spriteRenderer.color;
        }
    }

    public void PlayArrival(Vector2 spawnPos, Vector2 targetLandPos, Action onArrivalComplete = null)
    {
        if (arrivalCoroutine != null)
        {
            StopCoroutine(arrivalCoroutine);
        }

        arrivalCoroutine = StartCoroutine(ArrivalRoutine(spawnPos, targetLandPos, onArrivalComplete));
    }

    private IEnumerator ArrivalRoutine(Vector2 startPos, Vector2 targetPos, Action onComplete)
    {
        // 1. Kunci kendali AI selama animasi melompat (tanpa disable component agar warna/state tidak rusak)
        if (movement != null)
        {
            movement.BeginArrival();
            movement.CanMove = false;
        }

        SetCollidersEnabled(false);

        if (rb != null)
        {
            rb.simulated = false;
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = Vector2.zero;
#else
            rb.velocity = Vector2.zero;
#endif
            rb.position = startPos;
        }

        transform.position = startPos;

        // 2. Parabolic Arc Flight
        float elapsed = 0f;
        while (elapsed < flightDuration)
        {
            if (entity != null && entity.IsDead) yield break;

            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / flightDuration);

            // Interpolasi horizontal & vertikal dengan tinggi lengkungan (parabola)
            Vector2 currentPos = Vector2.Lerp(startPos, targetPos, t);
            float arcOffset = 4f * arcHeight * t * (1f - t);
            currentPos.y += arcOffset;

            if (rb != null) rb.position = currentPos;
            else transform.position = currentPos;

            yield return null;
        }

        if (rb != null) rb.position = targetPos;
        else transform.position = targetPos;

        // 3. Mendarat: Squash Effect
        if (visualTransform != null) visualTransform.localScale = landingSquash;

        elapsed = 0f;
        while (elapsed < squashDuration)
        {
            if (entity != null && entity.IsDead) yield break;

            elapsed += Time.deltaTime;
            float t = elapsed / squashDuration;
            if (visualTransform != null) visualTransform.localScale = Vector3.Lerp(landingSquash, initialScale, t);
            yield return null;
        }

        if (visualTransform != null) visualTransform.localScale = initialScale;

        // 4. Short Slide (Terpeleset sedikit searah lemparan)
        Vector2 slideDir = (targetPos - startPos);
        slideDir.y = 0f;
        slideDir = slideDir.sqrMagnitude > 0.0001f ? slideDir.normalized : Vector2.right * (movement != null ? movement.FacingDirection : 1);
        Vector2 slideEndPos = targetPos + new Vector2(slideDir.x * slideDistance, 0f);

        elapsed = 0f;
        while (elapsed < slideDuration)
        {
            if (entity != null && entity.IsDead) yield break;

            elapsed += Time.deltaTime;
            float t = elapsed / slideDuration;
            Vector2 slidePos = Vector2.Lerp(targetPos, slideEndPos, Mathf.Sin(t * Mathf.PI * 0.5f));

            if (rb != null) rb.position = slidePos;
            else transform.position = slidePos;

            yield return null;
        }

        // 5. Kedatangan selesai: Aktifkan fisika & AI
        if (rb != null)
        {
            rb.position = slideEndPos;
            rb.simulated = true;
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = Vector2.zero;
#else
            rb.velocity = Vector2.zero;
#endif
        }

        transform.position = slideEndPos;
        SetCollidersEnabled(true);

        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }

        if (visualTransform != null)
        {
            visualTransform.localScale = initialScale;
        }

        if (movement != null)
        {
            movement.EndArrival();
            movement.CanMove = true;
        }

        if (combat != null && !combat.enabled)
        {
            combat.enabled = true;
        }

        arrivalCoroutine = null;
        onComplete?.Invoke();
    }

    private void SetCollidersEnabled(bool enabled)
    {
        if (colliders == null) return;
        for (int i = 0; i < colliders.Length; i++)
        {
            if (colliders[i] != null) colliders[i].enabled = enabled;
        }
    }

    private void OnDisable()
    {
        if (arrivalCoroutine != null)
        {
            StopCoroutine(arrivalCoroutine);
            arrivalCoroutine = null;
        }
    }
}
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
    private Rigidbody2D rb;
    private Transform visualTransform;
    private Vector3 initialScale = Vector3.one;

    private void Awake()
    {
        movement = GetComponent<EnemyMovement>();
        combat = GetComponent<EnemyCombat>();
        rb = GetComponentInChildren<Rigidbody2D>();
        SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
        if (sr != null)
        {
            visualTransform = sr.transform;
            initialScale = visualTransform.localScale;
        }
    }

    public void PlayArrival(Vector2 spawnPos, Vector2 targetLandPos, Action onArrivalComplete = null)
    {
        StartCoroutine(ArrivalRoutine(spawnPos, targetLandPos, onArrivalComplete));
    }

    private IEnumerator ArrivalRoutine(Vector2 startPos, Vector2 targetPos, Action onComplete)
    {
        // 1. Kunci kendali AI selama animasi melompat
        if (movement != null) movement.enabled = false;
        if (combat != null) combat.enabled = false;
        if (rb != null) rb.simulated = false;

        transform.position = startPos;
        if (rb != null) rb.transform.position = startPos;

        // 2. Parabolic Arc Flight
        float elapsed = 0f;
        while (elapsed < flightDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / flightDuration);

            // Interpolasi horizontal & vertikal dengan tinggi lengkungan (parabola)
            Vector2 currentPos = Vector2.Lerp(startPos, targetPos, t);
            float arcOffset = 4f * arcHeight * t * (1f - t);
            currentPos.y += arcOffset;

            if (rb != null) rb.transform.position = currentPos;
            else transform.position = currentPos;

            yield return null;
        }

        if (rb != null) rb.transform.position = targetPos;
        else transform.position = targetPos;

        // 3. Mendarat: Squash Effect
        if (visualTransform != null) visualTransform.localScale = landingSquash;

        elapsed = 0f;
        while (elapsed < squashDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / squashDuration;
            if (visualTransform != null) visualTransform.localScale = Vector3.Lerp(landingSquash, initialScale, t);
            yield return null;
        }
        if (visualTransform != null) visualTransform.localScale = initialScale;

        // 4. Short Slide (Terpeleset sedikit searah lemparan)
        Vector2 slideDir = (targetPos - startPos).normalized;
        Vector2 slideEndPos = targetPos + new Vector2(slideDir.x * slideDistance, 0f);

        elapsed = 0f;
        while (elapsed < slideDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / slideDuration;
            Vector2 slidePos = Vector2.Lerp(targetPos, slideEndPos, Mathf.Sin(t * Mathf.PI * 0.5f));

            if (rb != null) rb.transform.position = slidePos;
            else transform.position = slidePos;

            yield return null;
        }

        // 5. Kedatangan selesai: Aktifkan fisika & AI
        if (rb != null)
        {
            rb.simulated = true;
            rb.transform.position = slideEndPos;
        }
        transform.position = slideEndPos;

        if (movement != null) movement.enabled = true;
        if (combat != null) combat.enabled = true;

        onComplete?.Invoke();
    }
}
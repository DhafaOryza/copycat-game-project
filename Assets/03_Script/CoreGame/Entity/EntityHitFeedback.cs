using System.Collections;
using UnityEngine;

public class EntityHitFeedback : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BaseEntity entity;
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Flicker Settings")]
    [SerializeField] private Color flickerColor = new Color(1f, 0.3f, 0.3f, 1f);
    [SerializeField] private float duration = 0.12f;

    private Color originalColor = Color.white;
    private Coroutine flickerCoroutine;

    private void Awake()
    {
        if (entity == null) entity = GetComponent<BaseEntity>();
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    private void OnEnable()
    {
        if (entity != null)
        {
            entity.OnDamageTaken += HandleDamageTaken;
        }
    }

    private void OnDisable()
    {
        if (entity != null)
        {
            entity.OnDamageTaken -= HandleDamageTaken;
        }

        // Kembalikan warna jika dinonaktifkan di tengah efek
        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }
    }

    private void HandleDamageTaken(float damage)
    {
        if (spriteRenderer == null || !gameObject.activeInHierarchy) return;

        if (flickerCoroutine != null)
        {
            StopCoroutine(flickerCoroutine);
        }

        flickerCoroutine = StartCoroutine(FlickerRoutine());
    }

    private IEnumerator FlickerRoutine()
    {
        spriteRenderer.color = flickerColor;
        yield return new WaitForSeconds(duration);

        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }

        flickerCoroutine = null;
    }
}
using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class FlashHit : MonoBehaviour
{
    [Header("Flash Settings")]
    [SerializeField] private Color flashColor = Color.white;
    [SerializeField] private float flashDuration = 0.08f;
    [Range(0f, 1f)]
    [SerializeField] private float blend = 1f;

    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private Coroutine flashCoroutine;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    public void PlayFlash()
    {
        if (spriteRenderer == null) return;

        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
        }
        flashCoroutine = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        // snap to hit color then ease back (feels snappier than flat hold)
        Color hitColor = Color.Lerp(originalColor, flashColor, blend);
        spriteRenderer.color = hitColor;

        float elapsed = 0f;
        float dur = Mathf.Max(0.01f, flashDuration);
        while (elapsed < dur)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / dur);
            // quick fade out
            spriteRenderer.color = Color.Lerp(hitColor, originalColor, t * t);
            yield return null;
        }

        spriteRenderer.color = originalColor;
        flashCoroutine = null;
    }

    public void SetOriginalColor(Color color)
    {
        originalColor = color;
        if (flashCoroutine == null && spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }
    }

    private void OnDisable()
    {
        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
            flashCoroutine = null;
        }
        if (spriteRenderer != null)
        {
            spriteRenderer.color = originalColor;
        }
    }
}

using System;
using System.Collections;
using UnityEngine;

public class ProjectileView : MonoBehaviour
{
    [SerializeField] private float travelDuration = 0.25f;
    [SerializeField] private float arcHeight = 0.5f; // Memberikan sedikit lengkungan seperti lemparan batu

    public void Launch(Vector3 startWorldPos, Vector3 targetWorldPos, Action onHitCallback)
    {
        StartCoroutine(TravelRoutine(startWorldPos, targetWorldPos, onHitCallback));
    }

    private IEnumerator TravelRoutine(Vector3 start, Vector3 target, Action onHitCallback)
    {
        transform.position = start;
        float elapsed = 0f;

        while (elapsed < travelDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / travelDuration);

            // Interpolasi linier X & Y
            Vector3 currentPos = Vector3.Lerp(start, target, t);

            // Tambahkan lengkungan parabola (arc lemparan)
            float arc = Mathf.Sin(t * Mathf.PI) * arcHeight;
            currentPos.y += arc;

            transform.position = currentPos;
            yield return null;
        }

        transform.position = target;
        onHitCallback?.Invoke();
        Destroy(gameObject);
    }
}
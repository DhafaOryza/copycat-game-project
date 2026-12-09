using UnityEngine;

namespace LandSword.CoreGame.Player
{
    /// <summary>
    /// Controls the visual representation of a bullet tracer using a LineRenderer, fading out over time.
    /// </summary>
    [RequireComponent(typeof(LineRenderer))]
    public class BulletTracer : MonoBehaviour
    {
        [SerializeField] private float _fadeSpeed = 5f;
        [SerializeField] private float _maxLifetime = 0.1f;

        private LineRenderer _lineRenderer;
        private float _timer;
        private Color _startColor;

        /// <summary>
        /// Caches the LineRenderer component and its initial color.
        /// </summary>
        private void Awake()
        {
            _lineRenderer = GetComponent<LineRenderer>();
            _startColor = _lineRenderer.startColor;
        }

        /// <summary>
        /// Sets the start and end positions of the tracer line.
        /// </summary>
        /// <param name="startPosition">The origin point of the shot.</param>
        /// <param name="endPosition">The hit point or max distance point.</param>
        public void Setup(Vector3 startPosition, Vector3 endPosition)
        {
            _lineRenderer.SetPosition(0, startPosition);
            _lineRenderer.SetPosition(1, endPosition);
        }

        /// <summary>
        /// Fades the line out over time and destroys the object when finished.
        /// </summary>
        private void Update()
        {
            _timer += Time.deltaTime;

            // Fade alpha
            float alpha = Mathf.Lerp(_startColor.a, 0f, _timer / _maxLifetime * _fadeSpeed);
            _lineRenderer.startColor = new Color(_startColor.r, _startColor.g, _startColor.b, alpha);
            _lineRenderer.endColor = new Color(_startColor.r, _startColor.g, _startColor.b, alpha);

            if (_timer >= _maxLifetime)
            {
                Destroy(gameObject);
            }
        }
    }
}
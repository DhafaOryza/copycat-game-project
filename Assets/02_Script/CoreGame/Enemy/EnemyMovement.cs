using UnityEngine;

[DisallowMultipleComponent]
public class EnemyMovement : MonoBehaviour
{
    [Header("Child References (From Visual)")]
    [Tooltip("Referensi Rigidbody2D pada child Visual.")]
    [SerializeField] private Rigidbody2D rb;

    [Tooltip("Referensi SpriteRenderer pada child Visual.")]
    [SerializeField] private SpriteRenderer visualRenderer;

    [Header("Layer-Based Target Detection")]
    [Tooltip("Layer target yang akan dideteksi (misal: Player Layer).")]
    [SerializeField] private LayerMask targetLayer;

    [Tooltip("Jarak deteksi maksimal untuk mencari target.")]
    [SerializeField] private float detectionRange = 12f;

    [Tooltip("Jarak berhenti saat mendekati target (selaras dengan Attack Range).")]
    [SerializeField] private float stopDistance = 1.6f;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 4.5f;

    // Target tracking
    private Transform currentTarget;

    // Properti publik untuk dibaca oleh EnemyCombat
    public bool HasTarget => currentTarget != null;
    public float DistanceToTarget { get; private set; } = Mathf.Infinity;
    public int FacingDirection { get; private set; } = 1; // 1 = Kanan, -1 = Kiri
    public bool CanMove { get; set; } = true;
    public SpriteRenderer VisualRenderer => visualRenderer;
    public Transform CurrentTarget => currentTarget;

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
        if (rb == null) rb = GetComponentInChildren<Rigidbody2D>();
        if (visualRenderer == null) visualRenderer = GetComponentInChildren<SpriteRenderer>();

        if (rb != null)
        {
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }
        else
        {
            Debug.LogError("[EnemyMovement] Rigidbody2D tidak ditemukan pada child Visual!", this);
        }
    }

    private void Update()
    {
        Vector2 currentPos = rb != null ? rb.position : (Vector2)transform.position;

        DetectTarget(currentPos);
        if (HasTarget)
        {
            DistanceToTarget = Vector2.Distance(currentPos, currentTarget.position);
            if (DistanceToTarget > detectionRange * 1.2f)
            {
                currentTarget = null;
                DistanceToTarget = Mathf.Infinity;
                return;
            }

            float directionX = currentTarget.position.x - currentPos.x;
            if (Mathf.Abs(directionX) > 0.05f)
            {
                UpdateFacingDirection(directionX > 0 ? 1 : -1);
            }
        }
        else
        {
            DistanceToTarget = Mathf.Infinity;
        }
    }

    private void FixedUpdate()
    {
        if (rb == null) return;

        Vector2 currentPos = rb.position;
        if (CanMove && HasTarget && DistanceToTarget > stopDistance)
        {
            float directionX = (currentTarget.position.x > currentPos.x) ? 1f : -1f;
            Velocity = new Vector2(directionX * moveSpeed, Velocity.y);
        }
        else
        {
            Velocity = new Vector2(0f, Velocity.y);
        }
    }

    private void DetectTarget(Vector2 currentPos)
    {
        // Query fisika mendeteksi collider yang berada di targetLayer
        Collider2D hit = Physics2D.OverlapCircle(currentPos, detectionRange, targetLayer);

        if (hit != null)
            currentTarget = hit.transform;
    }

    public void StopImmediately()
    {
        if (rb != null)
        {
            Velocity = new Vector2(0f, Velocity.y);
        }
    }

    public void UpdateFacingDirection(int direction)
    {
        FacingDirection = direction;
        if (visualRenderer != null)
        {
            visualRenderer.flipX = (FacingDirection == -1);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 center = rb != null ? rb.transform.position : transform.position;

        // Deteksi (Kuning)
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(center, detectionRange);

        // Berhenti / Attack Distance (Merah)
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(center, stopDistance);
    }
}
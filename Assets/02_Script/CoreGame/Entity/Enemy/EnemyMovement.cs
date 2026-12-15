using UnityEngine;

[DisallowMultipleComponent]
public class EnemyMovement : MonoBehaviour
{
    [Header("Child References (From Visual)")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private SpriteRenderer visualRenderer;

    [Header("Layer-Based Target Detection")]
    [Tooltip("Layer target yang akan dideteksi jika target belum disuntikkan secara langsung.")]
    [SerializeField] private LayerMask targetLayer;
    [SerializeField] private float detectionRange = 14f;
    [SerializeField] private float stopDistance = 1.6f;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 4.5f;

    private Transform currentTarget;

    public bool HasTarget => currentTarget != null;
    public float DistanceToTarget { get; private set; } = Mathf.Infinity;
    public int FacingDirection { get; private set; } = 1;
    public bool CanMove { get; set; } = true;
    public SpriteRenderer VisualRenderer => visualRenderer;
    public Transform CurrentTarget => currentTarget;
    public Rigidbody2D BodyRb => rb;
    public Vector2 BodyPosition => rb != null ? rb.position : (Vector2)transform.position;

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
    }

    /// <summary>
    /// Dipanggil oleh WaveManager / Spawner saat Enemy di-instantiate.
    /// Menghapus kebutuhan pencarian via Tag.
    /// </summary>
    public void SetTarget(Transform target)
    {
        currentTarget = target;
    }

    private void Update()
    {
        Vector2 currentPos = BodyPosition;

        // Jika target belum diset oleh spawner, cari menggunakan Physics2D LayerMask
        if (currentTarget == null && targetLayer.value != 0)
        {
            DetectTargetByLayer(currentPos);
        }

        if (HasTarget)
        {
            DistanceToTarget = Vector2.Distance(currentPos, currentTarget.position);

            // Perbarui arah hadap menghadap target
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

        Vector2 currentPos = BodyPosition;

        // Bergerak hanya jika diizinkan, memiliki target, dan belum masuk stopDistance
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

    private void DetectTargetByLayer(Vector2 currentPos)
    {
        Collider2D hit = Physics2D.OverlapCircle(currentPos, detectionRange, targetLayer);
        if (hit != null)
        {
            currentTarget = hit.transform;
        }
    }

    public void StopImmediately()
    {
        if (rb != null) Velocity = new Vector2(0f, Velocity.y);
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
        Vector3 center = rb != null ? (Vector3)rb.position : transform.position;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(center, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(center, stopDistance);
    }
}
using UnityEngine;
using _02_Script.CoreGame.Player;

[DisallowMultipleComponent]
public class EnemyMovement : MonoBehaviour
{
    [Header("Child References (From Visual)")]
    [Tooltip("Referensi Rigidbody2D pada child Visual.")]
    [SerializeField] private Rigidbody2D rb;

    [Tooltip("Referensi SpriteRenderer pada child Visual.")]
    [SerializeField] private SpriteRenderer visualRenderer;

    [Header("Targeting & Ranges")]
    [Tooltip("Target Player. Jika kosong, akan otomatis dicari via Tag 'Player' atau PlayerMovement.")]
    [SerializeField] private Transform targetPlayer;

    [Tooltip("Jarak deteksi maksimal untuk mulai mengejar Player.")]
    [SerializeField] private float detectionRange = 12f;

    [Tooltip("Jarak berhenti saat mendekati Player (harus selaras dengan Attack Range).")]
    [SerializeField] private float stopDistance = 1.6f;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 4.5f;

    public bool IsPlayerDetected { get; private set; }
    public float DistanceToPlayer { get; private set; } = Mathf.Infinity;
    public int FacingDirection { get; private set; } = 1; // 1 = Kanan, -1 = Kiri
    public bool CanMove { get; set; } = true;
    public SpriteRenderer VisualRenderer => visualRenderer;
    public Transform TargetPlayer => targetPlayer;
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
        // Ambil referensi dari child Visual jika belum di-assign di Inspector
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

    private void Start()
    {
        // Cari target Player jika field di Inspector kosong
        if (targetPlayer == null)
        {
            // 1. Cari via Tag "Player"
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                targetPlayer = playerObj.transform;
            }
            else
            {
                // 2. Fallback: Cari via komponen PlayerMovement dari namespace Anda
                PlayerMovement playerComp = FindAnyObjectByType<PlayerMovement>();
                if (playerComp != null)
                {
                    targetPlayer = playerComp.transform;
                }
            }
        }
    }

    private void Update()
    {
        if (targetPlayer == null) return;

        // Hitung jarak ke Player berdasarkan posisi child Visual
        Vector2 currentPos = rb != null ? rb.position : (Vector2)transform.position;
        DistanceToPlayer = Vector2.Distance(currentPos, targetPlayer.position);
        IsPlayerDetected = DistanceToPlayer <= detectionRange;

        // Perbarui arah hadap menghadap posisi Player
        if (IsPlayerDetected)
        {
            float directionX = targetPlayer.position.x - currentPos.x;
            if (Mathf.Abs(directionX) > 0.05f)
            {
                UpdateFacingDirection(directionX > 0 ? 1 : -1);
            }
        }
    }

    private void FixedUpdate()
    {
        if (rb == null || targetPlayer == null) return;

        Vector2 currentPos = rb.position;

        // Hanya bergerak jika CanMove = true, terdeteksi, dan belum masuk stopDistance
        if (CanMove && IsPlayerDetected && DistanceToPlayer > stopDistance)
        {
            float directionX = (targetPlayer.position.x > currentPos.x) ? 1f : -1f;
            Velocity = new Vector2(directionX * moveSpeed, Velocity.y);
        }
        else
        {
            // Hentikan pergerakan horizontal
            Velocity = new Vector2(0f, Velocity.y);
        }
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

        // Kuning: Detection Range
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(center, detectionRange);

        // Merah: Stop / Attack Distance
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(center, stopDistance);
    }
}
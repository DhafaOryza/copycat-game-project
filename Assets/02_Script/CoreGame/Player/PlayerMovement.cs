using UnityEngine;

namespace BladeSight.Player
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    [DisallowMultipleComponent]
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Movement Parameters")]
        [Tooltip("Kecepatan jalan normal.")]
        [SerializeField] private float moveSpeed = 8.5f;

        [Tooltip("Kekuatan lompatan.")]
        [SerializeField] private float jumpForce = 13.5f;

        [Range(0f, 1f)]
        [Tooltip("Pengali kontrol horizontal saat berada di udara.")]
        [SerializeField] private float airControlRate = 0.75f;

        [Header("Ground Detection")]
        [SerializeField] private Transform groundCheckPoint;
        [SerializeField] private float groundCheckRadius = 0.2f;
        [SerializeField] private LayerMask groundLayer;

        [Header("Visual Reference")]
        [Tooltip("Opsional: SpriteRenderer yang akan di-flip. Jika kosong, akan otomatis dicari di GameObject.")]
        [SerializeField] private SpriteRenderer visualRenderer;

        private Rigidbody2D rb;

        // Properti status
        public bool IsGrounded { get; private set; }
        public int FacingDirection { get; private set; } = 1; // 1 = Kanan, -1 = Kiri
        public Vector2 CurrentVelocity => Velocity;

        // Kompatibilitas API Rigidbody2D untuk Unity 6 ke atas & versi sebelumnya
        private Vector2 Velocity
        {
#if UNITY_6000_0_OR_NEWER
            get => rb.linearVelocity;
            set => rb.linearVelocity = value;
#else
            get => rb.velocity;
            set => rb.velocity = value;
#endif
        }

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();

            if (visualRenderer == null)
            {
                visualRenderer = GetComponentInChildren<SpriteRenderer>();
            }

            // Pastikan Rigidbody tidak dapat berotasi karena fisika
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }

        private void FixedUpdate()
        {
            CheckGround();
        }

        private void CheckGround()
        {
            if (groundCheckPoint != null)
            {
                IsGrounded = Physics2D.OverlapCircle(groundCheckPoint.position, groundCheckRadius, groundLayer);
            }
            else
            {
                // Fallback jika transform groundCheckPoint lupa di-assign di Inspector
                Vector2 origin = (Vector2)transform.position + Vector2.down * 0.9f;
                IsGrounded = Physics2D.OverlapCircle(origin, groundCheckRadius, groundLayer);
            }
        }

        /// <summary>
        /// Menggerakkan karakter secara horizontal dengan memperhitungkan kondisi ground/udara.
        /// </summary>
        public void Move(float horizontalInput)
        {
            float targetSpeed = horizontalInput * moveSpeed;

            if (!IsGrounded)
            {
                targetSpeed *= airControlRate;
            }

            Velocity = new Vector2(targetSpeed, Velocity.y);

            // Perbarui arah hadap jika ada input gerak yang jelas
            if (Mathf.Abs(horizontalInput) > 0.05f)
            {
                UpdateFacingDirection(horizontalInput > 0 ? 1 : -1);
            }
        }

        /// <summary>
        /// Melakukan lompatan fisik jika karakter berada di tanah.
        /// </summary>
        public bool Jump()
        {
            if (!IsGrounded) return false;

            Velocity = new Vector2(Velocity.x, jumpForce);
            return true;
        }

        /// <summary>
        /// Menghentikan kecepatan horizontal secara instan tanpa memengaruhi kecepatan vertikal (jatuh/naik).
        /// </summary>
        public void StopHorizontalMovement()
        {
            Velocity = new Vector2(0f, Velocity.y);
        }

        /// <summary>
        /// Mengatur kecepatan fisik langsung (misal untuk burst kecepatan Dash/Dodge).
        /// </summary>
        public void SetVelocity(Vector2 newVelocity)
        {
            Velocity = newVelocity;
        }

        /// <summary>
        /// Mengubah orientasi visual berdasarkan arah hadap.
        /// </summary>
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
            // Visual debugging untuk posisi Ground Check di Editor
            Gizmos.color = IsGrounded ? Color.green : Color.red;
            Vector3 checkPos = groundCheckPoint != null ? groundCheckPoint.position : transform.position + Vector3.down * 0.9f;
            Gizmos.DrawWireSphere(checkPos, groundCheckRadius);
        }
    }
}
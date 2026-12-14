using UnityEngine;

namespace _02_Script.CoreGame.Entity.Player
{
    [DisallowMultipleComponent]
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Child References (From Visual)")]
        [SerializeField] private Rigidbody2D rb;
        [SerializeField] private Collider2D playerCollider;
        [SerializeField] private SpriteRenderer visualRenderer;
        [SerializeField] private Transform groundCheckPoint;

        [Header("Movement Parameters")]
        [SerializeField] private float moveSpeed = 8.5f;
        [SerializeField] private float jumpForce = 13.5f;

        [Range(0f, 1f)]
        [SerializeField] private float airControlRate = 0.75f;

        [Header("Ground Detection")]
        [SerializeField] private float groundCheckRadius = 0.2f;
        [SerializeField] private LayerMask groundLayer;

        // Properti publik
        public bool IsGrounded { get; private set; }
        public int FacingDirection { get; private set; } = 1;
        public bool CanMove { get; set; } = true;
        public Vector2 CurrentVelocity => Velocity;
        public SpriteRenderer VisualRenderer => visualRenderer;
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
            if (playerCollider == null) playerCollider = GetComponentInChildren<Collider2D>();
            if (visualRenderer == null) visualRenderer = GetComponentInChildren<SpriteRenderer>();

            if (groundCheckPoint == null)
            {
                // Prefer searching under the body (rb) hierarchy; Graphic is a sibling in the new setup.
                Transform body = rb != null ? rb.transform : transform;
                Transform foundCheck = body.Find("GroundCheck");
                if (foundCheck == null && visualRenderer != null)
                    foundCheck = visualRenderer.transform.Find("GroundCheck");
                if (foundCheck != null) groundCheckPoint = foundCheck;
            }

            if (rb != null)
            {
                rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            }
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
            else if (rb != null)
            {
                Vector2 origin = rb.position + Vector2.down * 0.9f;
                IsGrounded = Physics2D.OverlapCircle(origin, groundCheckRadius, groundLayer);
            }
        }

        public void Move(float horizontalInput)
        {
            if (!CanMove || rb == null) return;

            float targetSpeed = horizontalInput * moveSpeed;
            if (!IsGrounded) targetSpeed *= airControlRate;

            Velocity = new Vector2(targetSpeed, Velocity.y);

            if (Mathf.Abs(horizontalInput) > 0.05f)
            {
                UpdateFacingDirection(horizontalInput > 0 ? 1 : -1);
            }
        }

        public bool Jump()
        {
            if (!CanMove || !IsGrounded || rb == null) return false;

            Velocity = new Vector2(Velocity.x, jumpForce);
            return true;
        }

        public void StopHorizontalMovement()
        {
            if (rb != null)
            {
                Velocity = new Vector2(0f, Velocity.y);
            }
        }

        public void SetVelocity(Vector2 newVelocity)
        {
            if (rb != null)
            {
                Velocity = newVelocity;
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
            Gizmos.color = IsGrounded ? Color.green : Color.red;
            Vector3 checkPos = groundCheckPoint != null
                ? groundCheckPoint.position
                : (rb != null ? (Vector3)rb.position + Vector3.down * 0.9f : transform.position);
            Gizmos.DrawWireSphere(checkPos, groundCheckRadius);
        }
    }
}

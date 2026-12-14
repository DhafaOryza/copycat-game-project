using System.Collections;
using System.Collections.Generic;
using _02_Script.Enum.Player;
using UnityEngine;

namespace _02_Script.CoreGame.Entity.Player
{
    [RequireComponent(typeof(PlayerInput), typeof(PlayerMovement))]
    [DisallowMultipleComponent]
    public class PlayerActions : MonoBehaviour
    {
        [Header("Dodge / Dash Settings")]
        [SerializeField] private float dodgeSpeed = 17f;
        [SerializeField] private float dodgeDuration = 0.18f;
        [SerializeField] private float dodgeCooldown = 0.45f;

        [Header("Attack Durations")]
        [SerializeField] private float basicAttackDuration = 0.25f;
        [SerializeField] private float runAttackDuration = 0.3f;
        [SerializeField] private float airAttackDuration = 0.35f;

        [Header("Combat & Damage Settings")]
        [SerializeField] private LayerMask enemyLayer;
        [SerializeField] private float attackRadius = 1.3f;
        [SerializeField] private float attackOffsetDistance = 1.1f;
        [SerializeField] private float basicAttackDamage = 25f;
        [SerializeField] private float runAttackDamage = 35f;
        [SerializeField] private float airAttackDamage = 30f;

        [Header("Visual Feedback (Temporary Debug)")]
        [SerializeField] private bool useColorDebug = true;
        [SerializeField] private Color normalColor = Color.white;
        [SerializeField] private Color dodgeColor = Color.cyan;
        [SerializeField] private Color basicAttackColor = Color.yellow;
        [SerializeField] private Color runAttackColor = new Color(1f, 0.5f, 0f);
        [SerializeField] private Color airAttackColor = Color.red;

        private PlayerInput input;
        private PlayerMovement movement;

        public PlayerState CurrentState { get; private set; } = PlayerState.Idle;

        private bool isActionLocked = false;
        private float dodgeCooldownTimer = 0f;
        private Coroutine activeActionCoroutine = null;

        private void Awake()
        {
            input = GetComponent<PlayerInput>();
            movement = GetComponent<PlayerMovement>();
        }

        private void Start()
        {
            SetVisualColor(normalColor);
        }

        private void Update()
        {
            if (dodgeCooldownTimer > 0f)
            {
                dodgeCooldownTimer -= Time.deltaTime;
            }

            HandleActionTriggers();

            if (!isActionLocked)
            {
                HandleMovementAndJump();
                UpdateLocomotionState();
            }
        }

        private void HandleActionTriggers()
        {
            if (input.DodgePressed)
            {
                input.ConsumeDodge();
                if (!isActionLocked && dodgeCooldownTimer <= 0f)
                {
                    StartAction(ExecuteDodge());
                    return;
                }
            }

            if (input.AttackPressed)
            {
                input.ConsumeAttack();
                if (!isActionLocked)
                {
                    RouteAttack();
                    return;
                }
            }
        }

        private void RouteAttack()
        {
            if (!movement.IsGrounded)
            {
                StartAction(ExecuteAirAttack());
            }
            else if (Mathf.Abs(input.HorizontalInput) > 0.1f)
            {
                StartAction(ExecuteRunAttack());
            }
            else
            {
                StartAction(ExecuteBasicAttack());
            }
        }

        private void HandleMovementAndJump()
        {
            if (input.JumpPressed)
            {
                input.ConsumeJump();
                movement.Jump();
            }

            movement.Move(input.HorizontalInput);
        }

        private void UpdateLocomotionState()
        {
            if (movement.IsGrounded)
            {
                CurrentState = Mathf.Abs(movement.CurrentVelocity.x) > 0.1f 
                    ? PlayerState.Running 
                    : PlayerState.Idle;
            }
            else
            {
                CurrentState = movement.CurrentVelocity.y > 0.05f 
                    ? PlayerState.Jumping 
                    : PlayerState.Falling;
            }
        }

        #region Attack Implementations

        private IEnumerator ExecuteBasicAttack()
        {
            isActionLocked = true;
            CurrentState = PlayerState.BasicAttack;
            SetVisualColor(basicAttackColor);

            movement.StopHorizontalMovement();
            PerformHitCheck(basicAttackDamage);

            yield return new WaitForSeconds(basicAttackDuration);
            FinishAction();
        }

        private IEnumerator ExecuteRunAttack()
        {
            isActionLocked = true;
            CurrentState = PlayerState.RunAttack;
            SetVisualColor(runAttackColor);

            Vector2 forwardPush = new Vector2(movement.FacingDirection * (dodgeSpeed * 0.4f), movement.CurrentVelocity.y);
            movement.SetVelocity(forwardPush);

            PerformHitCheck(runAttackDamage);

            yield return new WaitForSeconds(runAttackDuration);
            movement.StopHorizontalMovement();
            FinishAction();
        }

        private IEnumerator ExecuteAirAttack()
        {
            isActionLocked = true;
            CurrentState = PlayerState.AirAttack;
            SetVisualColor(airAttackColor);

            movement.SetVelocity(new Vector2(movement.CurrentVelocity.x * 0.5f, Mathf.Max(movement.CurrentVelocity.y, -2f)));

            PerformHitCheck(airAttackDamage);

            yield return new WaitForSeconds(airAttackDuration);
            FinishAction();
        }

        private void PerformHitCheck(float damage)
        {
            // Menggunakan BodyPosition aktual dari movement
            Vector2 bodyPos = movement.BodyPosition;
            Vector2 attackOrigin = bodyPos + Vector2.right * (movement.FacingDirection * attackOffsetDistance);

            Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackOrigin, attackRadius, enemyLayer);
            HashSet<BaseEntity> uniqueEntities = new HashSet<BaseEntity>();

            foreach (var col in hitEnemies)
            {
                BaseEntity entity = col.GetComponentInParent<BaseEntity>();
                if (entity != null && !uniqueEntities.Contains(entity))
                {
                    uniqueEntities.Add(entity);

                    // Kirim BodyPosition sebagai sumber damage
                    entity.TakeDamage(damage, bodyPos);

                    // Camera focus mengarah tepat ke BodyPosition musuh
                    if (CombatFeedbackManager.Instance != null)
                    {
                        CombatFeedbackManager.Instance.PlayHitFeedback(entity);
                    }
                }
            }
        }

        #endregion

        #region Dodge & Helpers

        private IEnumerator ExecuteDodge()
        {
            isActionLocked = true;
            CurrentState = PlayerState.Dodging;
            dodgeCooldownTimer = dodgeCooldown;
            SetVisualColor(dodgeColor);

            Vector2 dodgeVelocity = new Vector2(movement.FacingDirection * dodgeSpeed, 0f);
            movement.SetVelocity(dodgeVelocity);

            yield return new WaitForSeconds(dodgeDuration);

            movement.StopHorizontalMovement();
            FinishAction();
        }

        private void StartAction(IEnumerator actionRoutine)
        {
            if (activeActionCoroutine != null) StopCoroutine(activeActionCoroutine);
            activeActionCoroutine = StartCoroutine(actionRoutine);
        }

        private void FinishAction()
        {
            isActionLocked = false;
            activeActionCoroutine = null;
            SetVisualColor(normalColor);
            UpdateLocomotionState();
        }

        private void SetVisualColor(Color color)
        {
            if (useColorDebug && movement != null && movement.VisualRenderer != null)
            {
                movement.VisualRenderer.color = color;
            }
        }

        private void OnDrawGizmosSelected()
        {
            int dir = movement != null ? movement.FacingDirection : 1;
            Vector2 origin = (movement != null ? movement.BodyPosition : (Vector2)transform.position) 
                             + Vector2.right * (dir * attackOffsetDistance);
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(origin, attackRadius);
        }

        #endregion
    }
}
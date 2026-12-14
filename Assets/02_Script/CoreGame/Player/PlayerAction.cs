using System.Collections;
using UnityEngine;
using _02_Script.Enum.Player;

namespace _02_Script.CoreGame.Player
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

        [Header("Visual Feedback (Temporary Debug)")]
        [SerializeField] private bool useColorDebug = true;
        [SerializeField] private Color normalColor = Color.white;
        [SerializeField] private Color dodgeColor = Color.cyan;
        [SerializeField] private Color basicAttackColor = Color.yellow;
        [SerializeField] private Color runAttackColor = new Color(1f, 0.5f, 0f); // Orange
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
            // Cooldown Timer
            if (dodgeCooldownTimer > 0f)
            {
                dodgeCooldownTimer -= Time.deltaTime;
            }

            // 1. Eksekusi Aksi (Dodge & Attack)
            HandleActionTriggers();

            // 2. Pergerakan Normal (hanya saat tidak terkunci aksi)
            if (!isActionLocked)
            {
                HandleMovementAndJump();
                UpdateLocomotionState();
            }
        }

        private void HandleActionTriggers()
        {
            // Trigger Dodge
            if (input.DodgePressed)
            {
                input.ConsumeDodge();
                if (!isActionLocked && dodgeCooldownTimer <= 0f)
                {
                    StartAction(ExecuteDodge());
                    return;
                }
            }

            // Trigger Attack (Attack Routing)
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
            // Prioritas 1: Udara -> Air Attack
            if (!movement.IsGrounded)
            {
                StartAction(ExecuteAirAttack());
            }
            // Prioritas 2: Tanah + Bergerak -> Run Attack
            else if (Mathf.Abs(input.HorizontalInput) > 0.1f)
            {
                StartAction(ExecuteRunAttack());
            }
            // Prioritas 3: Tanah + Diam -> Basic Attack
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

        #region Action Coroutines

        private IEnumerator ExecuteDodge()
        {
            isActionLocked = true;
            CurrentState = PlayerState.Dodging;
            dodgeCooldownTimer = dodgeCooldown;
            SetVisualColor(dodgeColor);

            Debug.Log("[PlayerAction] Dodge Executed");

            Vector2 dodgeVelocity = new Vector2(movement.FacingDirection * dodgeSpeed, 0f);
            movement.SetVelocity(dodgeVelocity);

            yield return new WaitForSeconds(dodgeDuration);

            movement.StopHorizontalMovement();
            FinishAction();
        }

        private IEnumerator ExecuteBasicAttack()
        {
            isActionLocked = true;
            CurrentState = PlayerState.BasicAttack;
            SetVisualColor(basicAttackColor);

            Debug.Log("[PlayerAction] Basic Attack Executed");

            movement.StopHorizontalMovement();

            yield return new WaitForSeconds(basicAttackDuration);

            FinishAction();
        }

        private IEnumerator ExecuteRunAttack()
        {
            isActionLocked = true;
            CurrentState = PlayerState.RunAttack;
            SetVisualColor(runAttackColor);

            Debug.Log("[PlayerAction] Run Attack Executed");

            Vector2 forwardPush = new Vector2(movement.FacingDirection * (dodgeSpeed * 0.4f), movement.CurrentVelocity.y);
            movement.SetVelocity(forwardPush);

            yield return new WaitForSeconds(runAttackDuration);

            movement.StopHorizontalMovement();
            FinishAction();
        }

        private IEnumerator ExecuteAirAttack()
        {
            isActionLocked = true;
            CurrentState = PlayerState.AirAttack;
            SetVisualColor(airAttackColor);

            Debug.Log("[PlayerAction] Air Attack Executed");

            // Redam sedikit gaya jatuh untuk stabilitas serangan udara
            movement.SetVelocity(new Vector2(movement.CurrentVelocity.x * 0.5f, Mathf.Max(movement.CurrentVelocity.y, -2f)));

            yield return new WaitForSeconds(airAttackDuration);

            FinishAction();
        }

        #endregion

        #region Helper Methods

        private void StartAction(IEnumerator actionRoutine)
        {
            if (activeActionCoroutine != null)
            {
                StopCoroutine(activeActionCoroutine);
            }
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

        private void OnDisable()
        {
            if (activeActionCoroutine != null)
            {
                StopCoroutine(activeActionCoroutine);
                activeActionCoroutine = null;
            }
            isActionLocked = false;
            SetVisualColor(normalColor);
        }

        #endregion
    }
}
using UnityEngine;

namespace BladeSight.Player
{
    [DisallowMultipleComponent]
    public class PlayerInput : MonoBehaviour
    {
        [Header("Key Bindings")]
        [SerializeField] private KeyCode jumpKey = KeyCode.Space;
        [SerializeField] private KeyCode dodgeKey = KeyCode.LeftShift;
        [SerializeField] private KeyCode attackKey = KeyCode.J;

        public float HorizontalInput { get; private set; }
        public bool JumpPressed { get; private set; }
        public bool DodgePressed { get; private set; }
        public bool AttackPressed { get; private set; }

        private void Update()
        {
            // Pembacaan input horizontal (-1, 0, 1)
            HorizontalInput = Input.GetAxisRaw("Horizontal");

            // Pembacaan input aksi sebagai trigger satu kali klik
            JumpPressed = Input.GetKeyDown(jumpKey);
            DodgePressed = Input.GetKeyDown(dodgeKey);
            AttackPressed = Input.GetKeyDown(attackKey);
        }

        /// <summary>
        /// Digunakan untuk mereset flag trigger jika aksi telah dikonsumsi (mencegah double trigger pada FixedUpdate).
        /// </summary>
        public void ConsumeJump() => JumpPressed = false;
        public void ConsumeDodge() => DodgePressed = false;
        public void ConsumeAttack() => AttackPressed = false;
    }
}
using UnityEngine;

namespace _02_Script.CoreGame.Entity.Player
{
    [DisallowMultipleComponent]
    public class PlayerInput : MonoBehaviour
    {
        [Header("Key Bindings")]
        [SerializeField] private KeyCode jumpKey = KeyCode.Space;
        [SerializeField] private KeyCode dodgeKey = KeyCode.LeftShift;
        [SerializeField] private KeyCode attackKey = KeyCode.Mouse0;

        public float HorizontalInput { get; private set; }
        public bool JumpPressed { get; private set; }
        public bool DodgePressed { get; private set; }
        public bool AttackPressed { get; private set; }

        private void Update()
        {
            // Input sumbu horizontal (-1, 0, 1)
            HorizontalInput = Input.GetAxisRaw("Horizontal");

            // Input aksi satu kali trigger per klik
            JumpPressed = Input.GetKeyDown(jumpKey);
            DodgePressed = Input.GetKeyDown(dodgeKey);
            AttackPressed = Input.GetKeyDown(attackKey);
        }

        public void ConsumeJump() => JumpPressed = false;
        public void ConsumeDodge() => DodgePressed = false;
        public void ConsumeAttack() => AttackPressed = false;
    }
}
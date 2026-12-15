using _02_Script.CoreGame.Entity.Player;
using UnityEngine;

namespace _02_Script.CoreGame.Entity.Player
{
    [DisallowMultipleComponent]
    public class PlayerEntity : BaseEntity
    {
        private PlayerMovement playerMovement;
        private PlayerActions playerActions;

        protected override void Awake()
        {
            base.Awake();
            playerMovement = GetComponent<PlayerMovement>();
            playerActions = GetComponent<PlayerActions>();
        }

        protected override void OnKnockbackStart()
        {
            // Matikan pergerakan tanpa mendisable skrip
            if (playerMovement != null) playerMovement.CanMove = false;
        }

        protected override void OnKnockbackEnd()
        {
            // Pulihkan kontrol gerak hanya jika belum mati
            if (!IsDead && playerMovement != null) playerMovement.CanMove = true;
        }

        protected override void Die()
        {
            base.Die();
            if (playerMovement != null)
            {
                playerMovement.CanMove = false;
                playerMovement.enabled = false;
            }
            if (playerActions != null) playerActions.enabled = false;
        }
    }
}
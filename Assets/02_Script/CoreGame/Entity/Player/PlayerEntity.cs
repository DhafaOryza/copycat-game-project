using UnityEngine;

namespace _02_Script.CoreGame.Entity.Player
{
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
        protected override void OnKnockbackEnd()
        {
            if (playerMovement != null)
                playerMovement.enabled = true;
        }

        protected override void OnKnockbackStart()
        {
            if (playerMovement != null)
                playerMovement.enabled = false;
        }

        protected override void Die()
        {
            base.Die();

            if (playerMovement != null) playerMovement.enabled = false;
            if (playerActions != null) playerActions.enabled = false;
        }
    }
}
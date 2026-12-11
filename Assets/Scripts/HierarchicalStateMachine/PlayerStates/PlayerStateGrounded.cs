using UnityEngine;

namespace PlayerStates
{
    [RequireComponent(typeof(Idle),typeof(Walk))]
    public class PlayerStateGrounded : PlayerState
    {
        public Idle idle;
        public Walk walk;
        public Heal heal;
        
        protected override void OnProcess()
        {
            if (ctx.JumpInputStart)
            {
                ChangeState(JumpState);
            }
            else if (ctx.DashInptStart && DashState.AllowedToEnter())
            {
                ChangeState(DashState);
            }
            else if (ctx.AttackInputStart)
            {
                if(!ctx.cogInventory.ThrowCog(ctx.spriteRenderer.flipX))
                {
                    ChangeState(AttackState);
                }
            }
            else if (ctx.MoveInput.y > 0 && ClimbState.IntersectsLadder())
            {
                ChangeState(ClimbState);
            }
            else if (ctx.HealInput && ctx.playerHealthScript.CanHeal() && ctx.cogInventory.NumCogs > 0)
            {
                ChangeState(HealState);
            }
            else if (!ctx.Grounded) //måste vara i denna ordning och med else if, jättekonstig bugg annars
            {
                FallState.EnableCoyote();
                ChangeState(FallState);
            }
            
        }
        protected override void OnEnter()
        {
            ctx.spriteRenderer.color = Color.gray;
        }

        public override State GetInitialState() => ctx.Velocity.x == 0 ? idle : walk;
        public override State[] GetCildStates()
        {
            return new State[] {idle, walk, heal};
        }
    }
}


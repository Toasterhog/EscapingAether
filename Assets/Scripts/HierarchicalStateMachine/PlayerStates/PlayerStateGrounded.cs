using UnityEngine;

namespace PlayerStates
{
    [RequireComponent(typeof(Idle),typeof(Walk))]
    public class PlayerStateGrounded : PlayerState
    {
        public Idle idle;
        public Walk walk;
        
        protected override void OnProcess()
        {
            if (ctx.JumpInput)
            {
                if (ClimbState.IntersectsLadder())
                {
                    ChangeState(ClimbState);
                }
                else
                {
                    ChangeState(JumpState);
                }
            }
            else if (ctx.DashInpt)
            {
                ChangeState(DashState);
            }
            else if (ctx.AttackInput)
            {
                ChangeState(AttackState);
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
            return new State[] {idle, walk};
        }
    }
}


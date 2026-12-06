using UnityEngine;

namespace PlayerStates
{
    public class Climb : PlayerState
    {
        [SerializeField] private float ClimbSpeed = 5f;
        [SerializeField] private float GravityScale = 0f;

        public bool IntersectsLadder()
        {
            return ctx.LadderConnect;
        }
        protected override void OnProcess()
        {
            ctx.Velocity.y = ctx.MoveInput.y * ClimbSpeed;
            if (!IntersectsLadder())
            {
                if (ctx.MoveInput.y > 0)
                {
                    ChangeState(JumpState);
                }
                else
                {
                    ChangeState(FallState);
                }
            }
            else if (ctx.JumpInput)
            {
                ChangeState(JumpState);
            }
        }

        protected override void OnEnter()
        {
            ctx.body.gravityScale = GravityScale;
            ctx.Velocity.y = ClimbSpeed;
            ctx.spriteRenderer.color = Color.pink;
        }

    }

}

using UnityEngine;

namespace PlayerStates
{
    [RequireComponent(typeof(Idle))]
    public class PlayerStateGrounded : PlayerState
    {
        public Idle idle;
        public float moveSpeed = 7f;
        public float moveAcceleration = 50f;
        public float moveTurnAroundAccleration = 90f;
        public float moveFriction = 40f;
        protected override void OnProcess()
        {
            if (ctx.JumpInput)
            {
                if (ctx.StairConnect)
                {
                    ChangeState(ClimbState);
                }
                else
                {
                    ChangeState(JumpState);
                }
            }
            else if (!ctx.Grounded) //måste vara i denna ordning och med else if, jättekonstig bugg annars
            {
                FallState.EnableCoyote();
                ChangeState(FallState);
            }
            ctx.ApplyMoeveX(ctx.Xinput * moveSpeed, moveAcceleration, moveTurnAroundAccleration, moveFriction);
            ctx.FaceTowardMoveInput();
        }
        protected override void OnEnter()
        {
            ctx.spriteRenderer.color = Color.gray;
        }

        public override State GetInitialState() => idle;
        public override State[] GetCildStates()
        {
            return new State[] {idle};
        }
    }
}


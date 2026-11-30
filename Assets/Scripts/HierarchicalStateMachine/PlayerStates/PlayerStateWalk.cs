using UnityEngine;

namespace PlayerStates
{
    public class Walk : PlayerState
    {
        public float moveSpeed = 7f;
        public float moveAcceleration = 50f;
        public float moveTurnAroundAccleration = 90f;
        public float moveFriction = 40f;
        protected override void OnProcess()
        {
            ctx.ApplyMoeveX(ctx.Xinput * moveSpeed, moveAcceleration, moveTurnAroundAccleration, moveFriction);
            ctx.FaceTowardMoveInput();
            if (ctx.Xinput == 0 && ctx.Velocity.x == 0)
            {
                ChangeState(IdleState);
            }
        }

        protected override void OnEnter()
        {
            ctx.spriteRenderer.color = Color.lightSlateBlue;
            //ctx.animator.Play("PlayerIdle");
            ctx.audioSource.Play();
        }

        protected override void OnExit()
        {
            ctx.audioSource.Stop();
        }

        public override State[] GetCildStates() => new State[] {};
    }
}


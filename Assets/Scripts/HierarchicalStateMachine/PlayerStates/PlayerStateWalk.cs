using UnityEngine;

namespace PlayerStates
{
    public class Walk : PlayerState
    {
        [Tooltip("Topphastighet / målhastighet för höger och vänster. Går att få högre hastighet genom att bli puttad.")]
        public float moveSpeed = 7f;
        [Tooltip("Acceleration från 0 hastighet till movespeed. Bara i x-led")]
        public float moveAcceleration = 50f;
        [Tooltip("Acceleration från om man rör sig i fel riktning jämfört movespeed till 0 hastighet. Bara i x-led")]
        public float moveTurnAroundAccleration = 90f;
        [Tooltip("Acceleration från godtyckligt till stillastående (när man slutar trycka A eller D. Obs: påverkar bara i X-led")]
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
            ctx.animator.Play("walk");
        }

        protected override void OnExit()
        {
            ctx.audioSource.Stop();
        }

        public override State[] GetCildStates() => new State[] {};
    }
}


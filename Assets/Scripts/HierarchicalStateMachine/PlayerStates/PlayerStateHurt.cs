using UnityEngine;

namespace PlayerStates
{
    public class Hurt : PlayerState
    {
        private float enterTime;
        public float cooldownDuration = 1f;
        protected override void OnProcess()
        {
            if (Time.time - enterTime > cooldownDuration)
            {
                ChangeState(ctx.Root);
            }
        }

        protected override void OnEnter()
        {
            ctx.spriteRenderer.color = Color.red;
            ctx.animator.Play("fall");
            ctx.Velocity = Vector2.up * 4f;
            ctx.body.gravityScale = 1f;
            enterTime = Time.time;
        }

        protected override void OnExit()
        {
            ctx.playerHealthScript.Immune = false;
        }

    }
}


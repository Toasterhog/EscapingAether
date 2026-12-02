using UnityEngine;

namespace PlayerStates
{
    public class Die : PlayerState
    {
        private float enterTime;
        public float cooldownDuration = 1f;
        protected override void OnProcess()
        {
            if (Time.time - enterTime > cooldownDuration && ctx.MoveInput.y > 0)
            {
                ctx.body.position = new Vector2(0, 4f);
                ChangeState(ctx.Root);
            }
        }

        protected override void OnEnter()
        {
            ctx.spriteRenderer.color = Color.black;
            ctx.animator.Play("idle");
            ctx.Velocity = Vector2.zero;
            ctx.body.gravityScale = 1f;
            enterTime = Time.time;
        }

        protected override void OnExit()
        {
            ctx.healthScript.Immune = false;
            ctx.healthScript.Heal(100);
        }

    }
}


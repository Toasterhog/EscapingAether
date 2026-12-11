using UnityEngine;

namespace PlayerStates
{
    public class Die : PlayerState
    {
        private float enterTime;
        public float cooldownDuration = 1f;
        public AudioSource DieSound;
        public Vector2 RespawnPosition = new Vector2(0, 4f);
        protected override void OnProcess()
        {
            if (ctx.RespawnInputStart && Time.time - enterTime > cooldownDuration)
            {
                ctx.body.position = RespawnPosition;
                ChangeState(ctx.Root);
            }
        }

        protected override void OnEnter()
        {
            ctx.spriteRenderer.color = Color.black;
            ctx.animator.Play("idle");
            ctx.Velocity = Vector2.zero;
            ctx.body.gravityScale = 0f;
            enterTime = Time.time;
            DieSound.Play();
        }

        protected override void OnExit()
        {
            ctx.playerHealthScript.Immune = false;
            ctx.playerHealthScript.Heal(100);
        }

    }
}


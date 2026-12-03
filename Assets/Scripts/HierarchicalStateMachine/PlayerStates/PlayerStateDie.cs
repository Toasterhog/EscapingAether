using UnityEngine;

namespace PlayerStates
{
    public class Die : PlayerState
    {
        private float enterTime;
        public float cooldownDuration = 1f;
        public AudioSource DieSound;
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
            Debug.Log("DIE STATE ENTER");
            ctx.spriteRenderer.color = Color.black;
            ctx.animator.Play("idle");
            ctx.Velocity = Vector2.zero;
            ctx.body.gravityScale = 1f;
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


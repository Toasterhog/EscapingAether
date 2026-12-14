using UnityEngine;
using UnityEngine.InputSystem;

namespace PlayerStates
{
    public class Dash : PlayerState
    {
        [Tooltip("Man går tilbaka till idle/fall etc när antingen man har färdats längre än DISTANCE ELLER det har gått längre än DURATION sekunder från att dashen började.")]
        public float Duration = 0.3f;
        [Tooltip("Den (nuvarande konstanta) hastigheten")]
        public float Speed = 20f;
        [Tooltip("tid mellan man slutat dasha till man kan igen")]
        public float cooldown = 0.5f;

        public AudioSource DashSound;
        
        private float enterTime;
        private Vector2 velocityForThisDash;
        
        protected override void OnProcess()
        {
            ctx.Velocity = velocityForThisDash;
            
            if (!ctx.DashInpt || Time.time - enterTime > Duration )
            {
                ChangeState((PlayerStateRoot)Parent);
            }
        }

        protected override void OnEnter()
        {
            ctx.spriteRenderer.color = Color.orange;
            enterTime = Time.time;
            velocityForThisDash =  new Vector2(ctx.FaceDirection * Speed, 0);
            ctx.animator.Play("dash");
            (ctx.bodyCheckCollider as CapsuleCollider2D).size = new Vector2(0.5f, 0.9f);
            DashSound.Play();
        }

        protected override void OnExit()
        {
            ctx.Velocity = Vector2.zero;
            (ctx.bodyCheckCollider as CapsuleCollider2D).size = new Vector2(0.5f, 1.8f);
        }

        public bool AllowedToEnter()
        {
            return enterTime + Duration + cooldown <= Time.time;
        }

        public void ResetCooldown()
        {
            enterTime = 0f;
        }
    }
}


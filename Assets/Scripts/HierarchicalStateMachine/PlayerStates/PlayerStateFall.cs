using UnityEngine;

namespace PlayerStates
{
    public class Fall : PlayerState
    {
        [SerializeField] private float MaxFallSpeed = 30f;
        [SerializeField] private float GravityScale = 1f;
        [SerializeField] [Range(0,1)]private float coyoteDuration = 0.175f;
        public float coyoteTimer;

        public void EnableCoyote()
        {
            coyoteTimer = Time.time + coyoteDuration;
        }
        protected override void OnProcess()
        {
            if (ctx.Velocity.y < -MaxFallSpeed)
            {
                ctx.Velocity.y = -MaxFallSpeed;
            }

            if (ctx.JumpInput)
            {
                if (ctx.StairConnect) ChangeState(ClimbState);
                else if(Time.time < coyoteTimer) ChangeState(JumpState);
            }
        }
        
        protected override void OnEnter()
        {
            ctx.body.gravityScale = GravityScale;
            ctx.spriteRenderer.color = Color.forestGreen;
        }
        
        public override State[] GetCildStates() => new State[] {};
    }
}


using UnityEngine;

namespace PlayerStates
{
    public class Fall : PlayerState
    {
        [SerializeField] private float MaxFallSpeed = 30f;
        [Tooltip("Multiplicerare med den globala fysik gravitation inställningen. 0 = ingen gravitation, 1 = samma som default, >1 = mer gravitation.")]
        [SerializeField] private float GravityScale = 1f;
        [Tooltip("Sekunder efter man börjat falla som man fortfarande kan hoppa ändå. Används bara om man förut stod på mark.")]
        [SerializeField] [Range(0,1)]private float coyoteDuration = 0.175f;
        [HideInInspector] public float coyoteTimer;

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
                if(Time.time < coyoteTimer) ChangeState(JumpState);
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


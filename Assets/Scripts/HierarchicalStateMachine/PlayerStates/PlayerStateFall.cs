using PlayerStates;
using UnityEngine;

namespace PlayerStates
{
    public class Fall : PlayerState
    {
        [SerializeField] private float MaxFallSpeed = 30f;
        [SerializeField] private float GravityScale = 1f;
        protected override void OnProcess()
        {
            if (core.Velocity.y < -MaxFallSpeed)
            {
                core.Velocity.y = -MaxFallSpeed;
            }

            
            
        }
        protected override void OnEnter()
        {
            core.body.gravityScale = GravityScale;
            core.spriteRenderer.color = Color.forestGreen;
        }
        protected override void OnExit()
        {
        }

        public override State GetInitialState() => null;
        public override State[] GetCildStates()
        {
            return new State[] {};
        }
    }
}


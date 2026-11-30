using UnityEngine;

namespace PlayerStates
{
    [RequireComponent(typeof(PlayerStateGrounded),typeof(Airborne))]
    public class PlayerStateRoot : PlayerState
    {
        public PlayerStateGrounded grounded;
        public Airborne airborne;
        
        protected override void OnEnter()
        {
            ctx.spriteRenderer.color = Color.gray;
        }

        public override State GetInitialState() => grounded;
        public override State[] GetCildStates()
        {
            return new State[] {grounded, airborne};
        }
    }
}


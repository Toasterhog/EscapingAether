using UnityEngine;

namespace PlayerStates
{
    [RequireComponent(typeof(PlayerStateGrounded),typeof(Airborne))]
    public class PlayerStateRoot : PlayerState
    {
        public PlayerStateGrounded grounded;
        public Airborne airborne;
        public Dash dash;
        public Hurt hurt;
        public Die die;
        public Attack attack;
        
        protected override void OnEnter()
        {
            ctx.spriteRenderer.color = Color.white;
        }

        public override State GetInitialState() => ctx.Grounded? grounded : airborne;
        public override State[] GetCildStates()
        {
            return new State[] {grounded, airborne, dash, hurt, die, attack};
        }
    }
}


using UnityEngine;

namespace PlayerStates
{
    [RequireComponent(typeof(PlayerStateGrounded),typeof(Airborne))]
    public class PlayerStateRoot : PlayerState
    {
        
        public PlayerStateGrounded grounded;
        public Airborne airborne;
        protected override void OnProcess()
        {
            // if( Time.time % 2f < 1f)
            // {
            //     if(ActiveChildState != airborne){
            //         ChangeState(airborne);
            //     }
            // }
            // else
            // {
            //     if(ActiveChildState != grounded){
            //         ChangeState(grounded);
            //     }
            // }
            
        }
        protected override void OnEnter()
        {
            core.spriteRenderer.color = Color.gray;
        }

        public override State GetInitialState() => grounded;
        public override State[] GetCildStates()
        {
            return new State[] {grounded, airborne};
        }
    }
}


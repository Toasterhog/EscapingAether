using UnityEngine;

namespace PlayerStates
{
    public class PlayerStateJump : PlayerState
    {
        private float jumpForce = 10f;
        protected override void OnProcess()
        {
            
            if ( !core.JumpInput)
            {
                Parent.ChangeState(((PlayerStateAirborne)Parent).upwardsFall);
            }
            if (core.gameObject.GetComponent<Rigidbody2D>().linearVelocityY < 0f)
            {
                Parent.ChangeState(((PlayerStateAirborne)Parent).fall);
            }
            
            
            
        }

        protected override void OnEnter()
        {
            
            core.gameObject.GetComponent<Rigidbody2D>().gravityScale = 0.8f;
            core.gameObject.GetComponent<Rigidbody2D>().linearVelocityY = jumpForce;
            core.gameObject.GetComponent<SpriteRenderer>().color = Color.darkSeaGreen;
            
        }
        protected override void OnExit()
        {
            core.gameObject.GetComponent<Rigidbody2D>().gravityScale = 1f;
        }
        public override State[] GetCildStates()
        {
            return new State[] {};
        }
    }

}


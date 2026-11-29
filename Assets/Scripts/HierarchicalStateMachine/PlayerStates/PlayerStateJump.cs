using UnityEngine;

namespace PlayerStates
{
    public class Jump : PlayerState
    {
        [SerializeField] private float JumpForce = 5f;
        [SerializeField] private float GravityScale = 1f;
        protected override void OnProcess()
        {
            
            if ( !core.JumpInput)
            {
                Parent.ChangeState(((Airborne)Parent).upwardsFall);
            }
            if (core.Velocity.y < 0f)
            {
                Debug.Log("jump -> fall  därför velocity y < 0");
                Parent.ChangeState(((Airborne)Parent).fall);
            }
            
            
            
        }

        protected override void OnEnter()
        {
            
            core.body.gravityScale = GravityScale;
            core.Velocity.y = JumpForce;
            core.spriteRenderer.color = Color.darkSeaGreen;
            
        }
        protected override void OnExit()
        {
        }
        public override State[] GetCildStates()
        {
            return new State[] {};
        }
    }

}


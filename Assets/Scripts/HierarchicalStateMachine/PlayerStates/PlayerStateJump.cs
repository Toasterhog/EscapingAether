using UnityEngine;

namespace PlayerStates
{
    public class Jump : PlayerState
    {
        [SerializeField] private float JumpForce = 5f;
        [SerializeField] private float GravityScale = 1f;
        protected override void OnProcess()
        {
            if ( !ctx.JumpInput)
            {
                Parent.ChangeState(((Airborne)Parent).upwardsFall);
            }
            if (ctx.JumpInput && ctx.StairConnect)
            {
                Debug.Log("You are climbing");
                Parent.ChangeState(ClimbState);
            }
            if (ctx.Velocity.y < 0f)
            {
                Debug.Log("jump -> fall  därför velocity y < 0");
                Parent.ChangeState(((Airborne)Parent).fall);
            }
        }

        protected override void OnEnter()
        {
            ctx.body.gravityScale = GravityScale;
            ctx.Velocity.y = JumpForce;
            ctx.spriteRenderer.color = Color.darkSeaGreen;
        }
        
        public override State[] GetCildStates() => new State[] {};
    }

}


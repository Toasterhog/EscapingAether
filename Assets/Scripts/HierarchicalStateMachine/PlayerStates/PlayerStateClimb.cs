using UnityEngine;

namespace PlayerStates
{
    public class Climb : PlayerState
    {
        [SerializeField] private float ClimbSpeed = 5f;
        [SerializeField] private float GravityScale = 0f;
        protected override void OnProcess()
        {
            if (!ctx.StairConnect)
            {
                Parent.ChangeState(((Airborne)Parent).jump);
            }
            else if (!ctx.JumpInput)
            {
                Parent.ChangeState(((Airborne)Parent).upwardsFall);
            }
        }

        protected override void OnEnter()
        {
            ctx.body.gravityScale = GravityScale;
            ctx.Velocity.y = ClimbSpeed;
            ctx.spriteRenderer.color = Color.darkOrange;
            
        }

        public override State[] GetCildStates() => new State[] {};
    }

}
